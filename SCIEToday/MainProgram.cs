// Decompiled with JetBrains decompiler
// Type: SCIEToday.MainProgram
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using OneSignalSDK.Xamarin;
using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public static class MainProgram
  {
    public static 
    #nullable disable
    Dictionary<int, Day> TimetableDay = new Dictionary<int, Day>();
    public static Dictionary<int, Session> MorningRegistration = new Dictionary<int, Session>();
    public static Dictionary<int, Day> ProcessedTimetableDay = new Dictionary<int, Day>();
    public static List<Subject> Assessments;
    public static Homeworks Homeworks;
    public static Profile Profile = new Profile();
    public static MainPageDetail mainPage;
    public static TimetablePageBaseViewModel timetablePage;
    public static AssessmentPageViewModel assessmentViewModel;
    public static HomePageViewModel homepageViewModel;
    public static string usernamePlaceHolder;
    public static string passwordPlaceHolder;
    private static DateTime lastRefresh = DateTime.Now;
    public static CultureInfo culture = new CultureInfo("en-US");
    public static SnowfallPopup snowfallPage;
    public static int christmasGiftCount = 0;
    public static bool isOffline;
    public static string appVersion = "1.98.6";
    private static bool IsRefreshingGlobalData = false;
    public static int FailedTime = 0;
    public static bool failedBann;

    public static event MainProgram.EventHandler TimetableRefresh = () => { };

    public static void NotifyTimetableRefresh() => MainProgram.TimetableRefresh();

    public static event MainProgram.EventHandler AssessmentRefresh = () => { };

    public static void NotifyAssessmentRefresh() => MainProgram.AssessmentRefresh();

    public static event MainProgram.EventHandler HomeworkRefresh = () => { };

    public static void NotifyHomeworkRefresh() => MainProgram.HomeworkRefresh();

    public static event MainProgram.EventHandler ProfileRefresh = () => { };

    public static void NotifyProfileRefresh() => MainProgram.ProfileRefresh();

    public static event MainProgram.EventHandler BannerRefresh = () => { };

    public static void NotifyBannerChange() => MainProgram.BannerRefresh();

    public static event MainProgram.EventHandler ThemeRefresh = () => { };

    public static void NotifyThemeRefresh() => MainProgram.ThemeRefresh();

    public static event MainProgram.EventHandler GeneralRefresh = () => { };

    public static void TriggerGeneralRefresh() => MainProgram.GeneralRefresh();

    public static event MainProgram.EventHandler OnAppAppear = () => { };

    public static void AppearApp() => MainProgram.OnAppAppear();

    public static async Task PreInit()
    {
      CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
      CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");
      DateTime.TryParse(await Filewrite.loadDataByKey("lastrefresh", DateTime.Now.ToString()), out MainProgram.lastRefresh);
      if (!(await Filewrite.loadDataByKey("LoggedIn") == "true"))
        return;
      await MainProgram.LoadCacheData();
    }

    public static async void PostInit()
    {
      if (!Preferences.Get("ChristmasFirst", false))
      {
        await ThemeManager.SetBanner(new Banner()
        {
          id = "DEV_Christmas",
          name = "Christmas",
          description = "Special Christmas Banner",
          isLocal = false,
          link = "https://file.sciedev.com/christmas/christmas.html",
          type = "html",
          version = "0.4.4"
        });
        Preferences.Set("ChristmasFirst", true);
      }
      MainProgram.RefreshTheme();
      if (Preferences.Get("token", "").Length != 40)
      {
        int num = await MainProgram.ReconfirmLogin(true) ? 1 : 0;
      }
      if (await Filewrite.loadDataByKey("LoggedIn") != "true")
      {
        MainProgram.mainPage.LoginPage();
      }
      else
      {
        if (MainProgram.isOffline)
          return;
        if (await MainProgram.ReconfirmLogin())
          await MainProgram.RefreshGlobalData();
        else
          MainProgram.Logout();
      }
    }

    public static async Task RefreshGlobalData()
    {
      bool flag = false;
      while (MainProgram.IsRefreshingGlobalData)
      {
        await Task.Delay(100);
        flag = true;
      }
      if (flag)
        return;
      MainProgram.IsRefreshingGlobalData = true;
      try
      {
        MainProgram.lastRefresh = DateTime.Now;
        await MainProgram.UpdateCMSCoreData();
        MainProgram.UpdateUserMeta(await Filewrite.loadDataByKey("Username"));
        DateTime now = DateTime.Now;
        DateTime dateTime = DateTime.Now;
        dateTime = dateTime.AddDays(-5.0);
        string def = dateTime.ToString();
        if ((now - DateTime.Parse(await Filewrite.loadDataByKey("UpdateCheck", def))).TotalHours > 1.0)
        {
          dateTime = DateTime.Now;
          Filewrite.saveDataByKey("UpdateCheck", dateTime.ToString());
          MainProgram.CheckUpdate();
        }
        MainProgram.TriggerGeneralRefresh();
      }
      catch (TaskCanceledException ex)
      {
      }
      catch (Exception ex)
      {
        SCIEToday.Diagnostics.ReportError(ex);
      }
      MainProgram.IsRefreshingGlobalData = false;
    }

    private static async void CheckUpdate()
    {
      try
      {
        if (MainProgram.isOffline)
          return;
        string ver = await HttpManager.Version();
        if (new Version(ver) > new Version(MainProgram.appVersion))
          Device.BeginInvokeOnMainThread((Action) (() => MainProgram.UpdateAlert(ver)));
      }
      catch (Exception ex)
      {
      }
    }

    private static async void UpdateAlert(string ver)
    {
      if (!await ((Page) MainProgram.mainPage).DisplayAlert("New Version Available", "SCIEToday " + ver + " is now available, would you like to update?", "Yes", "Later"))
        return;
      if (Device.RuntimePlatform == "iOS")
        await Browser.OpenAsync("https://apps.apple.com/zh-cn/app/scie-today/id1549542111", (BrowserLaunchMode) 1);
      else
        await Browser.OpenAsync("https://scie.today", (BrowserLaunchMode) 1);
    }

    private static async Task LoadCacheData()
    {
      try
      {
        await Task.WhenAll(MainProgram.LoadCacheGeneralInfo(), MainProgram.LoadCacheAssessment(), MainProgram.LoadCacheTimetableDay(), MainProgram.LoadCacheHomework());
      }
      catch (Exception ex)
      {
        SCIEToday.Diagnostics.ReportError(ex);
      }
    }

    private static async Task LoadCacheGeneralInfo()
    {
      try
      {
        MainProgram.Profile = JsonConvert.DeserializeObject<Profile>(await Filewrite.loadDataByKey("Info"));
        MainProgram.NotifyProfileRefresh();
        await ThemeManager.updateThemeAsync(MainProgram.Profile);
      }
      catch (Exception ex)
      {
        MainProgram.Profile = new Profile();
      }
    }

    private static async Task LoadCacheTimetableDay()
    {
      try
      {
        MainProgram.TimetableDay = JsonConvert.DeserializeObject<Dictionary<int, Day>>(await Filewrite.loadDataByKey("Timetable"));
        MainProgram.MorningRegistration = JsonConvert.DeserializeObject<Dictionary<int, Session>>(await Filewrite.loadDataByKey("MorningRegistration"));
        MainProgram.ProcessedTimetableDay = new Dictionary<int, Day>((IDictionary<int, Day>) MainProgram.TimetableDay);
        foreach (KeyValuePair<int, Session> keyValuePair in MainProgram.MorningRegistration)
        {
          MainProgram.ProcessedTimetableDay[keyValuePair.Key].allSession.Insert(0, keyValuePair.Value);
          MainProgram.ProcessedTimetableDay[keyValuePair.Key].activeSession.Insert(0, keyValuePair.Value);
        }
        MainProgram.NotifyTimetableRefresh();
      }
      catch (Exception ex)
      {
        MainProgram.TimetableDay = new Dictionary<int, Day>();
      }
    }

    private static async Task LoadCacheAssessment()
    {
      try
      {
        MainProgram.Assessments = JsonConvert.DeserializeObject<List<Subject>>(await Filewrite.loadDataByKey("Assessment"));
        MainProgram.NotifyAssessmentRefresh();
      }
      catch (Exception ex)
      {
        MainProgram.Assessments = new List<Subject>();
      }
    }

    private static async Task LoadCacheHomework()
    {
      try
      {
        MainProgram.Homeworks = JsonConvert.DeserializeObject<Homeworks>(await Filewrite.loadDataByKey("Homework"));
        MainProgram.NotifyHomeworkRefresh();
      }
      catch (Exception ex)
      {
        MainProgram.Homeworks = new Homeworks();
      }
    }

    public static async Task<bool> ReconfirmLogin(bool forgetCookie = false)
    {
      string _userid = await Filewrite.loadDataByKey("Username");
      string str = await CMS.Login(_userid, await Filewrite.loadDataByKey("Password"), forgetCookie);
      _userid = (string) null;
      return str.Substring(0, 3) == "100";
    }

    public static async void RefreshTheme()
    {
      await MainProgram.mainPage.ChangeThemeAsync(MainProgram.Profile);
    }

    private static async void UpdateUserMeta(string sid)
    {
      try
      {
        await HttpManager.GetUserTheme();
        MainProgram.RefreshTheme();
        if (DevicePlatform.op_Equality(DeviceInfo.Platform, DevicePlatform.iOS) && OneSignal.Default.NotificationPermission == 2)
        {
          string str = await Filewrite.loadDataByKey("sid_for_external");
          if (str != sid)
          {
            if (str != "")
            {
              int num1 = await OneSignal.Default.RemoveExternalUserId() ? 1 : 0;
            }
            int num2 = await OneSignal.Default.SetExternalUserId(sid) ? 1 : 0;
            Filewrite.saveDataByKey("sid_for_external", sid);
          }
        }
        int christmasGiftsCount = await HttpManager.GetChristmasGiftsCount();
        if (MainProgram.christmasGiftCount != christmasGiftsCount)
        {
          MainProgram.christmasGiftCount = christmasGiftsCount;
          MainProgram.NotifyBannerChange();
        }
        MainProgram.NonEssentialServiceUpdate();
      }
      catch (Exception ex)
      {
        SCIEToday.Diagnostics.ReportError(ex);
      }
    }

    public static async void NonEssentialServiceUpdate()
    {
      try
      {
        switch (await HttpManager.IsCapabilitiesEnabled())
        {
          case "yes":
            Filewrite.saveDataByKey("capabilities", "true");
            break;
          case "no":
            Filewrite.saveDataByKey("capabilities", "false");
            break;
        }
        if (Preferences.Get("BannerIsLocal", true))
          return;
        Banner banner = JsonConvert.DeserializeObject<Banner>(Preferences.Get("BannerJson", ""));
        Banner banner1 = await HttpManager.GetBanner(Preferences.Get("Banner", ""));
        if (banner1 != null && (banner != null && banner.version != banner1.version || banner == null))
          await ThemeManager.SetBanner(banner1);
        banner = (Banner) null;
      }
      catch (Exception ex)
      {
        SCIEToday.Diagnostics.ReportError(ex);
      }
    }

    private static async Task UpdateCMSCoreData()
    {
      try
      {
        Stopwatch sw = Stopwatch.StartNew();
        await Task.WhenAll(CMS.GetProfile(), CMS.GetProcessedTimetable(), CMS.GetAssessments(), CMS.GetHomework());
        MainProgram.mainPage.Notification("CMS Updated");
        sw.Stop();
        sw = (Stopwatch) null;
      }
      catch (TaskCanceledException ex)
      {
        await MainProgram.UpdateCMSCoreData();
      }
      catch (Exception ex)
      {
        MainProgram.Logout();
        SCIEToday.Diagnostics.ReportError(ex);
      }
    }

    public static async void AppAppear()
    {
      MainProgram.AppearApp();
      int num = int.Parse(await Filewrite.loadDataByKey("UsedTime", "0")) + 1;
      Filewrite.saveDataByKey("UsedTime", num.ToString());
      if (num % 7 == 0)
        MainProgram.RequestReviewDelayed();
      if ((DateTime.Now - MainProgram.lastRefresh).Seconds <= 30 || MainProgram.isOffline)
        return;
      await MainProgram.RefreshGlobalData();
    }

    public static async void RequestReviewDelayed()
    {
      await Task.Delay(5000);
      App.ReviewPrompt.RequestReview();
    }

    public static async void Logout()
    {
      int num = await OneSignal.Default.RemoveExternalUserId() ? 1 : 0;
      Filewrite.saveDataByKey("sid_for_external", "");
      MainProgram.FailedTime = 0;
      Filewrite.saveDataByKey("LoggedIn", "false");
      Preferences.Set("token", "");
      MainProgram.mainPage.LoginPage();
    }

    public static Subject GetSubjectByName(string subject)
    {
      for (int index = 0; index < MainProgram.Assessments.Count; ++index)
      {
        if (MainProgram.Assessments[index].subjectName == subject)
          return MainProgram.Assessments[index];
      }
      return (Subject) null;
    }

    public static Subject GetSubjectByClass(string _class)
    {
      for (int index = 0; index < MainProgram.Assessments.Count; ++index)
      {
        if (MainProgram.Assessments[index].className == _class)
          return MainProgram.Assessments[index];
      }
      return (Subject) null;
    }

    public static Session UpcomingSession()
    {
      if (MainProgram.ProcessedTimetableDay.Count < 5 || MainProgram.ProcessedTimetableDay.Count <= 0)
        return (Session) null;
      int dayOfWeek = (int) DateTime.Now.DayOfWeek;
      TimeSpan timeOfDay = DateTime.Now.TimeOfDay;
      if (dayOfWeek == 0 || dayOfWeek == 6)
      {
        List<Session> activeSession = MainProgram.ProcessedTimetableDay[0].activeSession;
        return activeSession.Count > 0 ? activeSession[0] : (Session) null;
      }
      int key = dayOfWeek - 1;
      List<Session> activeSession1 = MainProgram.ProcessedTimetableDay[key].activeSession;
      if (activeSession1.Count <= 0)
        return (Session) null;
      for (int index = 0; index < activeSession1.Count; ++index)
      {
        if (timeOfDay < activeSession1[index].startTime)
          return activeSession1[index];
      }
      if (key >= 4)
      {
        List<Session> activeSession2 = MainProgram.ProcessedTimetableDay[0].activeSession;
        return activeSession2.Count > 0 ? activeSession2[0] : (Session) null;
      }
      return MainProgram.ProcessedTimetableDay[key + 1].activeSession.Count > 0 ? MainProgram.ProcessedTimetableDay[key + 1].activeSession[0] : (Session) null;
    }

    public static Test MostRecentTest()
    {
      if (MainProgram.Assessments == null || MainProgram.Assessments.Count < 1)
        return (Test) null;
      Dictionary<DateTime, Test> dictionary = new Dictionary<DateTime, Test>();
      foreach (Subject assessment in MainProgram.Assessments)
      {
        Test test = assessment.tests[0];
        test.subject = assessment.subjectName;
        test.className = assessment.className;
        DateTime result;
        if (DateTime.TryParse(test.date, out result) && DateTime.Now > result)
        {
          while (dictionary.ContainsKey(result))
            result = result.AddMinutes(1.0);
          dictionary.Add(result, test);
        }
      }
      if (dictionary.Count <= 0)
        return (Test) null;
      IOrderedEnumerable<DateTime> source = dictionary.Keys.OrderByDescending<DateTime, DateTime>((Func<DateTime, DateTime>) (d => d));
      return dictionary[source.ElementAt<DateTime>(0)];
    }

    public static Homework LatestHomework(DateTime date)
    {
      return MainProgram.Homeworks != null ? MainProgram.Homeworks.homeworks.Where<Homework>((Func<Homework, bool>) (x => x.parsedDatetime.Date >= date.Date)).OrderBy<Homework, DateTime>((Func<Homework, DateTime>) (x => x.parsedDatetime)).FirstOrDefault<Homework>() : (Homework) null;
    }

    public static List<Homework> HomeworkOnDay(DateTime date)
    {
      if (MainProgram.Homeworks == null)
        return new List<Homework>();
      Homework latestHM = MainProgram.LatestHomework(date);
      return latestHM != null ? MainProgram.Homeworks.homeworks.Where<Homework>((Func<Homework, bool>) (x =>
      {
        DateTime parsedDatetime = x.parsedDatetime;
        DateTime date1 = parsedDatetime.Date;
        parsedDatetime = latestHM.parsedDatetime;
        DateTime date2 = parsedDatetime.Date;
        return date1 == date2;
      })).ToList<Homework>() : new List<Homework>();
    }

    public static Color housePrimaryColor()
    {
      foreach (ResourceDictionary mergedDictionary in (IEnumerable<ResourceDictionary>) Application.Current.Resources.MergedDictionaries)
      {
        if (mergedDictionary.ContainsKey("PrimaryAccent"))
          return (Color) mergedDictionary["PrimaryAccent"];
      }
      return Color.Black;
    }

    public static Color houseSecondaryColor()
    {
      foreach (ResourceDictionary mergedDictionary in (IEnumerable<ResourceDictionary>) Application.Current.Resources.MergedDictionaries)
      {
        if (mergedDictionary.ContainsKey("SecondaryAccent"))
          return (Color) mergedDictionary["SecondaryAccent"];
      }
      return Color.Black;
    }

    public delegate void EventHandler();
  }
}
