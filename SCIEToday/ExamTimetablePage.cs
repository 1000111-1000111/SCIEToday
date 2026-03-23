// Decompiled with JetBrains decompiler
// Type: SCIEToday.ExamTimetablePage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Lottie.Forms;
using Plugin.Calendars;
using Plugin.Calendars.Abstractions;
using SCIEToday.Models;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using Xamarin.CommunityToolkit.UI.Views;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable enable
namespace SCIEToday
{
  [XamlFilePath("ExamTimetablePage.xaml")]
  public class ExamTimetablePage : ContentPage
  {
    private 
    #nullable disable
    ExamTimetableViewModel viewModel;

    public ExamTimetablePage()
    {
      this.InitializeComponent();
      this.viewModel = new ExamTimetableViewModel();
      ((BindableObject) this).BindingContext = (object) this.viewModel;
    }

    private async void CalendarSync(object sender, EventArgs e)
    {
      ExamTimetablePage examTimetablePage = this;
      IList<Calendar> calendars;
      Calendar selectedCalendar;
      IOrderedEnumerable<Exam> exams;
      IList<CalendarEvent> prev;
      if (Device.RuntimePlatform != "iOS")
      {
        MainProgram.mainPage.Notification("Not Supported on Android");
        calendars = (IList<Calendar>) null;
        selectedCalendar = (Calendar) null;
        exams = (IOrderedEnumerable<Exam>) null;
        prev = (IList<CalendarEvent>) null;
      }
      else
      {
        calendars = await CrossCalendars.Current.GetCalendarsAsync();
        string str = await ((Page) examTimetablePage).DisplayActionSheet("Select calendar to sync", "Cancel", (string) null, calendars.Select<Calendar, string>((Func<Calendar, string>) (x => x.Name)).ToArray<string>());
        selectedCalendar = (Calendar) null;
        foreach (Calendar calendar in (IEnumerable<Calendar>) calendars)
        {
          if (calendar.Name == str)
          {
            selectedCalendar = calendar;
            break;
          }
        }
        if (selectedCalendar == null)
        {
          calendars = (IList<Calendar>) null;
          selectedCalendar = (Calendar) null;
          exams = (IOrderedEnumerable<Exam>) null;
          prev = (IList<CalendarEvent>) null;
        }
        else
        {
          exams = examTimetablePage.viewModel.exams.OrderBy<Exam, DateTime>((Func<Exam, DateTime>) (x => x.parsedDatetime));
          if (exams.Count<Exam>() <= 0)
          {
            calendars = (IList<Calendar>) null;
            selectedCalendar = (Calendar) null;
            exams = (IOrderedEnumerable<Exam>) null;
            prev = (IList<CalendarEvent>) null;
          }
          else
          {
            prev = await CrossCalendars.Current.GetEventsAsync(selectedCalendar, DateTime.Now, exams.Last<Exam>().parsedDatetime.AddDays(5.0));
            foreach (Exam exam in (IEnumerable<Exam>) exams)
            {
              CalendarEvent examEvent = new CalendarEvent()
              {
                Name = exam.Subject + " " + exam.Code,
                Description = exam.Room + " " + exam.SeatNo,
                Start = exam.parsedDatetime,
                End = exam.parsedEndDatetime,
                Reminders = (IList<CalendarEventReminder>) new List<CalendarEventReminder>()
                {
                  new CalendarEventReminder()
                }
              };
              foreach (CalendarEvent calendarEvent in prev.Where<CalendarEvent>((Func<CalendarEvent, bool>) (x => x.Name == examEvent.Name)))
              {
                int num = await CrossCalendars.Current.DeleteEventAsync(selectedCalendar, calendarEvent) ? 1 : 0;
              }
              await CrossCalendars.Current.AddOrUpdateEventAsync(selectedCalendar, examEvent);
            }
            MainProgram.mainPage.Notification("Calendar Updated");
            calendars = (IList<Calendar>) null;
            selectedCalendar = (Calendar) null;
            exams = (IOrderedEnumerable<Exam>) null;
            prev = (IList<CalendarEvent>) null;
          }
        }
      }
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (ExamTimetablePage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "ExamTimetablePage.xaml",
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
        StaticResourceExtension resourceExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 6, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 6, 14);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 6, 14);
        ToolbarItem toolbarItem;
        VisualDiagnostics.RegisterSourceInfo((object) (toolbarItem = new ToolbarItem()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 10);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 15);
        AnimationView animationView;
        VisualDiagnostics.RegisterSourceInfo((object) (animationView = new AnimationView()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 18);
        StateView stateView1;
        VisualDiagnostics.RegisterSourceInfo((object) (stateView1 = new StateView()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 18);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 37);
        BindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new BindingExtension()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 35);
        Image image;
        VisualDiagnostics.RegisterSourceInfo((object) (image = new Image()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 35, 42);
        Label label;
        VisualDiagnostics.RegisterSourceInfo((object) (label = new Label()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 37, 42);
        StackLayout stackLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout = new StackLayout()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 36);
        Grid grid1;
        VisualDiagnostics.RegisterSourceInfo((object) (grid1 = new Grid()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 30);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 42, 30);
        BoxView boxView;
        VisualDiagnostics.RegisterSourceInfo((object) (boxView = new BoxView()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 131, 30);
        CollectionView collectionView;
        VisualDiagnostics.RegisterSourceInfo((object) (collectionView = new CollectionView()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 22);
        StateView stateView2;
        VisualDiagnostics.RegisterSourceInfo((object) (stateView2 = new StateView()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 30, 18);
        Grid grid2;
        VisualDiagnostics.RegisterSourceInfo((object) (grid2 = new Grid()), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 10);
        ExamTimetablePage examTimetablePage;
        VisualDiagnostics.RegisterSourceInfo((object) (examTimetablePage = this), new Uri("ExamTimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) examTimetablePage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) examTimetablePage, (INameScope) nameScope);
        ((BindableObject) examTimetablePage).SetValue(Page.TitleProperty, (object) "Exam Timetable");
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) examTimetablePage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver1.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver1.Add("lottie", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (ExamTimetablePage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(6, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) examTimetablePage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver2.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver2.Add("lottie", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (ExamTimetablePage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(6, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension5 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) examTimetablePage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver3.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver3.Add("lottie", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (ExamTimetablePage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(6, 14)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) examTimetablePage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) toolbarItem).SetValue(MenuItem.IconImageSourceProperty, new ImageSourceConverter().ConvertFromInvariantString("schedule@2x.png"));
        toolbarItem.Order = (ToolbarItemOrder) 1;
        ((MenuItem) toolbarItem).Clicked += new System.EventHandler(examTimetablePage.CalendarSync);
        toolbarItem.Priority = 0;
        ((Page) examTimetablePage).ToolbarItems.Add(toolbarItem);
        bindingExtension2.Path = "currentState";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) grid2).SetBinding(StateLayout.CurrentStateProperty, bindingBase2);
        ((BindableObject) stateView1).SetValue(StateView.StateKeyProperty, (object) (LayoutState) 1);
        ((BindableObject) stateView1).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) animationView).SetValue(VisualElement.WidthRequestProperty, (object) 256.0);
        ((BindableObject) animationView).SetValue(VisualElement.HeightRequestProperty, (object) 256.0);
        ((BindableObject) animationView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.Center);
        ((BindableObject) animationView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.Center);
        ((BindableObject) animationView).SetValue(View.MarginProperty, (object) new Thickness(0.0, (double) sbyte.MinValue, 0.0, 0.0));
        ((BindableObject) animationView).SetValue(AnimationView.AnimationProperty, (object) "simpleloading.json");
        ((BindableObject) animationView).SetValue(AnimationView.AnimationSourceProperty, (object) (AnimationSource) 0);
        ((BindableObject) animationView).SetValue(AnimationView.RepeatModeProperty, (object) (RepeatMode) 2);
        ((BindableObject) animationView).SetValue(AnimationView.AutoPlayProperty, (object) true);
        ((BindableObject) stateView1).SetValue(ContentView.ContentProperty, (object) animationView);
        ((ICollection<StateView>) ((BindableObject) grid2).GetValue(StateLayout.StateViewsProperty)).Add(stateView1);
        ((BindableObject) stateView2).SetValue(StateView.StateKeyProperty, (object) (LayoutState) 5);
        ((BindableObject) stateView2).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        bindingExtension3.Path = "exams";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) collectionView).SetBinding(ItemsView.ItemsSourceProperty, bindingBase3);
        ((BindableObject) collectionView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 0.0, 0.0, 0.0));
        bindingExtension4.Path = "currentState";
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) null);
        ((BindableObject) grid1).SetBinding(StateLayout.CurrentStateProperty, bindingBase4);
        ((BindableObject) stackLayout).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.CenterAndExpand);
        ((BindableObject) stackLayout).SetValue(StackLayout.SpacingProperty, (object) 12.0);
        ((BindableObject) stackLayout).SetValue(View.MarginProperty, (object) new Thickness(0.0, (double) sbyte.MinValue, 0.0, 0.0));
        ((BindableObject) image).SetValue(VisualElement.HeightRequestProperty, (object) 128.0);
        ((BindableObject) image).SetValue(Image.SourceProperty, new ImageSourceConverter().ConvertFromInvariantString("empty.png"));
        ((Layout<View>) stackLayout).Children.Add((View) image);
        ((BindableObject) label).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.Center);
        ((BindableObject) label).SetValue(Label.TextProperty, (object) "Nothing");
        ((BindableObject) label).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        ((Layout<View>) stackLayout).Children.Add((View) label);
        ((ICollection<View>) grid1.Children).Add((View) stackLayout);
        ((BindableObject) collectionView).SetValue(ItemsView.EmptyViewProperty, (object) grid1);
        DataTemplate dataTemplate2 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        ExamTimetablePage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_13 xamlCdataTemplate13 = new ExamTimetablePage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_13();
        object[] objArray4 = new object[0 + 5];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) collectionView;
        objArray4[2] = (object) stateView2;
        objArray4[3] = (object) grid2;
        objArray4[4] = (object) examTimetablePage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate13.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate13.root = examTimetablePage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate13.LoadDataTemplate);
        ((IDataTemplate) dataTemplate2).LoadTemplate = func;
        ((BindableObject) collectionView).SetValue(ItemsView.ItemTemplateProperty, (object) dataTemplate1);
        ((BindableObject) boxView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 0.0, 0.0));
        ((BindableObject) boxView).SetValue(VisualElement.OpacityProperty, (object) 0.0);
        ((BindableObject) boxView).SetValue(VisualElement.HeightRequestProperty, (object) 100.0);
        ((BindableObject) collectionView).SetValue(StructuredItemsView.FooterProperty, (object) boxView);
        ((BindableObject) stateView2).SetValue(ContentView.ContentProperty, (object) collectionView);
        ((ICollection<StateView>) ((BindableObject) grid2).GetValue(StateLayout.StateViewsProperty)).Add(stateView2);
        ((BindableObject) examTimetablePage).SetValue(ContentPage.ContentProperty, (object) grid2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<ExamTimetablePage>(this, typeof (ExamTimetablePage));
    }
  }
}
