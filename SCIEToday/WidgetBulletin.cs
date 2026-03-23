// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetBulletin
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
  public class WidgetBulletin : WidgetBase
  {
    private 
    #nullable disable
    Bulletin latestBulletin;

    public WidgetBulletin() => this.WidgetName = "Bulletin";

    public override async Task LoadCache()
    {
      try
      {
        await this.UpdateData(JsonConvert.DeserializeObject<List<Bulletin>>(await Filewrite.loadDataByKey("Bulletin")));
      }
      catch (Exception ex)
      {
      }
    }

    public async Task UpdateData(List<Bulletin> bulletins)
    {
      WidgetBulletin widgetBulletin = this;
      widgetBulletin.refreshed = true;
      Bulletin bulletin = bulletins.OrderByDescending<Bulletin, DateTime>((Func<Bulletin, DateTime>) (x => x.parsedCreateTime)).FirstOrDefault<Bulletin>();
      if (bulletin != null)
      {
        widgetBulletin.Context = bulletin.Subject;
        widgetBulletin.Subcontext = bulletin.Category;
        int days = (DateTime.Now.Date - bulletin.parsedCreateTime).Days;
        if (days == 0)
          widgetBulletin.Relevancy = 3.0;
        else if (days <= 3)
          widgetBulletin.Relevancy = 1.0;
        else
          widgetBulletin.Relevancy = 0.0;
        string[] strArray = bulletin.Category.Split(new string[1]
        {
          ", "
        }, StringSplitOptions.None);
        widgetBulletin.Relevancy += (double) widgetBulletin.RelevancyBasedOnCategory(strArray[0]);
        widgetBulletin.Relevancy += (double) (strArray.Length / 2);
        widgetBulletin.Visible = true;
      }
      else
        widgetBulletin.Visible = false;
    }

    public override void OnTap()
    {
      if (this.latestBulletin != null)
        ((NavigableElement) MainProgram.mainPage).Navigation.PushModalAsync((Page) new BulletinDetailPage(this.latestBulletin.Ref, "Bulletin"));
      base.OnTap();
    }

    public override async Task Refresh()
    {
      try
      {
        await base.Refresh();
        await this.UpdateData(await CMS.GetDailyBulletin());
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public int RelevancyBasedOnCategory(string category)
    {
      switch (category)
      {
        case "Academy":
          return 4;
        case "Activities & Events":
          return 4;
        case "House & ECA":
          return 3;
        case "Others":
          return 0;
        case "SAO":
          return 2;
        case "SSO":
          return 1;
        case "UCO":
          return 3;
        default:
          return 0;
      }
    }
  }
}
