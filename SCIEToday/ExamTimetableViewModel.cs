// Decompiled with JetBrains decompiler
// Type: SCIEToday.ExamTimetableViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;

#nullable enable
namespace SCIEToday
{
  public class ExamTimetableViewModel : LoadingPageViewModel
  {
    private 
    #nullable disable
    ObservableCollection<Exam> _exams = new ObservableCollection<Exam>();

    public ExamTimetableViewModel()
    {
      MainProgram.GeneralRefresh += new MainProgram.EventHandler(this.RefreshData);
      this.GetData();
    }

    private async void GetData()
    {
      ExamTimetableViewModel timetableViewModel = this;
      List<Exam> examTimetable = await CMS.GetExamTimetable();
      timetableViewModel.exams = new ObservableCollection<Exam>(examTimetable);
      timetableViewModel.completeLoading();
    }

    public async void RefreshData()
    {
      this.exams = new ObservableCollection<Exam>(await CMS.GetExamTimetable());
    }

    public ObservableCollection<Exam> exams
    {
      get => this._exams;
      set => this.SetProperty<ObservableCollection<Exam>>(ref this._exams, value, nameof (exams));
    }
  }
}
