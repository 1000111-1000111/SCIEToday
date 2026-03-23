// Decompiled with JetBrains decompiler
// Type: SCIEToday.Modules.ModuleBase
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday.Modules
{
  public class ModuleBase : INotifyPropertyChanged
  {
    public 
    #nullable disable
    HomePageViewModel viewModel;
    private string _title;
    private string _subtitle;
    private string _footer;
    private ImageSource _icon;
    private ImageSource _icon2;
    private Color _accent;

    public event PropertyChangedEventHandler PropertyChanged;

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public ModuleBase()
    {
      this.tap = (ICommand) new Command((Action) (() => this.OnTap()));
      MainProgram.ThemeRefresh += new MainProgram.EventHandler(this.RefreshTheme);
    }

    public void RefreshTheme() => this.Accent = MainProgram.housePrimaryColor();

    public ICommand tap { private set; get; }

    public virtual void OnTap()
    {
    }

    public string Title
    {
      set
      {
        if (!(this._title != value))
          return;
        this._title = value;
        this.NotifyPropertyChanged(nameof (Title));
      }
      get => this._title;
    }

    public string Subtitle
    {
      get => this._subtitle;
      set
      {
        if (this._subtitle == value)
          return;
        this._subtitle = value;
        this.NotifyPropertyChanged(nameof (Subtitle));
      }
    }

    public string Footer
    {
      get => this._footer;
      set
      {
        if (this._footer == value)
          return;
        this._footer = value;
        this.NotifyPropertyChanged(nameof (Footer));
      }
    }

    public ImageSource Icon
    {
      get => this._icon;
      set
      {
        if (this._icon == value)
          return;
        this._icon = value;
        this.NotifyPropertyChanged(nameof (Icon));
      }
    }

    public ImageSource Icon2
    {
      get => this._icon2;
      set
      {
        if (this._icon2 == value)
          return;
        this._icon2 = value;
        this.NotifyPropertyChanged(nameof (Icon2));
      }
    }

    public Color Accent
    {
      get => this._accent;
      set
      {
        if (Color.op_Equality(this._accent, value))
          return;
        this._accent = value;
        this.NotifyPropertyChanged(nameof (Accent));
      }
    }
  }
}
