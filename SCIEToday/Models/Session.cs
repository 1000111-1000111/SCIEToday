// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Session
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday.Models
{
  public class Session : INotifyPropertyChanged
  {
    [JsonIgnore]
    public int day;
    private 
    #nullable disable
    string _teacher;

    public string Name { get; set; }

    public string Id { get; set; }

    public string subjectName { get; set; }

    public string className { get; set; }

    public TimeSpan startTime { get; set; }

    public TimeSpan endTime { get; set; }

    public string teacher
    {
      get => this._teacher;
      set
      {
        this._teacher = value;
        this.OnPropertyChanged(nameof (teacher));
      }
    }

    public string classroom { get; set; }

    public bool isAlt { get; set; }

    public ICommand tap
    {
      get => (ICommand) new Command((Action) (() => HttpManager.SwitchToFullnameAsync(this)));
    }

    [JsonIgnore]
    public string formattedPeriod
    {
      get
      {
        TimeSpan timeSpan = this.startTime;
        string str1 = timeSpan.ToString("h\\:mm");
        timeSpan = this.endTime;
        string str2 = timeSpan.ToString("h\\:mm");
        return str1 + "-" + str2;
      }
      set
      {
      }
    }

    [JsonIgnore]
    public bool DisplayID
    {
      get => this.Id != null;
      set
      {
      }
    }

    [JsonIgnore]
    public string displayColor
    {
      get
      {
        if (this.isAlt)
          return "#c7c7cc";
        Color color = MainProgram.housePrimaryColor();
        return ((Color) ref color).ToHex();
      }
      set
      {
      }
    }

    [JsonIgnore]
    public string subjectColor
    {
      get => ColorUtilities.GetSubjectColor(this.subjectName);
      set
      {
      }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
      PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
      if (propertyChanged == null)
        return;
      propertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }
  }
}
