// Decompiled with JetBrains decompiler
// Type: SCIEToday.Dev.Models.Theme
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday.Dev.Models
{
  public class Theme : INotifyPropertyChanged
  {
    [JsonIgnore]
    private bool _loading;

    public event 
    #nullable disable
    PropertyChangedEventHandler PropertyChanged;

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public string id { get; set; }

    public string PrimaryAccent { get; set; }

    public string SecondaryAccent { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    [JsonIgnore]
    private double _selected { get; set; }

    [JsonIgnore]
    public double selected
    {
      set
      {
        if (this._selected == value)
          return;
        this._selected = value;
        this.NotifyPropertyChanged(nameof (selected));
      }
      get => this._selected;
    }

    [JsonIgnore]
    public bool loading
    {
      set
      {
        if (this._loading == value)
          return;
        this._loading = value;
        this.NotifyPropertyChanged(nameof (loading));
      }
      get => this._loading;
    }

    [JsonIgnore]
    public Color primaryColor
    {
      get => Color.FromHex(this.PrimaryAccent);
      set
      {
      }
    }

    [JsonIgnore]
    public Color secondaryColor
    {
      get => Color.FromHex(this.SecondaryAccent);
      set
      {
      }
    }
  }
}
