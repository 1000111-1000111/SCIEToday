// Decompiled with JetBrains decompiler
// Type: SCIEToday.HomeworkPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class HomeworkPageViewModel : BasePageViewModel
  {
    public 
    #nullable disable
    List<string> processingQuene = new List<string>();
    private ObservableCollection<Homework> _homeworks = new ObservableCollection<Homework>();
    private int totalPages = 1;
    private int loadedPage = 1;
    private bool isbusy;

    public ObservableCollection<Homework> homeworks
    {
      get => this._homeworks;
      set
      {
        this.SetProperty<ObservableCollection<Homework>>(ref this._homeworks, value, nameof (homeworks));
      }
    }

    public HomeworkPageViewModel()
    {
      MainProgram.HomeworkRefresh += new MainProgram.EventHandler(this.RefreshData);
      this.RefreshData();
    }

    public void RemoveHomework(string homeworkID)
    {
      for (int index = 0; index < this.homeworks.Count; ++index)
      {
        if (this.homeworks[index].homeworkID == homeworkID)
        {
          this._homeworks.RemoveAt(index);
          break;
        }
      }
    }

    public async void ClickHomework(string homeworkID)
    {
      if (this.processingQuene.Contains(homeworkID))
        return;
      bool flag = false;
      this.processingQuene.Add(homeworkID);
      for (int index = 0; index < this.homeworks.Count; ++index)
      {
        if (this.homeworks[index].homeworkID == homeworkID)
        {
          this._homeworks[index].isRefreshing = true;
          this.homeworks[index] = this._homeworks[index];
          flag = await this.ProcessHM(this.homeworks[index]);
          break;
        }
      }
      this._homeworks = this.homeworks;
      if (flag)
      {
        this.RemoveHomework(homeworkID);
        MainProgram.mainPage.Celebration();
      }
      else
      {
        for (int index = 0; index < this.homeworks.Count; ++index)
        {
          if (this.homeworks[index].homeworkID == homeworkID)
          {
            this._homeworks[index].isChecked = false;
            this._homeworks[index].isRefreshing = false;
            this.homeworks[index] = this._homeworks[index];
            await Application.Current.MainPage.DisplayAlert("Failed", "Could not set homework for " + this.homeworks[index].teacher + " to complete, please relaunch app to try again.", "Ok");
            break;
          }
        }
      }
      this.processingQuene.Remove(homeworkID);
    }

    public async Task<bool> ProcessHM(Homework homework)
    {
      return await CMS.CompleteHomework(homework.homeworkID);
    }

    public async void RefreshData()
    {
      if (MainProgram.Homeworks == null)
        return;
      this.homeworks = new ObservableCollection<Homework>(MainProgram.Homeworks.homeworks);
      int homeworkTotal = await CMS.GetHomeworkTotal();
      this.loadedPage = 1;
      if (homeworkTotal <= 1)
        return;
      this.totalPages = homeworkTotal;
    }

    public async void OnThresholdReach(object sender, EventArgs e)
    {
      await Task.Run((Func<Task>) (() => this.LoadMoreHomework()));
    }

    public async Task LoadMoreHomework()
    {
      if (this.isbusy)
        return;
      this.isbusy = true;
      if (this.loadedPage < this.totalPages)
      {
        List<Homework> homeworks = (await CMS.GetHomeworkByPage(this.loadedPage + 1)).homeworks;
        ++this.loadedPage;
        for (int index = 0; index < homeworks.Count; ++index)
          this.homeworks.Add(homeworks[index]);
      }
      this.isbusy = false;
    }
  }
}
