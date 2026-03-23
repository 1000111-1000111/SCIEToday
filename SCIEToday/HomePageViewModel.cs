// Decompiled with JetBrains decompiler
// Type: SCIEToday.HomePageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using SCIEToday.Models;
using SCIEToday.Modules;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class HomePageViewModel : BasePageViewModel, INotifyPropertyChanged
  {
    public 
    #nullable disable
    Session upSession;
    public Test recentTest;
    public HomePage homepage;
    private ObservableCollection<WidgetBase> _widgets = new ObservableCollection<WidgetBase>();
    private ObservableCollection<WidgetBase> _secondWidgets = new ObservableCollection<WidgetBase>();
    private ObservableCollection<ModuleBase> _modules = new ObservableCollection<ModuleBase>();
    private ObservableCollection<ModuleBase> _capabilities = new ObservableCollection<ModuleBase>();
    private ObservableCollection<Session> _sessions = new ObservableCollection<Session>();
    public Session _currentSession = new Session();
    public Session _nextSession = new Session();
    private Banner _banner = new Banner()
    {
      name = "Mountains",
      id = "Mountains",
      description = "A living mountain full of colors...",
      type = "html",
      webViewSource = ThemeManager.DefaultMountainHtml()
    };
    private Color _primaryHouseColor;
    private Color _secondaryHouseColor;
    private bool timetableRefreshed;
    private bool _isRefreshing;
    private bool _widgetBoardVisible;
    private double _toolHeight = 48.0;
    private double _iconSize = 28.0;
    private bool _nextClassVisibility;
    private bool _currentClassVisibility;
    private bool _capabilityVisibility;
    private double _currentClassProgress;
    private string _greetingText = "";
    private string _name = "";
    private string _number = "";
    private string _class = "";
    private string _house = "";

    public ICommand timetable { private set; get; }

    public ICommand assessment { private set; get; }

    public ICommand examtimetable { private set; get; }

    public ICommand attendance { private set; get; }

    public ICommand RefreshCommand
    {
      get => (ICommand) new Command((Action<object>) (val => this.RefreshEverything()));
    }

    public ObservableCollection<WidgetBase> Widgets
    {
      get => this._widgets;
      set
      {
        this.SetProperty<ObservableCollection<WidgetBase>>(ref this._widgets, value, nameof (Widgets));
      }
    }

    public ObservableCollection<WidgetBase> secondWidgets
    {
      get => this._secondWidgets;
      set
      {
        this.SetProperty<ObservableCollection<WidgetBase>>(ref this._secondWidgets, value, nameof (secondWidgets));
      }
    }

    public ObservableCollection<ModuleBase> Modules
    {
      get => this._modules;
      set
      {
        this.SetProperty<ObservableCollection<ModuleBase>>(ref this._modules, value, nameof (Modules));
      }
    }

    public ObservableCollection<ModuleBase> Capabilities
    {
      get => this._capabilities;
      set
      {
        this.SetProperty<ObservableCollection<ModuleBase>>(ref this._capabilities, value, nameof (Capabilities));
      }
    }

    public ObservableCollection<Session> Sessions
    {
      get => this._sessions;
      set
      {
        this.SetProperty<ObservableCollection<Session>>(ref this._sessions, value, nameof (Sessions));
      }
    }

    public Session currentSession
    {
      get => this._currentSession;
      set => this.SetProperty<Session>(ref this._currentSession, value, nameof (currentSession));
    }

    public Session nextSession
    {
      get => this._nextSession;
      set => this.SetProperty<Session>(ref this._nextSession, value, nameof (nextSession));
    }

    public Banner Banner
    {
      get => this._banner;
      set => this.SetProperty<Banner>(ref this._banner, value, nameof (Banner));
    }

    public Color primaryHouseColor
    {
      get => this._primaryHouseColor;
      set
      {
        this.SetProperty<Color>(ref this._primaryHouseColor, value, nameof (primaryHouseColor));
      }
    }

    public Color secondaryHouseColor
    {
      get => this._secondaryHouseColor;
      set
      {
        this.SetProperty<Color>(ref this._secondaryHouseColor, value, nameof (secondaryHouseColor));
      }
    }

    public async void BannerRefresh()
    {
      string selectedBanner = Preferences.Get("Banner", "Mountains");
      List<Banner> source = ThemeManager.DefaultLocalBanners();
      Banner banner1 = source.FirstOrDefault<Banner>((Func<Banner, bool>) (x => x.id == selectedBanner));
      if (banner1 == null)
      {
        string str = Preferences.Get("BannerJson", "");
        banner1 = !(str != "") ? source.FirstOrDefault<Banner>((Func<Banner, bool>) (x => x.id == "Mountains")) : JsonConvert.DeserializeObject<Banner>(str);
      }
      if (banner1.isLocal)
      {
        if (banner1.type == "img")
        {
          ImageSource imageSource = ImageSource.FromResource("SCIEToday.Images.Banner." + banner1.id + ".png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
          if (imageSource != null)
            banner1.BannerImg = imageSource;
        }
        else if (banner1.type == "house")
        {
          ImageSource imageSource = ImageSource.FromResource("SCIEToday.Images.Banner." + banner1.id.Replace("House", MainProgram.Profile.House) + ".png", typeof (AccountPageViewModel).GetTypeInfo().Assembly);
          if (imageSource != null)
            banner1.BannerImg = imageSource;
        }
      }
      else if (banner1.type == "html")
      {
        Banner banner2 = banner1;
        banner2.webViewSource = ThemeManager.GetBannerWebviewSource(ThemeManager.ProcessHtmlFile(await Filewrite.loadDataByKey("BannerHtml")));
        banner2 = (Banner) null;
      }
      else if (banner1.type == "img")
        banner1.BannerImg = ImageService.GetFromDisk("BannerImg");
      this.Banner = banner1;
      banner1 = (Banner) null;
    }

    private async void RefreshEverything()
    {
      await MainProgram.RefreshGlobalData();
      this.IsRefreshing = false;
    }

    public HomePageViewModel(HomePage _homepage)
    {
      MainProgram.homepageViewModel = this;
      this.timetable = (ICommand) new Command((Action) (() => this.GoToTimetable()));
      this.assessment = (ICommand) new Command((Action) (() => this.GoToAssessment()));
      this.examtimetable = (ICommand) new Command((Action) (() => this.GoToExamTimetable()));
      this.attendance = (ICommand) new Command((Action) (() => this.GoToAttendance()));
      MainProgram.ProfileRefresh += new MainProgram.EventHandler(this.ProfileRefresh);
      MainProgram.ThemeRefresh += new MainProgram.EventHandler(this.ThemeRefresh);
      MainProgram.BannerRefresh += new MainProgram.EventHandler(this.BannerRefresh);
      MainProgram.OnAppAppear += new MainProgram.EventHandler(this.ImmediateUpdate);
      MainProgram.TimetableRefresh += new MainProgram.EventHandler(this.TimetableRefresh);
      MainProgram.GeneralRefresh += new MainProgram.EventHandler(this.RefreshData);
      this.homepage = _homepage;
      this.WidgetConstruct();
      this.BannerRefresh();
      ObservableCollection<ModuleBase> modules1 = this.Modules;
      ModuleWebCMS moduleWebCms = new ModuleWebCMS();
      moduleWebCms.viewModel = this;
      modules1.Add((ModuleBase) moduleWebCms);
      ObservableCollection<ModuleBase> modules2 = this.Modules;
      ModuleExamTimetable moduleExamTimetable = new ModuleExamTimetable();
      moduleExamTimetable.viewModel = this;
      modules2.Add((ModuleBase) moduleExamTimetable);
      ObservableCollection<ModuleBase> modules3 = this.Modules;
      ModuleHomeWork moduleHomeWork = new ModuleHomeWork();
      moduleHomeWork.viewModel = this;
      modules3.Add((ModuleBase) moduleHomeWork);
      ObservableCollection<ModuleBase> modules4 = this.Modules;
      ModuleAttendance moduleAttendance = new ModuleAttendance();
      moduleAttendance.viewModel = this;
      modules4.Add((ModuleBase) moduleAttendance);
      ObservableCollection<ModuleBase> modules5 = this.Modules;
      ModuleBulletin moduleBulletin = new ModuleBulletin();
      moduleBulletin.viewModel = this;
      modules5.Add((ModuleBase) moduleBulletin);
      ObservableCollection<ModuleBase> modules6 = this.Modules;
      ModuleCalendar moduleCalendar = new ModuleCalendar();
      moduleCalendar.viewModel = this;
      modules6.Add((ModuleBase) moduleCalendar);
      ObservableCollection<ModuleBase> modules7 = this.Modules;
      ModuleNotice moduleNotice = new ModuleNotice();
      moduleNotice.viewModel = this;
      modules7.Add((ModuleBase) moduleNotice);
      ObservableCollection<ModuleBase> modules8 = this.Modules;
      ModuleReport moduleReport = new ModuleReport();
      moduleReport.viewModel = this;
      modules8.Add((ModuleBase) moduleReport);
      ObservableCollection<ModuleBase> modules9 = this.Modules;
      ModuleActivity moduleActivity = new ModuleActivity();
      moduleActivity.viewModel = this;
      modules9.Add((ModuleBase) moduleActivity);
      ObservableCollection<ModuleBase> modules10 = this.Modules;
      ModuleEcaAttendance moduleEcaAttendance = new ModuleEcaAttendance();
      moduleEcaAttendance.viewModel = this;
      modules10.Add((ModuleBase) moduleEcaAttendance);
      ObservableCollection<ModuleBase> modules11 = this.Modules;
      ModuleCourseInfo moduleCourseInfo = new ModuleCourseInfo();
      moduleCourseInfo.viewModel = this;
      modules11.Add((ModuleBase) moduleCourseInfo);
      ObservableCollection<ModuleBase> modules12 = this.Modules;
      ModuleLeave moduleLeave = new ModuleLeave();
      moduleLeave.viewModel = this;
      modules12.Add((ModuleBase) moduleLeave);
      ObservableCollection<ModuleBase> capabilities = this.Capabilities;
      CapabilityLeave capabilityLeave = new CapabilityLeave();
      capabilityLeave.viewModel = this;
      capabilities.Add((ModuleBase) capabilityLeave);
      Device.StartTimer(TimeSpan.FromSeconds(20.0), (Func<bool>) (() =>
      {
        Device.InvokeOnMainThreadAsync((Action) (() => this.ImmediateUpdate()));
        return true;
      }));
      this.LoadWidgetCache();
      this.CapabilityRefresh();
    }

    public async void LoadWidgetCache()
    {
      foreach (WidgetBase widget in (Collection<WidgetBase>) this._widgets)
        await widget.LoadCache();
      this.RefreshRelevancy();
    }

    public void WidgetConstruct()
    {
      ObservableCollection<WidgetBase> widgets1 = this._widgets;
      WidgetHomework widgetHomework = new WidgetHomework();
      widgetHomework.Homepage = this;
      widgets1.Add((WidgetBase) widgetHomework);
      ObservableCollection<WidgetBase> widgets2 = this._widgets;
      WidgetNotice widgetNotice = new WidgetNotice();
      widgetNotice.Homepage = this;
      widgets2.Add((WidgetBase) widgetNotice);
      ObservableCollection<WidgetBase> widgets3 = this._widgets;
      WidgetAssessment widgetAssessment = new WidgetAssessment();
      widgetAssessment.Homepage = this;
      widgets3.Add((WidgetBase) widgetAssessment);
      ObservableCollection<WidgetBase> widgets4 = this._widgets;
      WidgetBulletin widgetBulletin = new WidgetBulletin();
      widgetBulletin.Homepage = this;
      widgets4.Add((WidgetBase) widgetBulletin);
      ObservableCollection<WidgetBase> widgets5 = this._widgets;
      WidgetEvents widgetEvents = new WidgetEvents();
      widgetEvents.Homepage = this;
      widgets5.Add((WidgetBase) widgetEvents);
      ObservableCollection<WidgetBase> widgets6 = this._widgets;
      WidgetExam widgetExam = new WidgetExam();
      widgetExam.Homepage = this;
      widgets6.Add((WidgetBase) widgetExam);
      ObservableCollection<WidgetBase> widgets7 = this._widgets;
      WidgetChristmas widgetChristmas = new WidgetChristmas();
      widgetChristmas.Homepage = this;
      widgets7.Add((WidgetBase) widgetChristmas);
    }

    public void RefreshRelevancy()
    {
      this.Widgets = new ObservableCollection<WidgetBase>(this._widgets.OrderByDescending<WidgetBase, double>((Func<WidgetBase, double>) (x => x.Relevancy)).ToList<WidgetBase>());
      this.secondWidgets = new ObservableCollection<WidgetBase>(this.Widgets.Skip<WidgetBase>(2).ToList<WidgetBase>());
      bool flag = false;
      foreach (WidgetBase secondWidget in (Collection<WidgetBase>) this.secondWidgets)
      {
        if (secondWidget.Visible)
        {
          flag = true;
          break;
        }
      }
      this.WidgetBoardVisible = flag;
    }

    public async void CapabilityRefresh()
    {
      this.capabilityVisibility = await Filewrite.loadDataByKey("capabilities", "false") == "true";
    }

    public void ImmediateUpdate() => this.TimetableRefresh();

    public async void RefreshData()
    {
      if (this.timetableRefreshed)
        this.TimetableRefresh();
      foreach (WidgetBase widget in (Collection<WidgetBase>) this._widgets)
        await widget.Refresh();
      this.RefreshRelevancy();
      this.CapabilityRefresh();
    }

    public void ProfileRefresh()
    {
      this.Name = MainProgram.Profile.Name;
      this.Number = MainProgram.Profile.Number;
      this.Class = MainProgram.Profile.Class;
      this.House = MainProgram.Profile.House;
    }

    public void ThemeRefresh()
    {
      this.primaryHouseColor = MainProgram.housePrimaryColor();
      this.secondaryHouseColor = MainProgram.houseSecondaryColor();
      this.homepage.SetBanner(this.primaryHouseColor, this.secondaryHouseColor);
      this.BannerRefresh();
    }

    public async void TimetableRefresh()
    {
      try
      {
        if (MainProgram.ProcessedTimetableDay.Count < 5)
          return;
        this.timetableRefreshed = true;
        if (this.isWorkday(DateTime.Now))
        {
          this.upSession = MainProgram.UpcomingSession();
          if (this.upSession != null)
          {
            this.nextClassVisibility = true;
            this.nextSession = this.upSession;
          }
          else
            this.nextClassVisibility = false;
          DateTime now = DateTime.Now;
          int num = (int) now.DayOfWeek;
          switch (num)
          {
            case 0:
            case 6:
              num = 1;
              break;
          }
          int key = num - 1;
          List<Session> activeSession = MainProgram.ProcessedTimetableDay[key].activeSession;
          now = DateTime.Now;
          TimeSpan timeOfDay = now.TimeOfDay;
          for (int index = 0; index < activeSession.Count; ++index)
          {
            Session session = activeSession[index];
            if (session.startTime < timeOfDay && session.endTime > timeOfDay)
            {
              this.currentClassVisibility = true;
              this.currentClassProgress = (timeOfDay.TotalSeconds - session.startTime.TotalSeconds) / (session.endTime.TotalSeconds - session.startTime.TotalSeconds);
              if (this.currentSession == session)
                return;
              this.currentSession = session;
              return;
            }
          }
          this.currentClassVisibility = false;
        }
        else
        {
          this.currentClassVisibility = false;
          this.nextClassVisibility = false;
        }
      }
      catch (Exception ex)
      {
      }
    }

    private bool isWorkday(DateTime date)
    {
      return date.DayOfWeek != DayOfWeek.Sunday && date.DayOfWeek != DayOfWeek.Saturday;
    }

    public void UpdateGreetingMessage()
    {
      DateTime now = DateTime.Now;
      if (now.Hour < 3)
        this.greetingText = "Sweet Dreams";
      else if (now.Hour < 6)
        this.greetingText = "Staying up late";
      else if (now.Hour < 7)
        this.greetingText = "Morning";
      else if (now.Hour < 12)
        this.greetingText = "Good Morning";
      else if (now.Hour < 18)
        this.greetingText = "Good Afternoon";
      else if (now.Hour < 21)
        this.greetingText = "Good Evening";
      else if (now.Hour < 23)
        this.greetingText = "Good Night";
      else
        this.greetingText = "Sweet Dreams";
    }

    public void GoToTimetable()
    {
      ((MultiPage<Page>) MainProgram.mainPage).CurrentPage = ((MultiPage<Page>) MainProgram.mainPage).Children[1];
      if (this.upSession != null)
        MainProgram.timetablePage.SelectDay(this.upSession.day);
      else
        MainProgram.timetablePage.SelectDay((int) (DateTime.Now.DayOfWeek - 1));
    }

    public void GoToAssessment()
    {
      ((MultiPage<Page>) MainProgram.mainPage).CurrentPage = ((MultiPage<Page>) MainProgram.mainPage).Children[3];
      MainProgram.assessmentViewModel.SelectedSubject(this.recentTest.className, false);
    }

    public async void GoToExamTimetable()
    {
      await ((NavigableElement) this.homepage).Navigation.PushAsync((Page) new ExamTimetablePage(), true);
    }

    public async void GoToAttendance()
    {
      await ((NavigableElement) this.homepage).Navigation.PushAsync((Page) new AttendancePage(), true);
    }

    public bool IsRefreshing
    {
      get => this._isRefreshing;
      set => this.SetProperty<bool>(ref this._isRefreshing, value, nameof (IsRefreshing));
    }

    public bool WidgetBoardVisible
    {
      get => this._widgetBoardVisible;
      set
      {
        this.SetProperty<bool>(ref this._widgetBoardVisible, value, nameof (WidgetBoardVisible));
      }
    }

    public double ToolHeight
    {
      get => this._toolHeight;
      set => this.SetProperty<double>(ref this._toolHeight, value, nameof (ToolHeight));
    }

    public double IconSize
    {
      get => this._iconSize;
      set => this.SetProperty<double>(ref this._iconSize, value, nameof (IconSize));
    }

    public bool nextClassVisibility
    {
      get => this._nextClassVisibility;
      set
      {
        this.SetProperty<bool>(ref this._nextClassVisibility, value, nameof (nextClassVisibility));
      }
    }

    public bool currentClassVisibility
    {
      get => this._currentClassVisibility;
      set
      {
        this.SetProperty<bool>(ref this._currentClassVisibility, value, nameof (currentClassVisibility));
      }
    }

    public bool capabilityVisibility
    {
      get => this._capabilityVisibility;
      set
      {
        this.SetProperty<bool>(ref this._capabilityVisibility, value, nameof (capabilityVisibility));
      }
    }

    public double currentClassProgress
    {
      get => this._currentClassProgress;
      set
      {
        this.SetProperty<double>(ref this._currentClassProgress, value, nameof (currentClassProgress));
      }
    }

    public string greetingText
    {
      get => this._greetingText;
      set => this.SetProperty<string>(ref this._greetingText, value, nameof (greetingText));
    }

    public string Name
    {
      get => this._name;
      set => this.SetProperty<string>(ref this._name, value, nameof (Name));
    }

    public string Number
    {
      get => this._number;
      set => this.SetProperty<string>(ref this._number, value, nameof (Number));
    }

    public string Class
    {
      get => this._class;
      set => this.SetProperty<string>(ref this._class, value, nameof (Class));
    }

    public string House
    {
      get => this._house;
      set => this.SetProperty<string>(ref this._house, value, nameof (House));
    }
  }
}
