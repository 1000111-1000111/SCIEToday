// Decompiled with JetBrains decompiler
// Type: SCIEToday.DiagnosticsPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday
{
  public class DiagnosticsPageViewModel : BasePageViewModel
  {
    private string _did = "";
    private DiagnosticsPage page;

    public string did
    {
      get => this._did;
      set => this.SetProperty<string>(ref this._did, value, nameof (did));
    }

    public DiagnosticsPageViewModel(DiagnosticsPage _page) => this.page = _page;

    public void Validate()
    {
      if (this.did.Length < 3)
        return;
      if (this.did.Length < 4)
        this.did += "X";
      string lower = this.did.Substring(0, 3).ToLower();
      string str = this.did.Substring(3);
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(lower))
      {
        case 316554872:
          if (!(lower == "wcg"))
            break;
          Filewrite.saveDataByKey("WebCmsModifyGrade", str.ToUpper());
          MainProgram.mainPage.Notification("M_Grade Injected");
          break;
        case 366887729:
          if (!(lower == "wcd"))
            break;
          Filewrite.saveDataByKey("WebCmsModifyDay", str.ToLower());
          MainProgram.mainPage.Notification("M_Day Injected");
          break;
        case 652107252:
          if (!(lower == "wcs"))
            break;
          Filewrite.saveDataByKey("WebCmsModifySid", str.ToLower());
          MainProgram.mainPage.Notification("M_Sid Injected");
          break;
        case 668884871:
          if (!(lower == "wcr"))
            break;
          Filewrite.saveDataByKey("WebCmsModifyGrade", "null");
          Filewrite.saveDataByKey("WebCmsModifyDay", "null");
          Filewrite.saveDataByKey("WebCmsModifySid", "null");
          break;
        case 831497222:
          if (!(lower == "lve"))
            break;
          ((NavigableElement) this.page).Navigation.PushModalAsync((Page) new LeaveEmailPage());
          break;
        case 1671851915:
          if (!(lower == "exa"))
            break;
          this.ExampleData();
          break;
        case 3104750075:
          if (!(lower == "thh"))
            break;
          ThemeManager.updateTheme(new Profile()
          {
            House = str
          });
          break;
        case 3227032157:
          if (!(lower == "syn"))
            break;
          Filewrite.saveDataByKey("SyncOverwrite", "true");
          break;
      }
    }

    private void ExampleData()
    {
      MainProgram.Assessments.Add(new Subject()
      {
        subjectName = "Astronomy",
        className = "AS.E.AST4",
        tests = new List<Test>()
        {
          new Test()
          {
            name = "The Solar System",
            date = "2021-1-20",
            score = "95",
            max = "100",
            avg = "86.42",
            color = "#76EE00"
          },
          new Test()
          {
            name = "Spectroscopy Review",
            date = "2021-1-2",
            score = "100",
            max = "100",
            avg = "94.24",
            color = "#76EE00"
          },
          new Test()
          {
            name = "Telescopes",
            date = "2020-12-4",
            score = "88",
            max = "100",
            avg = "72.4",
            color = "#76EE00"
          },
          new Test()
          {
            name = "Stellar Evolution",
            date = "2020-11-29",
            score = "84",
            max = "100",
            avg = "64.98",
            color = "#76EE00"
          },
          new Test()
          {
            name = "Stars",
            date = "2021-9-14",
            score = "100",
            max = "100",
            avg = "94.82",
            color = "#76EE00"
          }
        }
      });
      MainProgram.NotifyAssessmentRefresh();
      MainProgram.Profile.Name = "Julian";
      MainProgram.NotifyProfileRefresh();
      List<Homework> homeworks = MainProgram.Homeworks.homeworks;
      List<Homework> homeworkList1 = new List<Homework>();
      Homework homework1 = new Homework();
      homework1.course = "Ast-AS.E.AST4";
      homework1.teacher = "Frank Herbert";
      DateTime dateTime1 = DateTime.Now;
      dateTime1 = dateTime1.AddDays(4.0);
      homework1.due = dateTime1.ToString("yyyy-MM-dd");
      homework1.desc = "Complete review of Chapter 19 and 20 on Star Formation and Stellar Evolution. Complete exercise 19.6 A";
      homeworkList1.Add(homework1);
      Homework homework2 = new Homework();
      homework2.course = "Eng-A1.K.ENG";
      homework2.teacher = "Oswald Mosley";
      DateTime dateTime2 = DateTime.Now;
      dateTime2 = dateTime2.AddDays(2.0);
      homework2.due = dateTime2.ToString("yyyy-MM-dd");
      homework2.desc = "Complete the 4th chapter of My Life, write a short analysis piece using full PEE paragraphcs.";
      homeworkList1.Add(homework2);
      Homework homework3 = new Homework();
      homework3.course = "His-A1.D.HIS";
      homework3.teacher = "Thomas Carlye";
      DateTime dateTime3 = DateTime.Now;
      dateTime3 = dateTime3.AddDays(2.0);
      homework3.due = dateTime3.ToString("yyyy-MM-dd");
      homework3.desc = "Following the class course on the French Revolution, summarize three causes for the widespread dissent among the French Population.";
      homeworkList1.Add(homework3);
      List<Homework> homeworkList2 = homeworkList1;
      homeworkList2.AddRange((IEnumerable<Homework>) homeworks);
      MainProgram.Homeworks.homeworks = homeworkList2;
      MainProgram.NotifyHomeworkRefresh();
    }
  }
}
