// Decompiled with JetBrains decompiler
// Type: SCIEToday.TimetablePageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

#nullable disable
namespace SCIEToday
{
  public class TimetablePageViewModel : TimetablePageBaseViewModel
  {
    public TimetablePageViewModel(TimetablePage _page)
      : base(_page)
    {
    }

    public override async void Initialize()
    {
      TimetablePageViewModel timetablePageViewModel = this;
      MainProgram.TimetableRefresh += new MainProgram.EventHandler(timetablePageViewModel.RefreshData);
      // ISSUE: reference to a compiler-generated method
      timetablePageViewModel.\u003C\u003En__0();
    }

    public void RefreshData() => this.SelectDay(this.dayIndex);
  }
}
