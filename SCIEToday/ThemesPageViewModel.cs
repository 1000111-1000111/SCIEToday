// Decompiled with JetBrains decompiler
// Type: SCIEToday.ThemesPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Dev.Models;
using SCIEToday.Themes;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class ThemesPageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<Theme> _themes = new ObservableCollection<Theme>();
    private List<Theme> t = new List<Theme>();
    private bool selectionInProgress;

    public ObservableCollection<Theme> themes
    {
      get => this._themes;
      set
      {
        this.SetProperty<ObservableCollection<Theme>>(ref this._themes, value, nameof (themes));
      }
    }

    public async void Init()
    {
      ThemesPageViewModel themesPageViewModel = this;
      List<Theme> userThemes = await HttpManager.GetUserThemes();
      themesPageViewModel.t = userThemes;
      ResourceDictionary resourceDictionary = (ResourceDictionary) null;
      switch (MainProgram.Profile.House)
      {
        case "Fire":
          resourceDictionary = (ResourceDictionary) new FireTheme();
          break;
        case "Water":
          resourceDictionary = (ResourceDictionary) new WaterTheme();
          break;
        case "Wood":
          resourceDictionary = (ResourceDictionary) new WoodTheme();
          break;
        case "Metal":
          resourceDictionary = (ResourceDictionary) new MetalTheme();
          break;
      }
      if (resourceDictionary != null)
      {
        List<Theme> t = themesPageViewModel.t;
        Theme theme = new Theme();
        theme.id = "default";
        theme.Name = "House";
        Color color = (Color) resourceDictionary["PrimaryAccent"];
        theme.PrimaryAccent = ((Color) ref color).ToHex();
        color = (Color) resourceDictionary["SecondaryAccent"];
        theme.SecondaryAccent = ((Color) ref color).ToHex();
        t.Insert(0, theme);
      }
      string str = await Filewrite.loadDataByKey("Theme", "default");
      foreach (Theme theme in themesPageViewModel.t)
        theme.selected = !(theme.id == str) ? 0.0 : 6.0;
      themesPageViewModel.themes = new ObservableCollection<Theme>(themesPageViewModel.t);
      themesPageViewModel.completeLoading();
    }

    public async void SelectTheme(string theme_id)
    {
      if (this.selectionInProgress)
        return;
      this.selectionInProgress = true;
      int prevIndex = -1;
      int curIndex = -1;
      for (int index = 0; index < this.t.Count; ++index)
      {
        if (this.t[index].id == theme_id)
          curIndex = index;
        else if (this.t[index].selected > 0.0)
          prevIndex = index;
      }
      if (prevIndex == -1 || curIndex == -1)
      {
        this.selectionInProgress = false;
      }
      else
      {
        this.t[curIndex].loading = true;
        string message = await HttpManager.SendThemeChange(theme_id);
        this.t[curIndex].loading = false;
        if (message == "success")
        {
          if (this.t[curIndex].id == "default")
          {
            await Filewrite.saveDataByKeyTask("OnlineSkin", "false");
            await Filewrite.saveDataByKeyTask("Theme", this.t[curIndex].id);
          }
          else
          {
            await Filewrite.saveDataByKeyTask("OnlineSkin", "true");
            await Filewrite.saveDataByKeyTask("PrimaryAccent", this.t[curIndex].PrimaryAccent);
            await Filewrite.saveDataByKeyTask("SecondaryAccent", this.t[curIndex].SecondaryAccent);
            await Filewrite.saveDataByKeyTask("Theme", this.t[curIndex].id);
          }
          this.t[curIndex].selected = 6.0;
          this.t[prevIndex].selected = 0.0;
          MainProgram.RefreshTheme();
          MainProgram.mainPage.Notification("Theme Switched");
        }
        else
          MainProgram.mainPage.SystemAlert("Theme Switch Failed", message);
        this.selectionInProgress = false;
      }
    }
  }
}
