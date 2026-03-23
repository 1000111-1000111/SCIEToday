// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetHomework
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class WidgetHomework : WidgetBase
  {
    public WidgetHomework()
    {
      MainProgram.HomeworkRefresh += new MainProgram.EventHandler(this.RefreshData);
      this.WidgetName = "Homework";
      this.Visible = true;
    }

    public override async 
    #nullable disable
    Task LoadCache() => this.UpdateData();

    public void RefreshData()
    {
      this.UpdateData();
      this.Homepage.RefreshRelevancy();
    }

    public void UpdateData()
    {
      this.refreshed = true;
      List<Homework> homeworkList = MainProgram.HomeworkOnDay(DateTime.Now);
      if (homeworkList.Count > 0)
      {
        Homework homework = homeworkList[0];
        this.Title = homework.course;
        this.Context = homework.desc;
        this.Subcontext = homework.due;
        this.Footer = string.Format("{0} {1}", (object) homeworkList.Count, (object) homework.dueDay(DateTime.Now));
        int days = (DateTime.Now.Date - homework.parsedDatetime).Days;
        if (days == 0)
          this.Relevancy = 12.0;
        else if (days <= 3)
          this.Relevancy = 6.0;
        else if (days <= 7)
          this.Relevancy = 3.0;
        else
          this.Relevancy = 2.0;
        this.Relevancy += (double) homeworkList.Count;
      }
      else
      {
        this.Title = "";
        this.Subcontext = "";
        this.Context = "All homework completed or overdue";
        if (MainProgram.Homeworks != null && MainProgram.Homeworks.homeworks.Count != 0)
          this.Footer = string.Format("{0} Overdue", (object) MainProgram.Homeworks.homeworks.Count);
        else
          this.Footer = "None";
      }
    }

    public override void OnTap()
    {
      base.OnTap();
      ((MultiPage<Page>) MainProgram.mainPage).CurrentPage = ((MultiPage<Page>) MainProgram.mainPage).Children[2];
    }

    public override async Task Refresh()
    {
      try
      {
        await base.Refresh();
        this.UpdateData();
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }
  }
}
