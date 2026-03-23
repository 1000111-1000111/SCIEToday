// Decompiled with JetBrains decompiler
// Type: SCIEToday.SendChristmasGiftPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

#nullable enable
namespace SCIEToday
{
  public class SendChristmasGiftPageViewModel : BasePageViewModel
  {
    private 
    #nullable disable
    string _message = "Merry Christmas!";
    private string _recipient = "";
    private bool _canSend = true;
    private string _buttonMessage = "Send";

    public string Message
    {
      get => this._message;
      set => this.SetProperty<string>(ref this._message, value, nameof (Message));
    }

    public string Recipient
    {
      get => this._recipient;
      set => this.SetProperty<string>(ref this._recipient, value.ToLower(), nameof (Recipient));
    }

    public bool CanSend
    {
      get => this._canSend;
      set => this.SetProperty<bool>(ref this._canSend, value, nameof (CanSend));
    }

    public string ButtonMessage
    {
      get => this._buttonMessage;
      set => this.SetProperty<string>(ref this._buttonMessage, value, nameof (ButtonMessage));
    }

    public SendChristmasGiftPageViewModel() => this.Initialize();

    private async void Initialize()
    {
      if (await HttpManager.GetChristmasGiftCanSend() >= 2)
      {
        this.ButtonMessage = "Maximum 2 Per Day";
        this.CanSend = false;
      }
      else
      {
        this.CanSend = true;
        this.ButtonMessage = "Send";
      }
    }

    public async void Send()
    {
      if (!this.CanSend || this.Recipient.Length <= 0)
        return;
      if (this.Recipient[0] != 's')
        this.Recipient = "s" + this.Recipient;
      this.CanSend = false;
      this.ButtonMessage = "Sending";
      if (await HttpManager.SendChristmasGift(this.Recipient.ToLower(), this.Message) == "success")
        MainProgram.mainPage.Notification("Gift Send!");
      else
        MainProgram.mainPage.Notification("Sent Failed");
      this.Initialize();
    }
  }
}
