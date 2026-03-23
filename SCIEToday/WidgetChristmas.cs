// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetChristmas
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
  public class WidgetChristmas : WidgetBase
  {
    private 
    #nullable disable
    List<ChristmasGift> gifts = new List<ChristmasGift>();

    public WidgetChristmas()
    {
      this.WidgetName = "Christmas Gifts";
      this.Relevancy = 4.0;
      this.Context = "Send gifts to others";
      this.Footer = "Merry Christmas";
      this.Visible = true;
    }

    public override async Task Refresh()
    {
      WidgetChristmas widgetChristmas = this;
      widgetChristmas.Visible = true;
      List<ChristmasGift> christmasGifts = await HttpManager.GetChristmasGifts();
      widgetChristmas.gifts = christmasGifts;
      if (widgetChristmas.gifts.Count > 0)
      {
        if ((DateTime.Now - widgetChristmas.gifts[0].date).TotalDays < 1.0)
        {
          widgetChristmas.Context = "You received a gift!";
          widgetChristmas.Relevancy = 8.0;
        }
        else
        {
          widgetChristmas.Context = string.Format("You have received {0} gifts", (object) widgetChristmas.gifts.Count);
          widgetChristmas.Relevancy = 6.0;
        }
      }
      else
      {
        widgetChristmas.Context = "Send gifts to others";
        widgetChristmas.Relevancy = 4.0;
      }
    }

    public override void OnTap()
    {
      ((NavigableElement) MainProgram.homepageViewModel.homepage).Navigation.PushAsync((Page) new ChristmasGiftsReceivePage());
    }
  }
}
