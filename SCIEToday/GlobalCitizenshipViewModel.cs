// Decompiled with JetBrains decompiler
// Type: SCIEToday.GlobalCitizenshipViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System.Collections.ObjectModel;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class GlobalCitizenshipViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<AchivementStrand> _achievements = new ObservableCollection<AchivementStrand>();
    private string _primaryHouseColor = "#000000";

    public GlobalCitizenshipViewModel()
    {
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      this.RefreshData();
    }

    public async void RefreshData()
    {
      GlobalCitizenshipViewModel citizenshipViewModel = this;
      ObservableCollection<AchivementStrand> observableCollection = new ObservableCollection<AchivementStrand>(await CMS.GetGlobalCitizenship());
      citizenshipViewModel.achievements = observableCollection;
      citizenshipViewModel.completeLoading();
    }

    public ObservableCollection<AchivementStrand> achievements
    {
      get => this._achievements;
      set
      {
        this.SetProperty<ObservableCollection<AchivementStrand>>(ref this._achievements, value, nameof (achievements));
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
