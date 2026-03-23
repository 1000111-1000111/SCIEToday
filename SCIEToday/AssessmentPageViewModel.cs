// Decompiled with JetBrains decompiler
// Type: SCIEToday.AssessmentPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Xamarin.Forms;

#nullable disable
namespace SCIEToday
{
  public class AssessmentPageViewModel : BasePageViewModel
  {
    public AssessmentPage page;
    public Assessments tabletPage;
    private ObservableCollection<Subject> _subjects = new ObservableCollection<Subject>();

    public ICommand selectSubjectCommand { private set; get; }

    public ObservableCollection<Subject> subjects
    {
      get => this._subjects;
      set
      {
        this.SetProperty<ObservableCollection<Subject>>(ref this._subjects, value, nameof (subjects));
      }
    }

    public AssessmentPageViewModel()
    {
      MainProgram.assessmentViewModel = this;
      MainProgram.AssessmentRefresh += new MainProgram.EventHandler(this.RefreshData);
      this.selectSubjectCommand = (ICommand) new Command((Action<object>) (val => this.SelectedSubject(val.ToString())));
    }

    public void SelectedSubject(string _class, bool animation = true)
    {
      if (this.tabletPage != null)
        this.tabletPage.LoadPage(_class, animation);
      else
        this.page.LoadPage(_class, animation);
    }

    public void PopSubject()
    {
      if (this.page == null)
        return;
      this.page.PopSubject();
    }

    public void RefreshData()
    {
      this.subjects = new ObservableCollection<Subject>(MainProgram.Assessments);
    }
  }
}
