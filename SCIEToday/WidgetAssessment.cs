// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetAssessment
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Threading.Tasks;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class WidgetAssessment : WidgetBase
  {
    public 
    #nullable disable
    Test latestAssessment;

    public WidgetAssessment()
    {
      this.WidgetName = "Latest Assessment";
      MainProgram.AssessmentRefresh += new MainProgram.EventHandler(this.RefreshData);
    }

    public void RefreshData()
    {
      this.UpdateData();
      this.Homepage.RefreshRelevancy();
    }

    public override async Task LoadCache() => this.UpdateData();

    public void UpdateData()
    {
      this.refreshed = true;
      this.latestAssessment = MainProgram.MostRecentTest();
      if (this.latestAssessment != null)
      {
        this.Title = this.latestAssessment.name;
        this.Footer = this.latestAssessment.className;
        DateTime result = DateTime.Now;
        DateTime.TryParse(this.latestAssessment.date, out result);
        int days = (DateTime.Now.Date - result.Date).Days;
        if (days == 0)
          this.Subcontext = "Today";
        else
          this.Subcontext = string.Format("{0} Days Ago", (object) days);
        if (days == 0)
          this.Relevancy = 12.0;
        else if (days <= 3)
          this.Relevancy = 8.0;
        else if (days <= 7)
          this.Relevancy = 4.0;
        else
          this.Relevancy = 2.0;
        this.Visible = true;
      }
      else
        this.Visible = false;
    }

    public override void OnTap()
    {
      base.OnTap();
      if (this.latestAssessment == null)
        return;
      MainProgram.assessmentViewModel.SelectedSubject(this.latestAssessment.className, false);
      ((MultiPage<Page>) MainProgram.mainPage).CurrentPage = ((MultiPage<Page>) MainProgram.mainPage).Children[3];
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
