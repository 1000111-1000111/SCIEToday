// Decompiled with JetBrains decompiler
// Type: SCIEToday.SyncTodoistPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

#nullable enable
namespace SCIEToday
{
  public class SyncTodoistPageViewModel : BasePageViewModel
  {
    private bool _isConnected;
    private 
    #nullable disable
    string _Email = "";
    private string _Password = "";
    private bool _isRunning;
    private bool _login = true;

    public SyncTodoistPageViewModel() => this.Init();

    public async void Init()
    {
      int num = await Synchronizer.TodoistConnected() ? 1 : 0;
      this.isConnected = await Synchronizer.TodoistConnected();
    }

    public async void AttemptLogin()
    {
      this.login = false;
      this.isRunning = true;
      if (await Synchronizer.TodoistLogin(this.Email, this.Password))
        this.isConnected = true;
      this.isRunning = false;
      this.login = true;
    }

    public bool isConnected
    {
      get => this._isConnected;
      set => this.SetProperty<bool>(ref this._isConnected, value, nameof (isConnected));
    }

    public string Email
    {
      get => this._Email;
      set => this.SetProperty<string>(ref this._Email, value, nameof (Email));
    }

    public string Password
    {
      get => this._Password;
      set => this.SetProperty<string>(ref this._Password, value, nameof (Password));
    }

    public bool isRunning
    {
      get => this._isRunning;
      set => this.SetProperty<bool>(ref this._isRunning, value, nameof (isRunning));
    }

    public bool login
    {
      get => this._login;
      set => this.SetProperty<bool>(ref this._login, value, nameof (login));
    }
  }
}
