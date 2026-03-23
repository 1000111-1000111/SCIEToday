// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetNotice
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class WidgetNotice : WidgetBase
  {
    private 
    #nullable disable
    Notice latestNotice;

    public WidgetNotice() => this.WidgetName = "Notice";

    public override async Task LoadCache()
    {
      try
      {
        await this.UpdateData(JsonConvert.DeserializeObject<List<Notice>>(await Filewrite.loadDataByKey("Notice")));
      }
      catch (Exception ex)
      {
      }
    }

    public async Task UpdateData(List<Notice> notices)
    {
      WidgetNotice widgetNotice = this;
      widgetNotice.refreshed = true;
      widgetNotice.latestNotice = notices.OrderByDescending<Notice, DateTime>((Func<Notice, DateTime>) (x => x.parseTime)).FirstOrDefault<Notice>();
      if (widgetNotice.latestNotice != null)
      {
        widgetNotice.Title = widgetNotice.latestNotice.Title;
        widgetNotice.Context = "";
        widgetNotice.Footer = widgetNotice.latestNotice.Time;
        int days = (DateTime.Now.Date - widgetNotice.latestNotice.parseTime.Date).Days;
        if (days == 0)
          widgetNotice.Relevancy = 9.0;
        else if (days <= 3)
          widgetNotice.Relevancy = 7.0;
        else if (days <= 7)
          widgetNotice.Relevancy = 4.0;
        else
          widgetNotice.Relevancy = 2.0;
        widgetNotice.Visible = true;
      }
      else
      {
        widgetNotice.Title = "No Notice";
        widgetNotice.Context = "No new notice";
        widgetNotice.Footer = "None";
        widgetNotice.Relevancy = 0.0;
        widgetNotice.Visible = false;
      }
    }

    public override async Task Refresh()
    {
      try
      {
        await base.Refresh();
        await this.UpdateData(await CMS.GetNotice());
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public override void OnTap()
    {
      base.OnTap();
      if (this.latestNotice == null)
        return;
      ((NavigableElement) MainProgram.mainPage).Navigation.PushModalAsync((Page) new BulletinDetailPage(this.latestNotice.Ref, "Notice"));
    }
  }
}
