// Decompiled with JetBrains decompiler
// Type: SCIEToday.ChristmasGiftsReceivePageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

#nullable enable
namespace SCIEToday
{
  public class ChristmasGiftsReceivePageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<ChristmasGift> _gifts = new ObservableCollection<ChristmasGift>();

    public ObservableCollection<ChristmasGift> Gifts
    {
      get => this._gifts;
      set
      {
        this.SetProperty<ObservableCollection<ChristmasGift>>(ref this._gifts, value, nameof (Gifts));
      }
    }

    public ChristmasGiftsReceivePageViewModel() => this.Initialize();

    public async void Initialize()
    {
      ChristmasGiftsReceivePageViewModel receivePageViewModel = this;
      try
      {
        List<ChristmasGift> christmasGifts = await HttpManager.GetChristmasGifts();
        receivePageViewModel.Gifts = new ObservableCollection<ChristmasGift>(christmasGifts);
        receivePageViewModel.completeLoading();
      }
      catch (Exception ex)
      {
        Console.WriteLine((object) ex);
        Diagnostics.ReportError(ex);
        receivePageViewModel.completeLoading();
      }
    }
  }
}
