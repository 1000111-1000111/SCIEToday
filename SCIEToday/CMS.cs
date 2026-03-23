// Decompiled with JetBrains decompiler
// Type: SCIEToday.CMS
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using HtmlAgilityPack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public static class CMS
  {
    public static 
    #nullable disable
    HttpClient client;
    public static string userID;
    public static string passwordRaw;
    public static bool LoggedIn;
    private static DateTime LastLogin = DateTime.Now.AddDays(-10.0);
    private static RegexOptions options = RegexOptions.None;
    private static Regex regex = new Regex("[ ]{2,}", CMS.options);

    public static async Task<string> Login(string _userid, string _password, bool forgetCookie = false)
    {
      try
      {
        if (_userid.Length < 1)
          return "410No Username";
        if (_password.Length < 1)
          return "400No Password";
        if (_userid[0] != 's')
          return _userid[0] != 'p' ? (_userid[0] != 't' ? "413Invalid Username" : "412Teacher login is currently not supported") : "411暂不支持家长账号登陆";
        CMS.userID = _userid;
        CMS.passwordRaw = _password;
        Uri baseAddress = new Uri("https://www.alevel.com.cn/login/");
        CookieContainer cookieContainer = await Filewrite.LoadHTTPClient();
        HttpClientHandler httpClientHandler = DependencyService.Get<IMyOwnNetService>((DependencyFetchTarget) 0).GetHttpClientHandler();
        httpClientHandler.CookieContainer = cookieContainer;
        httpClientHandler.UseCookies = true;
        httpClientHandler.AllowAutoRedirect = false;
        CMS.client = new HttpClient((HttpMessageHandler) httpClientHandler)
        {
          BaseAddress = baseAddress
        };
        CMS.client.DefaultRequestHeaders.Add("User-Agent", "SCIEToday " + MainProgram.appVersion);
        CMS.client.Timeout = TimeSpan.FromSeconds(10.0);
        CMS.client.DefaultRequestHeaders.Connection.Add("keep-alive");
        if (!forgetCookie)
        {
          if ((await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/")).StatusCode == HttpStatusCode.OK)
          {
            Filewrite.SaveHTTPClient(cookieContainer);
            CMS.LoggedIn = true;
            return "100CookieSession";
          }
        }
        Encryption encryption = JsonConvert.DeserializeObject<Encryption>(await (await CMS.client.PostAsync("https://www.alevel.com.cn/user/encryption/", (HttpContent) new StringContent("psid=" + CMS.userID))).Content.ReadAsStringAsync());
        string hashPassword = "";
        using (MD5 md5 = MD5.Create())
        {
          byte[] bytes = Encoding.UTF8.GetBytes(encryption.salt + CMS.passwordRaw);
          byte[] hash = md5.ComputeHash(bytes);
          hashPassword = encryption.salt + BitConverter.ToString(hash).Replace("-", string.Empty).ToUpper();
        }
        string timestamp = ((DateTimeOffset) DateTime.UtcNow).ToUnixTimeSeconds().ToString();
        string signature = await HttpManager.RequestSigning(CMS.userID + timestamp);
        HttpRequestMessage httpRequestMessage = new HttpRequestMessage()
        {
          RequestUri = new Uri("https://www.alevel.com.cn/user/interface/app/login_authentication/"),
          Method = HttpMethod.Post,
          Content = (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) new Dictionary<string, string>()
          {
            {
              "timestamp",
              timestamp
            },
            {
              "signature",
              signature
            },
            {
              "psid",
              CMS.userID
            },
            {
              "passwd",
              hashPassword
            }
          })
        };
        string s = await (await CMS.client.SendAsync(httpRequestMessage)).Content.ReadAsStringAsync();
        if (s.Length != 175)
          return !s.ToLower().Contains("signature") ? "010" + s : "010" + signature;
        string base64String = Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
        int num = await HttpManager.GetUserToken(CMS.userID, base64String) ? 1 : 0;
        CMS.LoggedIn = true;
        Filewrite.SaveHTTPClient(cookieContainer);
        CMS.LastLogin = DateTime.Now;
        return "100Login Success";
      }
      catch (OperationCanceledException ex)
      {
        return "800Internet Connectivity";
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return string.Format("900{0}", (object) ex);
      }
    }

    public static async Task GetTimetable()
    {
      if (!await CMS.VerifyLoginState())
        return;
      try
      {
        Dictionary<string, string> dictionary = new Dictionary<string, string>();
        dictionary.Add("sid", CMS.userID.Substring(1));
        int year = DateTime.Now.Year;
        if (DateTime.Now.Month < 8)
          --year;
        dictionary.Add("theyear", year.ToString());
        MainProgram.TimetableDay = await CMS.ParseTimetable(await (await CMS.client.PostAsync("https://www.alevel.com.cn/user/getstudentcourse/", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) dictionary))).Content.ReadAsStringAsync());
        Filewrite.saveDataByKey("Timetable", JsonConvert.SerializeObject((object) MainProgram.TimetableDay));
      }
      catch (TaskCanceledException ex)
      {
        await CMS.GetTimetable();
      }
      catch (TimeoutException ex)
      {
        await CMS.GetTimetable();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public static async Task GetMorningRegistration()
    {
      MainProgram.MorningRegistration = await CMS.FetchMorningRegistration();
      Filewrite.saveDataByKey("MorningRegistration", JsonConvert.SerializeObject((object) MainProgram.MorningRegistration));
    }

    public static async Task GetProcessedTimetable()
    {
      await Task.WhenAll(CMS.GetTimetable(), CMS.GetMorningRegistration());
      MainProgram.ProcessedTimetableDay = new Dictionary<int, Day>((IDictionary<int, Day>) MainProgram.TimetableDay);
      foreach (KeyValuePair<int, Session> keyValuePair in MainProgram.MorningRegistration)
      {
        List<Session> allSession = MainProgram.ProcessedTimetableDay[keyValuePair.Key].allSession;
        int index1 = 0;
        for (int index2 = 0; index2 < allSession.Count; ++index2)
        {
          if (allSession[index2].startTime > keyValuePair.Value.startTime)
          {
            index1 = index2;
            break;
          }
        }
        MainProgram.ProcessedTimetableDay[keyValuePair.Key].allSession.Insert(index1, keyValuePair.Value);
        List<Session> activeSession = MainProgram.ProcessedTimetableDay[keyValuePair.Key].activeSession;
        int index3 = 0;
        for (int index4 = 0; index4 < activeSession.Count; ++index4)
        {
          if (activeSession[index4].startTime > keyValuePair.Value.startTime)
          {
            index3 = index4;
            break;
          }
        }
        MainProgram.ProcessedTimetableDay[keyValuePair.Key].activeSession.Insert(index3, keyValuePair.Value);
      }
      MainProgram.NotifyTimetableRefresh();
    }

    public static async Task<Dictionary<int, Day>> ParseTimetable(string content)
    {
      try
      {
        JObject jobject = (JObject) JsonConvert.DeserializeObject(content);
        string Grade = JToken.op_Explicit(jobject["grade"]);
        Dictionary<int, Day> timetable = new Dictionary<int, Day>();
        List<string> stringList = new List<string>();
        for (int index = 1; index <= 15; ++index)
        {
          stringList.Add(index.ToString());
          if (index == 6)
            stringList.Add("Lunchtime");
        }
        for (int key = 0; key < 5; ++key)
        {
          Day day = new Day();
          timetable.Add(key, day);
          string str1 = new string[5]
          {
            "M",
            "Tu",
            "W",
            "Th",
            "F"
          }[key];
          Session session1 = new Session();
          foreach (string ID in stringList)
          {
            string str2 = JToken.op_Explicit(jobject[str1 + ID]);
            if (str2 != "")
            {
              try
              {
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(str2);
                if (htmlDocument.DocumentNode.SelectNodes("./div[contains(@class, 'isntw')]") != null)
                {
                  Session session2 = new Session();
                  session2.day = key;
                  Tuple<TimeSpan, TimeSpan> periodByIndex = CMS.GetPeriodByIndex(Grade, ID);
                  session2.startTime = periodByIndex.Item1;
                  session2.endTime = periodByIndex.Item2;
                  bool flag = true;
                  HtmlNode selectNode1 = htmlDocument.DocumentNode.SelectNodes("./div")[0];
                  if (selectNode1.ChildNodes.Count >= 2)
                  {
                    session2.Name = selectNode1.ChildNodes[0].InnerText;
                    string innerText = selectNode1.ChildNodes[2].InnerText;
                    session2.teacher = innerText.Split('(', ')')[3];
                    session2.classroom = innerText.Split('(', ')')[1];
                    session2.Id = selectNode1.ChildNodes[3].InnerText;
                    string[] strArray = session2.Name.Split('-', StringSplitOptions.None);
                    if (strArray.Length >= 2)
                    {
                      session2.subjectName = strArray[0];
                      session2.className = strArray[1];
                    }
                    else
                      session2.subjectName = session2.Name;
                    timetable[key].allSession.Add(session2);
                    timetable[key].activeSession.Add(session2);
                    flag = false;
                  }
                  Session session3 = new Session();
                  session3.day = key;
                  session3.startTime = periodByIndex.Item1;
                  session3.endTime = periodByIndex.Item2;
                  HtmlNode selectNode2 = htmlDocument.DocumentNode.SelectNodes("./div")[1];
                  if (selectNode2.ChildNodes.Count >= 2)
                  {
                    session3.Name = selectNode2.ChildNodes[0].InnerText;
                    string innerText = selectNode2.ChildNodes[2].InnerText;
                    session3.teacher = innerText.Split('(', ')')[3];
                    session3.classroom = innerText.Split('(', ')')[1];
                    session3.Id = selectNode2.ChildNodes[3].InnerText;
                    session3.isAlt = true;
                    string[] strArray = session3.Name.Split('-', StringSplitOptions.None);
                    if (strArray.Length >= 2)
                    {
                      session3.subjectName = strArray[0];
                      session3.className = strArray[1];
                    }
                    else
                      session3.subjectName = session2.Name;
                    if (flag)
                      timetable[key].activeSession.Add(session3);
                    else
                      timetable[key].altsession.Add(session3);
                    timetable[key].allSession.Add(session3);
                  }
                }
                else if (htmlDocument.DocumentNode.SelectNodes("./div") != null)
                {
                  Session session4 = new Session();
                  session4.day = key;
                  Tuple<TimeSpan, TimeSpan> periodByIndex = CMS.GetPeriodByIndex(Grade, ID);
                  session4.startTime = periodByIndex.Item1;
                  session4.endTime = periodByIndex.Item2;
                  HtmlNode childNode = htmlDocument.DocumentNode.ChildNodes[0];
                  session4.Name = childNode.ChildNodes[0].InnerText;
                  string innerText = childNode.ChildNodes[2].InnerText;
                  session4.teacher = innerText.Split('(', ')')[3];
                  session4.classroom = innerText.Split('(', ')')[1];
                  string[] strArray = session4.Name.Split('-', StringSplitOptions.None);
                  if (strArray.Length >= 2)
                  {
                    session4.subjectName = strArray[0];
                    session4.className = strArray[1];
                  }
                  else
                    session4.subjectName = session4.Name;
                  if (session1 != null)
                  {
                    if (session1.Name != session4.Name)
                    {
                      timetable[key].allSession.Add(session4);
                      timetable[key].activeSession.Add(session4);
                    }
                    else
                    {
                      timetable[key].activeSession[timetable[key].activeSession.Count - 1].endTime = session4.endTime;
                      timetable[key].allSession[timetable[key].allSession.Count - 1].endTime = session4.endTime;
                    }
                  }
                  else
                  {
                    timetable[key].allSession.Add(session4);
                    timetable[key].activeSession.Add(session4);
                  }
                  session1 = session4;
                }
              }
              catch (Exception ex)
              {
                Diagnostics.ReportError(ex);
              }
            }
          }
        }
        return timetable;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex, new Dictionary<string, string>()
        {
          {
            "string",
            content
          }
        });
        return (Dictionary<int, Day>) null;
      }
    }

    public static string ScrubHtml(string value)
    {
      return Regex.Replace(Regex.Replace(value, "<[^>]+>|&nbsp;", "").Trim(), "\\s{2,}", " ");
    }

    public static async Task GetAssessments(int tries = 2)
    {
      if (tries <= 0)
        return;
      if (!await CMS.VerifyLoginState())
        return;
      try
      {
        string str1 = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/assessment/list/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str1);
        List<Subject> subjectList = new List<Subject>();
        Subject subject = (Subject) null;
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectNodes(".//tr");
        if (htmlNodeCollection1 != null)
        {
          foreach (HtmlNode htmlNode in (IEnumerable<HtmlNode>) htmlNodeCollection1)
          {
            HtmlNodeCollection htmlNodeCollection2 = htmlNode.SelectNodes("./td");
            string str2 = CMS.ScrubHtml(htmlNodeCollection2[0].InnerText);
            if (!(str2 == "") && !(str2 == "Date of assessment"))
            {
              if (htmlNodeCollection2[0].HasAttributes)
              {
                string[] strArray = str2.Split("-", StringSplitOptions.None);
                subject = new Subject();
                subject.subjectName = strArray[0];
                subject.className = strArray[1];
                subjectList.Add(subject);
              }
              else
                subject.tests.Add(new Test()
                {
                  date = htmlNodeCollection2[0].InnerText.Trim(),
                  teacher = htmlNodeCollection2[1].InnerText.Trim(),
                  name = htmlNodeCollection2[2].InnerText.Trim(),
                  type = htmlNodeCollection2[3].InnerText.Trim(),
                  score = htmlNodeCollection2[4].InnerText.Trim(),
                  max = htmlNodeCollection2[5].InnerText.Trim(),
                  avg = htmlNodeCollection2[6].InnerText.Trim(),
                  color = htmlNode.GetAttributeValue("bgcolor", "#FFF68F")
                });
            }
          }
        }
        if (subjectList.Count != 0)
          Filewrite.saveDataByKey("Assessment", JsonConvert.SerializeObject((object) subjectList));
        MainProgram.Assessments = subjectList;
        MainProgram.NotifyAssessmentRefresh();
      }
      catch (TaskCanceledException ex)
      {
        await CMS.GetAssessments(--tries);
      }
      catch (HttpRequestException ex)
      {
        await CMS.GetAssessments(--tries);
      }
      catch (TimeoutException ex)
      {
        await CMS.GetAssessments(--tries);
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public static async Task<int> GetHomeworkTotal()
    {
      if (!await CMS.VerifyLoginState())
        return 0;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/homework/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        HtmlNodeCollection htmlNodeCollection = htmlDocument.DocumentNode.SelectNodes("//div[@class='top10']")[1].SelectNodes("./a");
        if (htmlNodeCollection == null || htmlNodeCollection.Count > 0)
          return 0;
        return int.Parse(htmlNodeCollection[htmlNodeCollection.Count - 1].GetAttributeValue("href", "0").Split('?', StringSplitOptions.None)[0].Split(new string[1]
        {
          "/"
        }, StringSplitOptions.RemoveEmptyEntries)[3].ToString());
      }
      catch (TaskCanceledException ex)
      {
        return 0;
      }
      catch (TimeoutException ex)
      {
        return 0;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return 0;
      }
    }

    public static async Task GetHomework()
    {
      if (!await CMS.VerifyLoginState())
        return;
      try
      {
        Homeworks homeworkByPage = await CMS.GetHomeworkByPage();
        Filewrite.saveDataByKey("Homework", JsonConvert.SerializeObject((object) homeworkByPage));
        MainProgram.Homeworks = homeworkByPage;
        MainProgram.NotifyHomeworkRefresh();
      }
      catch (TaskCanceledException ex)
      {
        await CMS.GetHomework();
      }
      catch (TimeoutException ex)
      {
        await CMS.GetHomework();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public static async Task<Homeworks> GetHomeworkByPage(int page = 1)
    {
      if (!await CMS.VerifyLoginState())
        return new Homeworks();
      try
      {
        string str = await (await CMS.client.GetAsync(string.Format("https://www.alevel.com.cn/user/{0}/homework/{1}/", (object) CMS.userID, (object) page))).Content.ReadAsStringAsync();
        Homeworks homeworkByPage = new Homeworks();
        homeworkByPage.homeworks = new List<Homework>();
        homeworkByPage.i = page;
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectNodes("//table[@class='mark_tabl a12']//tr");
        for (int index = 1; index < htmlNodeCollection1.Count; ++index)
        {
          HtmlNodeCollection htmlNodeCollection2 = htmlNodeCollection1[index].SelectNodes("./td");
          if (htmlNodeCollection2.Count >= 2)
          {
            string[] strArray = htmlNodeCollection2[1].InnerText.Split(new string[1]
            {
              "&nbsp;&nbsp;"
            }, StringSplitOptions.None);
            homeworkByPage.homeworks.Add(new Homework()
            {
              course = strArray[1],
              teacher = htmlNodeCollection2[2].InnerText,
              desc = htmlNodeCollection2[3].InnerText,
              due = htmlNodeCollection2[5].InnerText,
              addtime = htmlNodeCollection2[6].InnerText,
              homeworkID = htmlNodeCollection2[7].SelectSingleNode(".//span").GetAttributeValue("id", "null").Replace("done_", ""),
              pageID = page.ToString()
            });
          }
        }
        return homeworkByPage;
      }
      catch (TaskCanceledException ex)
      {
        return new Homeworks();
      }
      catch (TimeoutException ex)
      {
        return new Homeworks();
      }
      catch (NullReferenceException ex)
      {
        return new Homeworks();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new Homeworks();
      }
    }

    public static async Task<List<AttendanceRecord>> GetAttendance()
    {
      if (!await CMS.VerifyLoginState())
        return new List<AttendanceRecord>();
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/attendance/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        List<AttendanceRecord> attendance = new List<AttendanceRecord>();
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectNodes(".//table")[1].SelectNodes(".//tr");
        htmlNodeCollection1.RemoveAt(0);
        htmlNodeCollection1.RemoveAt(htmlNodeCollection1.Count - 1);
        Dictionary<AttendanceType, string> _attendanceMap = new Dictionary<AttendanceType, string>()
        {
          {
            AttendanceType.Sick,
            "yellow"
          },
          {
            AttendanceType.Unapproved,
            "zhongse"
          },
          {
            AttendanceType.Approved,
            "blue"
          },
          {
            AttendanceType.Late,
            "late"
          },
          {
            AttendanceType.Unrecorded,
            "white"
          },
          {
            AttendanceType.Early,
            "gray"
          }
        };
        foreach (HtmlNode htmlNode1 in (IEnumerable<HtmlNode>) htmlNodeCollection1)
        {
          HtmlNodeCollection htmlNodeCollection2 = htmlNode1.SelectNodes(".//td[@class='tafeyl_ay']")[1].SelectNodes(".//span");
          string date = htmlNodeCollection2[0].InnerText + "-" + htmlNodeCollection2[1].InnerText;
          List<(HtmlNode, AttendanceType)> source1 = new List<(HtmlNode, AttendanceType)>();
          for (int i = 0; i < _attendanceMap.Count; i++)
          {
            HtmlNodeCollection source2 = htmlNode1.SelectNodes(".//td[@class='tafeyl_ay " + _attendanceMap.Values.ElementAt<string>(i) + "']");
            if (source2 != null && source2.Count > 0 && ((IEnumerable<HtmlNode>) source2).Any<HtmlNode>((Func<HtmlNode, bool>) (x => x.HasChildNodes)))
              source1.AddRange(((IEnumerable<HtmlNode>) source2).Select<HtmlNode, (HtmlNode, AttendanceType)>((Func<HtmlNode, (HtmlNode, AttendanceType)>) (node => (node, _attendanceMap.Keys.ElementAt<AttendanceType>(i)))));
          }
          if (source1 != null && source1.Count > 0 && source1.Any<(HtmlNode, AttendanceType)>((Func<(HtmlNode, AttendanceType), bool>) (x => x.Item1.HasChildNodes)))
          {
            List<(HtmlNode, AttendanceType)> list = source1.Where<(HtmlNode, AttendanceType)>((Func<(HtmlNode, AttendanceType), bool>) (x => x.Item2 != AttendanceType.Approved)).ToList<(HtmlNode, AttendanceType)>();
            for (int index = 0; index < list.Count - 1; ++index)
            {
              if (list[index].Item1.SelectSingleNode(".//font").InnerText == list[index + 1].Item1.SelectSingleNode(".//font").InnerText)
                list.RemoveAt(index + 1);
            }
            int index1 = 0;
            while (index1 < list.Count)
            {
              if (list[index1].Item1.SelectSingleNode(".//font").InnerText == "")
                list.RemoveAt(index1);
              else
                ++index1;
            }
            foreach ((HtmlNode htmlNode2, AttendanceType type) in list)
            {
              if (!(htmlNode2.InnerHtml == ""))
              {
                AttendanceRecord attendanceRecord = new AttendanceRecord(htmlNode2.SelectSingleNode(".//font").InnerText, date, type);
                attendance.Add(attendanceRecord);
              }
            }
          }
        }
        return attendance;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<AttendanceRecord>();
      }
      switch (num)
      {
        case 1:
          return await CMS.GetAttendance();
        case 2:
          return await CMS.GetAttendance();
        default:
          List<AttendanceRecord> attendance1;
          return attendance1;
      }
    }

    public static async Task<List<Exam>> GetExamTimetable()
    {
      List<Exam> examTimetable = new List<Exam>();
      if (!await CMS.VerifyLoginState())
        return examTimetable;
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/student/examtimetable/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        foreach (HtmlNode selectNode in (IEnumerable<HtmlNode>) htmlDocument.DocumentNode.SelectNodes("//tr[@class=\"\"]"))
        {
          Exam exam = new Exam();
          HtmlNodeCollection htmlNodeCollection = selectNode.SelectNodes("./td");
          exam.Code = htmlNodeCollection[1].InnerText;
          exam.Subject = htmlNodeCollection[2].InnerText;
          exam.Date = htmlNodeCollection[3].InnerText.Replace("&nbsp;", " ");
          exam.Time = htmlNodeCollection[4].InnerText;
          exam.Room = htmlNodeCollection[5].InnerText;
          exam.SeatNo = htmlNodeCollection[6].InnerText;
          examTimetable.Add(exam);
        }
        Filewrite.saveDataByKey("ExamTimetable", JsonConvert.SerializeObject((object) examTimetable));
        return examTimetable;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return examTimetable;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetExamTimetable();
        case 2:
          return await CMS.GetExamTimetable();
        default:
          examTimetable = (List<Exam>) null;
          List<Exam> examTimetable1;
          return examTimetable1;
      }
    }

    public static async Task GetProfile()
    {
      if (!await CMS.VerifyLoginState())
        return;
      try
      {
        string str1 = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str1);
        string innerText1 = htmlDocument.DocumentNode.SelectSingleNode("//div[@class='sname']").InnerText;
        string innerText2 = htmlDocument.DocumentNode.SelectSingleNode("//div[@class='t_16 b engnem']").InnerText;
        string[] separator = new string[1]{ "&nbsp;&nbsp;" };
        string[] strArray = innerText1.Split(separator, StringSplitOptions.None);
        string str2 = ((IEnumerable<string>) htmlDocument.DocumentNode.SelectSingleNode("//div[@class='cta']").InnerText.Split(' ', StringSplitOptions.None)).Last<string>();
        Profile profile = new Profile();
        profile.Name = innerText2;
        profile.Number = strArray[0].Split('(', ')')[1];
        profile.House = strArray[1];
        profile.Class = strArray[2];
        profile.Rank = 0;
        profile.Graduation = str2.Substring(0, 4);
        profile.FullName = htmlDocument.DocumentNode.SelectSingleNode("//span[@class='ca t_12']").InnerText;
        MainProgram.Profile = profile;
        MainProgram.NotifyProfileRefresh();
        Filewrite.saveDataByKey("Info", JsonConvert.SerializeObject((object) MainProgram.Profile));
        Filewrite.saveDataByKey("House", profile.House);
      }
      catch (TaskCanceledException ex)
      {
        await CMS.GetProfile();
      }
      catch (TimeoutException ex)
      {
        await CMS.GetProfile();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public static async Task<List<Bulletin>> GetDailyBulletin()
    {
      List<Bulletin> bulletins = new List<Bulletin>();
      int num;
      try
      {
        string str1 = await (await CMS.client.PostAsync("https://www.alevel.com.cn/user/ajax/get_page_content/", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) new Dictionary<string, string>()
        {
          {
            "Model_kind",
            "daily_bulletin"
          },
          {
            "page",
            "1"
          },
          {
            "block_ID",
            "daily_bulletin_page_content"
          },
          {
            "category",
            "public"
          }
        }))).Content.ReadAsStringAsync();
        if (str1.Length < 10)
          return bulletins;
        string str2 = JToken.op_Explicit(((JObject) JsonConvert.DeserializeObject(str1))["page_content"]);
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str2);
        foreach (HtmlNode selectNode in (IEnumerable<HtmlNode>) htmlDocument.DocumentNode.SelectNodes("//tr"))
        {
          try
          {
            HtmlNodeCollection htmlNodeCollection = selectNode.SelectNodes("./td");
            if (htmlNodeCollection != null)
            {
              if (htmlNodeCollection.Count > 7)
              {
                Bulletin bulletin = new Bulletin()
                {
                  Applicant = CMS.ProcessImproperString(htmlNodeCollection[1].InnerText),
                  Subject = htmlNodeCollection[2].InnerText,
                  Category = htmlNodeCollection[3].InnerText,
                  InformTime = htmlNodeCollection[4].InnerText,
                  CreateTime = htmlNodeCollection[5].InnerText,
                  Ref = htmlNodeCollection[7].ChildNodes[1].Attributes["href"].Value
                };
                bulletin.Subject = CMS.ProcessImproperString(bulletin.Subject);
                bulletin.Category = CMS.ProcessImproperString(bulletin.Category);
                bulletin.CreateTime = CMS.ProcessImproperString(bulletin.CreateTime);
                bulletins.Add(bulletin);
              }
            }
          }
          catch (Exception ex)
          {
          }
        }
        Filewrite.saveDataByKey("Bulletin", JsonConvert.SerializeObject((object) bulletins));
        return bulletins;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return bulletins;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetDailyBulletin();
        case 2:
          return await CMS.GetDailyBulletin();
        default:
          bulletins = (List<Bulletin>) null;
          List<Bulletin> dailyBulletin;
          return dailyBulletin;
      }
    }

    private static string ProcessImproperString(string processed)
    {
      processed = processed.Replace("&nbsp;", "");
      return CMS.CompactWhitespaces(processed);
    }

    public static string CompactWhitespaces(string s)
    {
      StringBuilder sb = new StringBuilder(s);
      CMS.CompactWhitespaces(sb);
      return sb.ToString();
    }

    public static void CompactWhitespaces(StringBuilder sb)
    {
      if (sb.Length == 0)
        return;
      int index1 = 0;
      while (index1 < sb.Length && char.IsWhiteSpace(sb[index1]))
        ++index1;
      if (index1 == sb.Length)
      {
        sb.Length = 0;
      }
      else
      {
        int index2 = sb.Length - 1;
        while (index2 >= 0 && char.IsWhiteSpace(sb[index2]))
          --index2;
        int index3 = 0;
        bool flag = false;
        for (int index4 = index1; index4 <= index2; ++index4)
        {
          if (char.IsWhiteSpace(sb[index4]))
          {
            if (!flag)
            {
              flag = true;
              sb[index3] = ' ';
              ++index3;
            }
          }
          else
          {
            flag = false;
            sb[index3] = sb[index4];
            ++index3;
          }
        }
        sb.Length = index3;
      }
    }

    public static async Task<bool> CompleteHomework(string ID)
    {
      int num;
      try
      {
        return (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/homework/marktofinished/" + ID + "/")).IsSuccessStatusCode;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return false;
      }
      switch (num)
      {
        case 1:
          return await CMS.CompleteHomework(ID);
        case 2:
          return await CMS.CompleteHomework(ID);
        default:
          bool flag;
          return flag;
      }
    }

    public static async Task<bool> VerifyLoginState(int i = -999)
    {
      int num;
      try
      {
        if (MainProgram.isOffline || Connectivity.NetworkAccess != 4 || !CMS.LoggedIn)
          return false;
        bool flag = false;
        if ((DateTime.Now - CMS.LastLogin).Minutes < 1 && !flag)
          return true;
        CMS.LastLogin = DateTime.Now;
        return (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/")).StatusCode == HttpStatusCode.OK || (await CMS.Login(CMS.userID, CMS.passwordRaw)).Substring(0, 3).Equals("100");
      }
      catch (Exception ex)
      {
        num = 1;
      }
      if (num != 1)
      {
        bool flag;
        return flag;
      }
      Exception ex1 = ex;
      switch (ex1)
      {
        case TaskCanceledException _:
        case HttpRequestException _:
label_13:
          if ((await CMS.Login(CMS.userID, CMS.passwordRaw)).Substring(0, 3).Equals("100"))
            return true;
          MainProgram.Logout();
          return false;
        default:
          Diagnostics.ReportError(ex1);
          goto label_13;
      }
    }

    public static async Task<List<Notice>> GetNotice(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return new List<Notice>();
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        List<Notice> notice = new List<Notice>();
        HtmlNode htmlNode = htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@id,'cms-home-mytjgg-block')]");
        if (htmlNode != null)
        {
          foreach (HtmlNode childNode in (IEnumerable<HtmlNode>) htmlNode.ChildNodes)
          {
            if (childNode.HasChildNodes && childNode.ChildNodes.Count >= 5)
              notice.Add(new Notice()
              {
                Title = childNode.ChildNodes[3].InnerText.Remove(0, 1),
                Ref = childNode.ChildNodes[3].ChildNodes[1].GetAttributeValue("href", "NULL"),
                Time = childNode.ChildNodes[5].InnerText.Replace("&nbsp;", "")
              });
          }
        }
        Filewrite.saveDataByKey("Notice", JsonConvert.SerializeObject((object) notice));
        return notice;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<Notice>();
      }
      switch (num)
      {
        case 1:
          return await CMS.GetNotice();
        case 2:
          return await CMS.GetNotice(i - 1);
        default:
          List<Notice> notice1;
          return notice1;
      }
    }

    public static async Task<List<Activity>> GetActivity(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return new List<Activity>();
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/ecaclass/student/" + CMS.userID + "/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        HtmlNodeCollection htmlNodeCollection = htmlDocument.DocumentNode.SelectNodes("//table[@class='mark_tabl a12']")[1].SelectNodes("./tr");
        htmlNodeCollection.RemoveAt(0);
        List<Activity> activity = new List<Activity>();
        foreach (HtmlNode htmlNode in (IEnumerable<HtmlNode>) htmlNodeCollection)
        {
          if (htmlNode.ChildNodes.Count >= 17)
            activity.Add(new Activity()
            {
              Date = CMS.ProcessImproperString(htmlNode.ChildNodes[3].InnerText),
              Type = CMS.ProcessImproperString(htmlNode.ChildNodes[5].InnerText),
              Kind = CMS.ProcessImproperString(htmlNode.ChildNodes[7].InnerText),
              Teacher = CMS.ProcessImproperString(htmlNode.ChildNodes[9].InnerText),
              Recorder = CMS.ProcessImproperString(htmlNode.ChildNodes[11].InnerText),
              Count = CMS.ProcessImproperString(htmlNode.ChildNodes[13].InnerText),
              Timespan = CMS.ProcessImproperString(htmlNode.ChildNodes[15].InnerText),
              Remark = CMS.ProcessImproperString(htmlNode.ChildNodes[17].InnerText)
            });
        }
        return activity;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<Activity>();
      }
      switch (num)
      {
        case 1:
          return await CMS.GetActivity();
        case 2:
          return await CMS.GetActivity(i - 1);
        default:
          List<Activity> activity1;
          return activity1;
      }
    }

    public static async Task<List<Report>> GetReportList(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return new List<Report>();
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/report/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        HtmlNodeCollection htmlNodeCollection = htmlDocument.DocumentNode.SelectNodes("//table[@class='mark_tabl a12']");
        htmlNodeCollection.RemoveAt(0);
        List<Report> reportList = new List<Report>();
        if (htmlNodeCollection.Count <= 0)
          return reportList;
        foreach (HtmlNode htmlNode1 in (IEnumerable<HtmlNode>) htmlNodeCollection)
        {
          HtmlNodeCollection childNodes = htmlNode1.ChildNodes;
          Report report = new Report();
          foreach (HtmlNode htmlNode2 in (IEnumerable<HtmlNode>) childNodes)
          {
            if (htmlNode2.ChildNodes.Count >= 4)
            {
              report.Title = CMS.ProcessImproperString(htmlNode2.ChildNodes[3].InnerText);
              report.Ref = CMS.ProcessImproperString(htmlNode2.ChildNodes[3].FirstChild.Attributes["href"].Value);
              report.TestDay = CMS.ProcessImproperString(htmlNode2.ChildNodes[5].InnerText);
              reportList.Add(report);
            }
          }
        }
        return reportList;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<Report>();
      }
      switch (num)
      {
        case 1:
          return await CMS.GetReportList();
        case 2:
          return await CMS.GetReportList(i - 1);
        default:
          List<Report> reportList1;
          return reportList1;
      }
    }

    public static async Task<ReportRecords> GetReport(string href, int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return new ReportRecords() { Success = false };
      ReportRecords report = new ReportRecords();
      HtmlDocument mainContent = new HtmlDocument();
      try
      {
        HttpResponseMessage async = await CMS.client.GetAsync("https://www.alevel.com.cn" + href);
        ReportRecords reportRecords = report;
        reportRecords.HtmlData = await async.Content.ReadAsStringAsync();
        reportRecords = (ReportRecords) null;
        report.Success = true;
        mainContent.LoadHtml(report.HtmlData);
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        Console.WriteLine((object) ex);
        return new ReportRecords() { Success = false };
      }
      int num;
      try
      {
        HtmlNodeCollection htmlNodeCollection1 = mainContent.DocumentNode.SelectNodes("//div[@class='tlisttop_x']");
        HtmlNodeCollection htmlNodeCollection2 = mainContent.DocumentNode.SelectNodes("//div[@class='hb top5']");
        if (htmlNodeCollection1 == null || htmlNodeCollection2 == null)
        {
          report.CanParse = false;
          return report;
        }
        for (int index = 0; index < htmlNodeCollection1.Count; ++index)
        {
          HtmlNode htmlNode1 = htmlNodeCollection1[index];
          HtmlNode htmlNode2 = htmlNodeCollection2[index];
          ReportRecord reportRecord = new ReportRecord();
          string[] strArray1 = htmlNode1.ChildNodes[1].InnerText.Split(new string[1]
          {
            "&nbsp;"
          }, StringSplitOptions.RemoveEmptyEntries);
          if (strArray1.Length >= 2)
            reportRecord.Grade = strArray1[1];
          if (strArray1.Length >= 1)
            reportRecord.Subject = strArray1[0];
          string[] strArray2 = htmlNode1.ChildNodes[5].InnerText.Split(new string[1]
          {
            "&nbsp;"
          }, StringSplitOptions.RemoveEmptyEntries);
          if (strArray2.Length >= 2)
            reportRecord.Score = strArray2[1].Remove(0, 3);
          if (strArray2.Length >= 1)
            reportRecord.Level = strArray2[0].Remove(0, 3);
          HtmlNode htmlNode3 = htmlNode2.SelectSingleNode(".//div[@class='t_12 dapyeve top5 m_bottom10']");
          if (htmlNode3 != null)
            reportRecord.Comment = CMS.ProcessImproperString(htmlNode3.InnerText.Remove(0, 3));
          if (htmlNode2.ChildNodes.Count >= 2)
            reportRecord.AverageScore = CMS.ProcessImproperString(htmlNode2.ChildNodes[1].InnerText.Remove(0, 4));
          report.Records.Add(reportRecord);
        }
        report.CanParse = true;
        return report;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        report.CanParse = false;
        return report;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetReport(href);
        case 2:
          return await CMS.GetReport(href, i - 1);
        default:
          report = (ReportRecords) null;
          mainContent = (HtmlDocument) null;
          ReportRecords report1;
          return report1;
      }
    }

    public static async Task<List<CalendarEvent>> GetCalendar(DateTime date, int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return (List<CalendarEvent>) null;
      int num;
      try
      {
        string str1 = await (await CMS.client.PostAsync("https://www.alevel.com.cn/user/getcalendarbyday/", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) new Dictionary<string, string>()
        {
          {
            "theday",
            date.ToString("yyyy-MM-dd")
          },
          {
            "kind",
            "-1"
          }
        }))).Content.ReadAsStringAsync();
        List<CalendarEvent> calendar = new List<CalendarEvent>();
        JObject jobject = (JObject) JsonConvert.DeserializeObject(str1);
        string str2 = JToken.op_Explicit(jobject["calendarinfo"]);
        if (JToken.op_Explicit(jobject["rows"]) < 2)
          return calendar;
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str2);
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectNodes("//td");
        if (htmlNodeCollection1 != null)
        {
          foreach (HtmlNode htmlNode1 in (IEnumerable<HtmlNode>) htmlNodeCollection1)
          {
            CalendarEvent calendarEvent = new CalendarEvent();
            HtmlNodeCollection htmlNodeCollection2 = htmlNode1.SelectNodes(".//strong");
            if (htmlNodeCollection2 != null)
            {
              foreach (HtmlNode htmlNode2 in (IEnumerable<HtmlNode>) htmlNodeCollection2)
              {
                if (!calendarEvent.Type.Contains(htmlNode2.InnerText))
                  calendarEvent.Type.Add(htmlNode2.InnerText);
              }
            }
            HtmlNodeCollection htmlNodeCollection3 = htmlNode1.SelectNodes(".//span");
            if (htmlNodeCollection3 != null && htmlNodeCollection3.Count >= 2)
            {
              calendarEvent.Title = CMS.ProcessImproperString(htmlNodeCollection3[1].GetDirectInnerText());
              if (calendarEvent.Title.Length >= 4)
                calendarEvent.Title = calendarEvent.Title.Remove(0, 3);
            }
            calendar.Add(calendarEvent);
          }
        }
        return calendar;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return (List<CalendarEvent>) null;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetCalendar(date);
        case 2:
          return await CMS.GetCalendar(date, i - 1);
        default:
          List<CalendarEvent> calendar1;
          return calendar1;
      }
    }

    public static async Task<string> GetBulletinContent(string href, int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return (string) null;
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn" + href)).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        return htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@class, 'cn_div')]").InnerHtml;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return (string) null;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetBulletinContent(href);
        case 2:
          return await CMS.GetBulletinContent(href, i - 1);
        default:
          string bulletinContent;
          return bulletinContent;
      }
    }

    public static async Task<string> GetNoticeContent(string href, int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return (string) null;
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn" + href)).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        return htmlDocument.DocumentNode.SelectSingleNode("//div[contains(@class, 'msncontent')]").InnerHtml;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return (string) null;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetNoticeContent(href);
        case 2:
          return await CMS.GetNoticeContent(href, i - 1);
        default:
          string noticeContent;
          return noticeContent;
      }
    }

    public static async Task<ProfileInfo> GetUserInfo(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return (ProfileInfo) null;
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        string innerText1 = htmlDocument.DocumentNode.SelectSingleNode("//div[@class='sname']").InnerText;
        string innerText2 = htmlDocument.DocumentNode.SelectSingleNode("//div[@class='t_16 b engnem']").InnerText;
        string[] strArray = innerText1.Split(new string[1]
        {
          "&nbsp;&nbsp;"
        }, StringSplitOptions.None);
        ProfileInfo userInfo = new ProfileInfo();
        HtmlNodeCollection htmlNodeCollection = htmlDocument.DocumentNode.SelectNodes("//div[@class='skauyv t_center']");
        userInfo.Name = innerText2;
        userInfo.Number = strArray[0].Split('(', ')')[1];
        userInfo.House = strArray[1];
        userInfo.Class = strArray[2];
        userInfo.Mobile = htmlNodeCollection[0].ChildNodes[1].InnerText;
        userInfo.Email = htmlNodeCollection[0].ChildNodes[4].InnerText;
        HtmlNodeCollection childNodes = htmlNodeCollection[1].ChildNodes;
        userInfo.PlaceOfIssues = childNodes[1].ChildNodes[1].InnerText;
        userInfo.HomeAddress = childNodes[1].ChildNodes[3].InnerText;
        userInfo.Birthday = childNodes[3].ChildNodes[1].InnerText;
        userInfo.ID = childNodes[3].ChildNodes[3].InnerText;
        userInfo.HealthInfo = childNodes[3].ChildNodes[7].InnerText;
        return userInfo;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return (ProfileInfo) null;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetUserInfo(i - 1);
        case 2:
          return await CMS.GetUserInfo(i - 1);
        default:
          ProfileInfo userInfo1;
          return userInfo1;
      }
    }

    public static async Task<List<ECA>> GetECAAttendance(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return (List<ECA>) null;
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/ecaclass/student/" + CMS.userID + "/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectNodes("//table[@class='mark_tabl a12']")[0].SelectNodes("./tr");
        htmlNodeCollection1.RemoveAt(0);
        List<ECA> ecaAttendance1 = new List<ECA>();
        foreach (HtmlNode htmlNode1 in (IEnumerable<HtmlNode>) htmlNodeCollection1)
        {
          ECA eca = new ECA();
          HtmlNodeCollection htmlNodeCollection2 = htmlNode1.SelectNodes("./td");
          if (htmlNodeCollection2 != null && htmlNodeCollection2.Count >= 3)
          {
            eca.day = CMS.ProcessImproperString(htmlNodeCollection2[1].InnerText);
            eca.name = CMS.ProcessImproperString(htmlNodeCollection2[2].InnerText);
            eca.teacher = CMS.ProcessImproperString(htmlNodeCollection2[3].InnerText);
            htmlNodeCollection2.RemoveAt(0);
            htmlNodeCollection2.RemoveAt(0);
            htmlNodeCollection2.RemoveAt(0);
            htmlNodeCollection2.RemoveAt(0);
            foreach (HtmlNode htmlNode2 in (IEnumerable<HtmlNode>) htmlNodeCollection2)
            {
              ECAAttendance ecaAttendance2 = new ECAAttendance();
              if (htmlNode2.ChildNodes.Count >= 3)
              {
                HtmlNode htmlNode3 = htmlNode2.SelectSingleNode("./img");
                ecaAttendance2.date = htmlNode2.GetAttributeValue("title", "unknown");
                ecaAttendance2.state = htmlNode3.GetAttributeValue("alt", "Unrecorded");
              }
              else
              {
                ecaAttendance2.date = htmlNode2.GetAttributeValue("title", "unknown");
                ecaAttendance2.state = "Unrecorded";
              }
              eca.attendance.Add(ecaAttendance2);
            }
            ecaAttendance1.Add(eca);
          }
        }
        return ecaAttendance1;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return (List<ECA>) null;
      }
      switch (num)
      {
        case 1:
          return await CMS.GetECAAttendance();
        case 2:
          return await CMS.GetECAAttendance(i - 1);
        default:
          List<ECA> ecaAttendance;
          return ecaAttendance;
      }
    }

    public static async Task<List<Leave>> GetLeave(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return new List<Leave>();
      int num;
      try
      {
        string str = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/studentleave/list/ps/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        List<Leave> leave = new List<Leave>();
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectNodes("//tr");
        htmlNodeCollection1.RemoveAt(0);
        foreach (HtmlNode htmlNode in (IEnumerable<HtmlNode>) htmlNodeCollection1)
        {
          HtmlNodeCollection htmlNodeCollection2 = htmlNode.SelectNodes("./td");
          if (htmlNodeCollection2.Count >= 7)
            leave.Add(new Leave()
            {
              fromdate = CMS.ProcessImproperString(htmlNodeCollection2[2].InnerText),
              todate = CMS.ProcessImproperString(htmlNodeCollection2[3].InnerText),
              applicationdate = CMS.ProcessImproperString(htmlNodeCollection2[4].InnerText),
              duration = CMS.ProcessImproperString(htmlNodeCollection2[5].InnerText),
              state = CMS.ProcessImproperString(htmlNodeCollection2[7].InnerText)
            });
        }
        return leave;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<Leave>();
      }
      switch (num)
      {
        case 1:
          return await CMS.GetLeave();
        case 2:
          return await CMS.GetLeave(i - 1);
        default:
          List<Leave> leave1;
          return leave1;
      }
    }

    public static async Task<List<AchivementStrand>> GetGlobalCitizenship(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return new List<AchivementStrand>();
      int num;
      try
      {
        DateTime now = DateTime.Now;
        int year = now.Year;
        now = DateTime.Now;
        if (now.Month < 8)
          --year;
        string str = await (await CMS.client.GetAsync(string.Format("https://www.alevel.com.cn/user/{0}/achievement/summary_detail_print/{1}/", (object) CMS.userID, (object) year))).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        List<AchivementStrand> globalCitizenship = new List<AchivementStrand>();
        HtmlNodeCollection source = htmlDocument.DocumentNode.SelectNodes("//table")[1].SelectNodes("./tr");
        source.RemoveAt(0);
        AchivementStrand achivementStrand = (AchivementStrand) null;
        foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>) source).ToList<HtmlNode>())
        {
          HtmlNodeCollection htmlNodeCollection = htmlNode.SelectNodes("./td");
          if (htmlNodeCollection != null && htmlNodeCollection.Count > 3)
          {
            if (htmlNodeCollection.Count >= 5)
            {
              if (achivementStrand != null)
                globalCitizenship.Add(achivementStrand);
              achivementStrand = new AchivementStrand();
              achivementStrand.name = CMS.ProcessImproperString(htmlNodeCollection[0].InnerText);
              htmlNodeCollection.RemoveAt(0);
            }
            achivementStrand.substands.Add(new AchivementSubstand()
            {
              level = CMS.ProcessImproperString(htmlNodeCollection[0].InnerText),
              involvement = CMS.ProcessImproperString(htmlNodeCollection[1].InnerText),
              value = CMS.ProcessImproperString(htmlNodeCollection[2].InnerText),
              total = CMS.ProcessImproperString(htmlNodeCollection[3].InnerText)
            });
          }
        }
        HtmlNode htmlNode1 = ((IEnumerable<HtmlNode>) source).LastOrDefault<HtmlNode>();
        if (htmlNode1 != null)
        {
          HtmlNodeCollection htmlNodeCollection = htmlNode1.SelectNodes("./td");
          globalCitizenship.Add(new AchivementStrand()
          {
            substands = {
              new AchivementSubstand()
              {
                level = "Academic Total",
                total = CMS.ProcessImproperString(htmlNodeCollection[1].InnerText)
              }
            }
          });
        }
        return globalCitizenship;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<AchivementStrand>();
      }
      switch (num)
      {
        case 1:
          return await CMS.GetGlobalCitizenship();
        case 2:
          return await CMS.GetGlobalCitizenship(i - 1);
        default:
          List<AchivementStrand> globalCitizenship1;
          return globalCitizenship1;
      }
    }

    public static async Task<List<Course>> GetCourseInfo(int i = 3)
    {
      if (!await CMS.VerifyLoginState() || i <= 0)
        return new List<Course>();
      int num;
      try
      {
        List<Course> courses = new List<Course>();
        Dictionary<string, string> dictionary = new Dictionary<string, string>();
        dictionary.Add("sid", CMS.userID.Substring(1));
        int year = DateTime.Now.Year;
        if (DateTime.Now.Month < 8)
          --year;
        dictionary.Add("theyear", year.ToString());
        string str = JToken.op_Explicit(((JObject) JsonConvert.DeserializeObject(await (await CMS.client.PostAsync("https://www.alevel.com.cn/user/getstudentcoursedetail/", (HttpContent) new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>) dictionary))).Content.ReadAsStringAsync()))["html_str"]);
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str);
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectNodes("//tr");
        htmlNodeCollection1.RemoveAt(0);
        htmlNodeCollection1.RemoveAt(htmlNodeCollection1.Count - 1);
        htmlNodeCollection1.RemoveAt(htmlNodeCollection1.Count - 1);
        foreach (HtmlNode htmlNode in (IEnumerable<HtmlNode>) htmlNodeCollection1)
        {
          HtmlNodeCollection htmlNodeCollection2 = htmlNode.SelectNodes(".//td");
          if (htmlNodeCollection2.Count > 2)
            courses.Add(new Course()
            {
              name = htmlNodeCollection2[1].InnerText,
              teacher = htmlNodeCollection2[2].InnerText
            });
        }
        return courses;
      }
      catch (TaskCanceledException ex)
      {
        num = 1;
      }
      catch (TimeoutException ex)
      {
        num = 2;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return new List<Course>();
      }
      switch (num)
      {
        case 1:
          return await CMS.GetCourseInfo();
        case 2:
          return await CMS.GetCourseInfo();
        default:
          List<Course> courseInfo;
          return courseInfo;
      }
    }

    public static Tuple<TimeSpan, TimeSpan> GetPeriodByIndex(string Grade, string ID)
    {
      switch (ID)
      {
        case "1":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(8, 0, 0), new TimeSpan(8, 40, 0));
        case "10":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(15, 50, 0), new TimeSpan(16, 30, 0));
        case "11":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(16, 30, 0), new TimeSpan(17, 30, 0));
        case "12":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(17, 30, 0), new TimeSpan(18, 30, 0));
        case "13":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(19, 0, 0), new TimeSpan(20, 0, 0));
        case "14":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(20, 0, 0), new TimeSpan(21, 0, 0));
        case "15":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(20, 0, 0), new TimeSpan(21, 0, 0));
        case "2":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(8, 40, 0), new TimeSpan(9, 20, 0));
        case "3":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(9, 30, 0), new TimeSpan(10, 10, 0));
        case "4":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(10, 10, 0), new TimeSpan(10, 50, 0));
        case "5":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(11, 10, 0), new TimeSpan(11, 50, 0));
        case "6":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(11, 50, 0), new TimeSpan(12, 30, 0));
        case "7":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(13, 40, 0), new TimeSpan(14, 20, 0));
        case "8":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(14, 20, 0), new TimeSpan(15, 0, 0));
        case "9":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(15, 10, 0), new TimeSpan(15, 50, 0));
        case "Lunchtime":
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(12, 30, 0), new TimeSpan(13, 40, 0));
        default:
          return new Tuple<TimeSpan, TimeSpan>(new TimeSpan(21, 0, 0), new TimeSpan(23, 0, 0));
      }
    }

    public static Tuple<TimeSpan, TimeSpan> GetPeriodByString(string timeString)
    {
      string[] strArray = timeString.Split('-', StringSplitOptions.None);
      string s1 = strArray[0];
      string s2 = strArray[1];
      return new Tuple<TimeSpan, TimeSpan>(TimeSpan.Parse(s1), TimeSpan.Parse(s2));
    }

    public static int GetDayOfWeekFromStartOfString(string dateString)
    {
      if (dateString.Length < 6)
        return -1;
      switch (dateString[0])
      {
        case 'F':
          return 4;
        case 'M':
          return 0;
        case 'T':
          switch (dateString[1])
          {
            case 'h':
              return 3;
            case 'u':
              return 1;
            default:
              return -1;
          }
        case 'W':
          return 2;
        default:
          return -1;
      }
    }

    public static async Task<Dictionary<int, Session>> FetchMorningRegistration()
    {
      Dictionary<int, Session> dictionary = new Dictionary<int, Session>();
      try
      {
        if (!await CMS.VerifyLoginState())
          return dictionary;
        string str1 = await (await CMS.client.GetAsync("https://www.alevel.com.cn/user/" + CMS.userID + "/curriculum/")).Content.ReadAsStringAsync();
        HtmlDocument htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(str1);
        HtmlNodeCollection htmlNodeCollection1 = htmlDocument.DocumentNode.SelectSingleNode("//table[@class=\"mark_tabl a12\"]").SelectNodes("tr");
        char[] chArray = new char[2]{ '\t', '\n' };
        foreach (HtmlNode htmlNode in (IEnumerable<HtmlNode>) htmlNodeCollection1)
        {
          HtmlNodeCollection htmlNodeCollection2 = htmlNode.SelectNodes("td");
          if (htmlNodeCollection2 != null)
          {
            string dateString = htmlNodeCollection2[0].InnerText.Trim(chArray);
            foreach (string str2 in htmlNodeCollection2[1].InnerText.Split("\n", StringSplitOptions.None))
            {
              string str3 = str2.Trim(chArray);
              if (str3.StartsWith("MR"))
              {
                int fromStartOfString = CMS.GetDayOfWeekFromStartOfString(dateString);
                Tuple<TimeSpan, TimeSpan> periodByString = CMS.GetPeriodByString(((IEnumerable<string>) ((IEnumerable<string>) str3.Split(')', StringSplitOptions.None)).First<string>().Split('(', StringSplitOptions.None)).Last<string>());
                Session session = new Session()
                {
                  Name = str3,
                  day = fromStartOfString,
                  subjectName = "Morning Registration"
                };
                session.className = ((IEnumerable<string>) ((IEnumerable<string>) session.Name.Split('-', StringSplitOptions.None)).Last<string>().Split('(', StringSplitOptions.None)).First<string>().TrimEnd(' ');
                session.startTime = periodByString.Item1;
                session.endTime = periodByString.Item2;
                session.teacher = "FT";
                session.classroom = ((IEnumerable<string>) str3.Split("(", StringSplitOptions.None)).Last<string>().TrimEnd(')');
                dictionary[fromStartOfString] = session;
              }
            }
          }
        }
        return dictionary;
      }
      catch (ArgumentOutOfRangeException ex)
      {
        return dictionary;
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
        return dictionary;
      }
    }
  }
}
