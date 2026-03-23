// Decompiled with JetBrains decompiler
// Type: SCIEToday.NoticePageViewModel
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
  public class NoticePageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    NoticePage page;
    private ObservableCollection<Notice> _notice = new ObservableCollection<Notice>();
    private string _primaryHouseColor = "#000000";

    public ICommand TapCommand { private set; get; }

    public NoticePageViewModel(NoticePage _page)
    {
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.page = _page;
      this.TapCommand = (ICommand) this.selectBulletin;
      this.GetData();
    }

    private async void GetData()
    {
      NoticePageViewModel noticePageViewModel = this;
      List<Notice> notice = await CMS.GetNotice();
      noticePageViewModel.notice = new ObservableCollection<Notice>(notice);
      noticePageViewModel.completeLoading();
    }

    public ObservableCollection<Notice> notice
    {
      get => this._notice;
      set
      {
        this.SetProperty<ObservableCollection<Notice>>(ref this._notice, value, nameof (notice));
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
        return new Command((Action<object>) (val => ((NavigableElement) this.page).Navigation.PushAsync((Page) new BulletinDetailPage(val.ToString(), "Notice"), true)));
      }
    }
  }
}
