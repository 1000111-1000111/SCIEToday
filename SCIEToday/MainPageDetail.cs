// Decompiled with JetBrains decompiler
// Type: SCIEToday.MainPageDetail
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Rg.Plugins.Popup.Extensions;
using Rg.Plugins.Popup.Pages;
using SCIEToday.Models;
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable enable
namespace SCIEToday
{
  [XamlFilePath("MainPageDetail.xaml")]
  public class MainPageDetail : TabbedPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private 
    #nullable disable
    HomeworkPage homeworkPage;

    public MainPageDetail()
    {
      this.InitializeComponent();
      MainProgram.mainPage = this;
      if (Device.Idiom != 1)
      {
        TimetablePageDesktop timetablePageDesktop = new TimetablePageDesktop();
        ((Page) timetablePageDesktop).IconImageSource = ImageSource.op_Implicit("schedule.png");
        ((Page) timetablePageDesktop).Title = "Timetable";
        ((MultiPage<Page>) this).Children.Insert(1, (Page) timetablePageDesktop);
        Assessments assessments = new Assessments();
        ((Page) assessments).IconImageSource = ImageSource.op_Implicit("assessment.png");
        ((Page) assessments).Title = "Assessments";
        ((MultiPage<Page>) this).Children.Insert(3, (Page) assessments);
      }
      else
      {
        TimetablePage timetablePage = new TimetablePage();
        ((Page) timetablePage).IconImageSource = ImageSource.op_Implicit("schedule.png");
        ((Page) timetablePage).Title = "Timetable";
        ((MultiPage<Page>) this).Children.Insert(1, (Page) timetablePage);
        NavigationPage navigationPage = new NavigationPage((Page) new AssessmentPage());
        ((Page) navigationPage).IconImageSource = ImageSource.op_Implicit("assessment.png");
        ((Page) navigationPage).Title = "Assessments";
        ((MultiPage<Page>) this).Children.Insert(3, (Page) navigationPage);
      }
      Task.Run((Func<Task>) (() => MainProgram.PreInit())).GetAwaiter().GetResult();
      MainProgram.ThemeRefresh += new MainProgram.EventHandler(this.RefreshTabBarColor);
      MainProgram.PostInit();
    }

    public void RefreshTabBarColor()
    {
      Device.InvokeOnMainThreadAsync<Color>((Func<Color>) (() => this.SelectedTabColor = MainProgram.housePrimaryColor()));
    }

    public void LoginPage()
    {
      Device.InvokeOnMainThreadAsync((Func<Task>) (() => ((NavigableElement) this).Navigation.PushModalAsync((Page) new SCIEToday.LoginPage())));
    }

    public void Notification(string message)
    {
      Device.InvokeOnMainThreadAsync((Func<Task>) (() => NavigationExtension.PushPopupAsync(((NavigableElement) this).Navigation, (PopupPage) new AlertPopupPage(message), true)));
    }

    public void SystemAlert(string title, string message)
    {
      Device.InvokeOnMainThreadAsync((Func<Task>) (async () => await Application.Current.MainPage.DisplayAlert(title, message, "OK")));
    }

    public void Celebration()
    {
      Device.InvokeOnMainThreadAsync((Func<Task>) (() => NavigationExtension.PushPopupAsync(((NavigableElement) this).Navigation, (PopupPage) new CelebrationPopup(), true)));
    }

    public async Task ChangeThemeAsync(Profile profile)
    {
      await Device.InvokeOnMainThreadAsync((Func<Task>) (async () => await ThemeManager.updateThemeAsync(profile)));
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (MainPageDetail).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "MainPageDetail.xaml",
          Instance = (object) this
        }))
        {
          this.__InitComponentRuntime();
          return;
        }
      }
      if (XamlLoader.XamlFileProvider != null && XamlLoader.XamlFileProvider(((object) this).GetType()) != null)
      {
        this.__InitComponentRuntime();
      }
      else
      {
        HomePage homePage;
        VisualDiagnostics.RegisterSourceInfo((object) (homePage = new HomePage()), new Uri("MainPageDetail.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 5);
        NavigationPage navigationPage1;
        VisualDiagnostics.RegisterSourceInfo((object) (navigationPage1 = new NavigationPage((Page) homePage)), new Uri("MainPageDetail.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 3);
        HomeworkPage homeworkPage;
        VisualDiagnostics.RegisterSourceInfo((object) (homeworkPage = new HomeworkPage()), new Uri("MainPageDetail.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 5);
        NavigationPage navigationPage2;
        VisualDiagnostics.RegisterSourceInfo((object) (navigationPage2 = new NavigationPage((Page) homeworkPage)), new Uri("MainPageDetail.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 3);
        MainPageDetail mainPageDetail;
        VisualDiagnostics.RegisterSourceInfo((object) (mainPageDetail = this), new Uri("MainPageDetail.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) mainPageDetail) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) mainPageDetail, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("homeworkPage", (object) homeworkPage);
        if (((Element) homeworkPage).StyleId == null)
          ((Element) homeworkPage).StyleId = "homeworkPage";
        this.homeworkPage = homeworkPage;
        ((BindableObject) mainPageDetail).SetValue(TabbedPage.ToolbarPlacementProperty, (object) (ToolbarPlacement) 2);
        ((BindableObject) mainPageDetail).SetValue(Page.UseSafeAreaProperty, (object) true);
        ((BindableObject) mainPageDetail).SetValue(Page.TitleProperty, (object) "Detail Page");
        ((BindableObject) mainPageDetail).SetValue(NavigationPage.HasNavigationBarProperty, (object) false);
        ((BindableObject) mainPageDetail).SetValue(TabbedPage.IsSwipePagingEnabledProperty, (object) true);
        ((BindableObject) navigationPage1).SetValue(Page.TitleProperty, (object) "Home");
        ((BindableObject) navigationPage1).SetValue(Page.IconImageSourceProperty, new ImageSourceConverter().ConvertFromInvariantString("today.png"));
        ((BindableObject) navigationPage1).SetValue(NavigationPage.PrefersLargeTitlesProperty, (object) true);
        ((MultiPage<Page>) mainPageDetail).Children.Add((Page) navigationPage1);
        ((BindableObject) navigationPage2).SetValue(Page.TitleProperty, (object) "Homework");
        ((BindableObject) navigationPage2).SetValue(Page.IconImageSourceProperty, new ImageSourceConverter().ConvertFromInvariantString("homework.png"));
        ((MultiPage<Page>) mainPageDetail).Children.Add((Page) navigationPage2);
      }
    }

    private void __InitComponentRuntime()
    {
      Xamarin.Forms.Xaml.Extensions.LoadFromXaml<MainPageDetail>(this, typeof (MainPageDetail));
      this.homeworkPage = NameScopeExtensions.FindByName<HomeworkPage>((Element) this, "homeworkPage");
    }
  }
}
