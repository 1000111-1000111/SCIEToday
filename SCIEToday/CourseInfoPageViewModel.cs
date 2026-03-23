// Decompiled with JetBrains decompiler
// Type: SCIEToday.CourseInfoPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class CourseInfoPageViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    string _primaryHouseColor = "#000000";
    private ObservableCollection<Course> _course = new ObservableCollection<Course>();

    public string primaryHouseColor
    {
      get => this._primaryHouseColor;
      set
      {
        this.SetProperty<string>(ref this._primaryHouseColor, value, nameof (primaryHouseColor));
      }
    }

    public ObservableCollection<Course> course
    {
      get => this._course;
      set
      {
        this.SetProperty<ObservableCollection<Course>>(ref this._course, value, nameof (course));
      }
    }

    public CourseInfoPageViewModel() => this.Refresh();

    public async void Refresh()
    {
      CourseInfoPageViewModel infoPageViewModel1 = this;
      List<Course> courseInfo = await CMS.GetCourseInfo();
      infoPageViewModel1.course = new ObservableCollection<Course>(courseInfo);
      CourseInfoPageViewModel infoPageViewModel2 = infoPageViewModel1;
      Color color = MainProgram.housePrimaryColor();
      string hex = ((Color) ref color).ToHex();
      infoPageViewModel2.primaryHouseColor = hex;
      infoPageViewModel1.completeLoading();
    }
  }
}
