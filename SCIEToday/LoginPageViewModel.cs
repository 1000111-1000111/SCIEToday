// Decompiled with JetBrains decompiler
// Type: SCIEToday.LoginPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.ComponentModel;
using System.Windows.Input;
using Xamarin.CommunityToolkit.UI.Views;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class LoginPageViewModel : BasePageViewModel, INotifyPropertyChanged
  {
    private LayoutState _currentState = (LayoutState) 3;
    public 
    #nullable disable
    LoginPage page;
    private string _username = "";
    private string _status = "";
    private string _password = "";
    private bool _remember;

    public LayoutState currentState
    {
      get => this._currentState;
      set => this.SetProperty<LayoutState>(ref this._currentState, value, nameof (currentState));
    }

    public ICommand login { private set; get; }

    public LoginPageViewModel(LoginPage _page)
    {
      this.page = _page;
      this.login = (ICommand) new Command((Action) (() => this.Login()));
      this.Init();
    }

    public async void Init()
    {
      this.remember = await Filewrite.loadDataByKey("RememberLogin") == "true";
      if (!this.remember)
        return;
      this.Username = await Filewrite.loadDataByKey("Username");
      this.Password = await Filewrite.loadDataByKey("Password");
    }

    public async void Login()
    {
      this.currentState = (LayoutState) 1;
      this.Status = "Authenticating through CMS";
      string str = await CMS.Login(this.Username, this.Password, true);
      if (str.Substring(0, 3) == "100")
      {
        if (this.remember)
        {
          this.Status = "Saving login state";
          await Filewrite.saveDataByKeyTask("RememberLogin", "true");
          await Filewrite.saveDataByKeyTask("LoggedIn", "true");
          await Filewrite.saveDataByKeyTask("Username", this.Username);
          await Filewrite.saveDataByKeyTask("Password", this.Password);
        }
        this.Status = "Fetching information from CMS";
        await MainProgram.RefreshGlobalData();
        this.Status = "Login complete!";
        ((MultiPage<Page>) MainProgram.mainPage).CurrentPage = ((MultiPage<Page>) MainProgram.mainPage).Children[0];
        ((HomePage) ((NavigableElement) ((MultiPage<Page>) MainProgram.mainPage).CurrentPage).Navigation.NavigationStack[0]).Pop();
        this.page.Pop();
      }
      else
      {
        await Application.Current.MainPage.DisplayAlert("Login Failed", str.Substring(3) + " (" + str.Substring(0, 3) + ")", "OK");
        this.currentState = (LayoutState) 3;
        this.Status = "";
      }
    }

    public string Username
    {
      get => this._username.ToLower();
      set => this.SetProperty<string>(ref this._username, value, nameof (Username));
    }

    public string Status
    {
      get => this._status;
      set => this.SetProperty<string>(ref this._status, value, nameof (Status));
    }

    public string Password
    {
      get => this._password;
      set => this.SetProperty<string>(ref this._password, value, nameof (Password));
    }

    public bool remember
    {
      get => this._remember;
      set => this.SetProperty<bool>(ref this._remember, value, nameof (remember));
    }
  }
}
