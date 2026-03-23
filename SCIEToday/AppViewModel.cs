// Decompiled with JetBrains decompiler
// Type: SCIEToday.AppViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System.ComponentModel;

#nullable enable
namespace SCIEToday
{
  public class AppViewModel : BasePageViewModel, INotifyPropertyChanged
  {
    public 
    #nullable disable
    AppViewModel accountPage;
    private string _highlightColor = "";

    public AppViewModel() => this.highlightColor = "#c7c7cc";

    public string highlightColor
    {
      get => this._highlightColor;
      set => this.SetProperty<string>(ref this._highlightColor, value, nameof (highlightColor));
    }
  }
}
