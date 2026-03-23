// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetEvents
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using SCIEToday.Dev.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class WidgetEvents : WidgetBase
  {
    private 
    #nullable disable
    List<Event> events = new List<Event>();

    public WidgetEvents() => this.WidgetName = "Events";

    public override async Task LoadCache()
    {
      try
      {
        await this.UpdateData(JsonConvert.DeserializeObject<List<Event>>(await Filewrite.loadDataByKey("events")));
      }
      catch (Exception ex)
      {
      }
    }

    private async Task UpdateData(List<Event> _events)
    {
      WidgetEvents widgetEvents = this;
      widgetEvents.events = _events;
      if (widgetEvents.events.Count > 0)
      {
        Event @event = widgetEvents.events[0];
        widgetEvents.Relevancy = (double) @event.priority;
        widgetEvents.Title = @event.title;
        widgetEvents.Context = "";
        widgetEvents.Footer = "特别活动";
        widgetEvents.Visible = true;
      }
      else
        widgetEvents.Visible = false;
    }

    public override async Task Refresh()
    {
      try
      {
        await base.Refresh();
        await this.UpdateData(await HttpManager.GetEvents());
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
    }

    public override void OnTap()
    {
      base.OnTap();
      if (this.events.Count <= 0)
        return;
      ((NavigableElement) MainProgram.mainPage).Navigation.PushModalAsync((Page) new WebEventsPage(this.events[0].link));
    }
  }
}
