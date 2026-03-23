// Decompiled with JetBrains decompiler
// Type: SCIEToday.ActivityPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class ActivityPageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<Activity> _activities = new ObservableCollection<Activity>();
    private string _primaryHouseColor = "#000000";

    public ActivityPageViewModel()
    {
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.Refresh();
    }

    private async void Refresh()
    {
      ActivityPageViewModel activityPageViewModel = this;
      List<Activity> activity = await CMS.GetActivity();
      activityPageViewModel.activities = new ObservableCollection<Activity>(activity);
      activityPageViewModel.completeLoading();
    }

    public ObservableCollection<Activity> activities
    {
      get => this._activities;
      set
      {
        this.SetProperty<ObservableCollection<Activity>>(ref this._activities, value, nameof (activities));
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
  }
}
