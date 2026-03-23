// Decompiled with JetBrains decompiler
// Type: SCIEToday.AccountPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Input;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class AccountPageViewModel : BasePageViewModel, INotifyPropertyChanged
  {
    public 
    #nullable disable
    AccountPage accountPage;
    private ImageSource _badge = ImageSource.FromResource("SCIEToday.Images.House.water.png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
    private string _name = "";
    private string _version = "";
    private bool _cp_visible;
    private string _number = "";
    private string _class = "";
    private string _house = "";

    public ICommand logout { private set; get; }

    public ICommand settings { private set; get; }

    public ICommand more { private set; get; }

    public AccountPageViewModel(AccountPage page)
    {
      this.accountPage = page;
      this.logout = (ICommand) new Command((Action) (() => this.Logout()));
      this.settings = (ICommand) new Command((Action) (() => this.Settings()));
      this.more = (ICommand) new Command((Action) (() => this.More()));
      this.Version = MainProgram.appVersion;
      this.Name = MainProgram.Profile.Name;
      this.Number = MainProgram.Profile.Number;
      this.Class = MainProgram.Profile.Class;
      this.House = MainProgram.Profile.House;
      int rank = MainProgram.Profile.Rank;
      ImageSource imageSource = ImageSource.FromResource("SCIEToday.Images.House." + this.House.ToLower() + ".png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
      if (imageSource != null)
        this.Badge = imageSource;
      this.Update();
    }

    public async void Update()
    {
      this.CpVisible = await Filewrite.loadDataByKey("cp", "single") != "single";
    }

    public void Logout() => MainProgram.Logout();

    public void Settings() => this.accountPage.Settings();

    public void More() => this.accountPage.More();

    public ImageSource Badge
    {
      get => this._badge;
      set => this.SetProperty<ImageSource>(ref this._badge, value, nameof (Badge));
    }

    public string Name
    {
      get => this._name;
      set => this.SetProperty<string>(ref this._name, value, nameof (Name));
    }

    public string Version
    {
      get => this._version;
      set => this.SetProperty<string>(ref this._version, value, nameof (Version));
    }

    public bool CpVisible
    {
      get => this._cp_visible;
      set => this.SetProperty<bool>(ref this._cp_visible, value, nameof (CpVisible));
    }

    public string Number
    {
      get => this._number;
      set => this.SetProperty<string>(ref this._number, value, nameof (Number));
    }

    public string Class
    {
      get => this._class;
      set => this.SetProperty<string>(ref this._class, value, nameof (Class));
    }

    public string House
    {
      get => this._house;
      set => this.SetProperty<string>(ref this._house, value, nameof (House));
    }
  }
}
