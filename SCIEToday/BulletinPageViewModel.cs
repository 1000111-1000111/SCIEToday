// Decompiled with JetBrains decompiler
// Type: SCIEToday.BulletinPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class BulletinPageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    BulletinPage bulletinPage;
    private ObservableCollection<Bulletin> _bulletin = new ObservableCollection<Bulletin>();
    private string _primaryHouseColor = "#000000";

    public ICommand TapCommand { private set; get; }

    public BulletinPageViewModel(BulletinPage _bulletinPage)
    {
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.bulletinPage = _bulletinPage;
      this.TapCommand = (ICommand) this.selectBulletin;
      this.GetData();
    }

    private async void GetData()
    {
      BulletinPageViewModel bulletinPageViewModel = this;
      List<Bulletin> dailyBulletin = await CMS.GetDailyBulletin();
      bulletinPageViewModel.bulletin = new ObservableCollection<Bulletin>(dailyBulletin);
      bulletinPageViewModel.completeLoading();
    }

    public ObservableCollection<Bulletin> bulletin
    {
      get => this._bulletin;
      set
      {
        this.SetProperty<ObservableCollection<Bulletin>>(ref this._bulletin, value, nameof (bulletin));
      }
    }

    public string primaryHouseColor
    {
      get => this._primaryHouseColor;
      set
      {
        this.SetProperty<string>(ref this._primaryHouseColor, value, nameof (primaryHouseColor));
      }
    }

    public Command selectBulletin
    {
      get
      {
        return new Command((Action<object>) (val => ((NavigableElement) this.bulletinPage).Navigation.PushAsync((Page) new BulletinDetailPage(val.ToString(), "Bulletin"), true)));
      }
    }
  }
}
