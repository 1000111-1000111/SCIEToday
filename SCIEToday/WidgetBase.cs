// Decompiled with JetBrains decompiler
// Type: SCIEToday.WidgetBase
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class WidgetBase : INotifyPropertyChanged
  {
    public bool refreshed;
    public 
    #nullable disable
    HomePageViewModel Homepage;
    public double Relevancy;
    private string _WidgetName;
    private string _title;
    private string _context;
    private string _subcontext;
    private string _footer;
    private bool _visible;

    public WidgetBase() => this.tap = (ICommand) new Command((Action) (() => this.OnTap()));

    public ICommand tap { private set; get; }

    public event PropertyChangedEventHandler PropertyChanged;

    private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public virtual void OnTap()
    {
    }

    public virtual async Task Refresh()
    {
      int num = this.refreshed ? 1 : 0;
    }

    public virtual async Task LoadCache()
    {
    }

    public string WidgetName
    {
      set
      {
        if (!(this._WidgetName != value))
          return;
        this._WidgetName = value;
        this.NotifyPropertyChanged(nameof (WidgetName));
      }
      get => this._WidgetName;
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

    public string Context
    {
      set
      {
        if (!(this._context != value))
          return;
        this._context = value;
        this.NotifyPropertyChanged(nameof (Context));
      }
      get => this._context;
    }

    public string Subcontext
    {
      set
      {
        if (!(this._subcontext != value))
          return;
        this._subcontext = value;
        this.NotifyPropertyChanged(nameof (Subcontext));
      }
      get => this._subcontext;
    }

    public string Footer
    {
      set
      {
        if (!(this._footer != value))
          return;
        this._footer = value;
        this.NotifyPropertyChanged(nameof (Footer));
      }
      get => this._footer;
    }

    public bool Visible
    {
      set
      {
        if (this._visible == value)
          return;
        this._visible = value;
        this.NotifyPropertyChanged(nameof (Visible));
      }
      get => this._visible;
    }
  }
}
