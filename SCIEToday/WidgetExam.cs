// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetExam
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

#nullable enable
namespace SCIEToday
{
  public class WidgetExam : WidgetBase
  {
    private bool hasExam;

    public WidgetExam() => this.WidgetName = "Exams";

    public override async 
    #nullable disable
    Task LoadCache()
    {
      try
      {
        await this.UpdateData(JsonConvert.DeserializeObject<List<Exam>>(await Filewrite.loadDataByKey("ExamTimetble")));
      }
      catch (Exception ex)
      {
      }
    }

    public async Task UpdateData(List<Exam> examTimetable)
    {
      WidgetExam widgetExam = this;
      widgetExam.refreshed = true;
      Exam exam = (Exam) null;
      if (examTimetable.Count > 0)
        exam = examTimetable.Where<Exam>((Func<Exam, bool>) (x => x.parsedDatetime >= DateTime.Now)).OrderBy<Exam, DateTime>((Func<Exam, DateTime>) (x => x.parsedDatetime)).FirstOrDefault<Exam>();
      if (exam == null)
      {
        widgetExam.Title = "No Exams";
        widgetExam.Context = "No Upcoming Exams";
        widgetExam.Subcontext = "";
        widgetExam.Footer = "None";
        widgetExam.Relevancy = 0.0;
        widgetExam.hasExam = false;
        widgetExam.Visible = false;
      }
      else
      {
        widgetExam.Visible = true;
        widgetExam.hasExam = true;
        widgetExam.Title = exam.Subject;
        widgetExam.Subcontext = exam.Time;
        widgetExam.Context = exam.Room + "\n" + exam.SeatNo;
        widgetExam.Footer = exam.daysRemainingFrom(DateTime.Now);
        int days = (exam.parsedDatetime - DateTime.Now.Date).Days;
        if (days < 0)
          widgetExam.Relevancy = 0.0;
        else if (days == 0)
          widgetExam.Relevancy = 20.0;
        else if (days <= 5)
          widgetExam.Relevancy = 16.0;
        else if (days <= 12)
          widgetExam.Relevancy = 8.0;
        else
          widgetExam.Relevancy = 5.0;
      }
    }

    public override void OnTap()
    {
      base.OnTap();
      if (!this.hasExam)
        return;
      MainProgram.homepageViewModel.GoToExamTimetable();
    }

    public override async Task Refresh()
    {
      try
      {
        await base.Refresh();
        await this.UpdateData(await CMS.GetExamTimetable());
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }
  }
}
