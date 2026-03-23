// Decompiled with JetBrains decompiler
// Type: SCIEToday.CalendarPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Controls;
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Xml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("CalendarPage.xaml")]
  public class CalendarPage : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private ContentPage calendarPage;

    public CalendarPage()
    {
      this.InitializeComponent();
      ((BindableObject) this).BindingContext = (object) new CalendarPageViewModel();
    }

    private async void OnUpcomingAppointmentsButtonClicked(object sender, EventArgs e)
    {
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (CalendarPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "CalendarPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 9);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 9);
        BindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 9);
        BindingExtension bindingExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension5 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 20, 9);
        BindingExtension bindingExtension6;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension6 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 21, 9);
        Type type1;
        VisualDiagnostics.RegisterSourceInfo((object) (type1 = typeof (CalendarPageViewModel)), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 23, 9);
        RelativeSourceExtension relativeSourceExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (relativeSourceExtension1 = new RelativeSourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 23, 9);
        BindingExtension bindingExtension7;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension7 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 23, 9);
        Type type2;
        VisualDiagnostics.RegisterSourceInfo((object) (type2 = typeof (CalendarPageViewModel)), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 9);
        RelativeSourceExtension relativeSourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (relativeSourceExtension2 = new RelativeSourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 9);
        BindingExtension bindingExtension8;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension8 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 9);
        Type type3;
        VisualDiagnostics.RegisterSourceInfo((object) (type3 = typeof (CalendarPageViewModel)), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 25, 9);
        RelativeSourceExtension relativeSourceExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (relativeSourceExtension3 = new RelativeSourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 25, 9);
        BindingExtension bindingExtension9;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension9 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 25, 9);
        Type type4;
        VisualDiagnostics.RegisterSourceInfo((object) (type4 = typeof (CalendarPageViewModel)), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 26, 9);
        RelativeSourceExtension relativeSourceExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (relativeSourceExtension4 = new RelativeSourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 26, 9);
        BindingExtension bindingExtension10;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension10 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 26, 9);
        Type type5;
        VisualDiagnostics.RegisterSourceInfo((object) (type5 = typeof (CalendarPageViewModel)), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 27, 9);
        RelativeSourceExtension relativeSourceExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (relativeSourceExtension5 = new RelativeSourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 27, 9);
        BindingExtension bindingExtension11;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension11 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 27, 9);
        BindingExtension bindingExtension12;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension12 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 29, 9);
        Type type6;
        VisualDiagnostics.RegisterSourceInfo((object) (type6 = typeof (CalendarPageViewModel)), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 30, 9);
        RelativeSourceExtension relativeSourceExtension6;
        VisualDiagnostics.RegisterSourceInfo((object) (relativeSourceExtension6 = new RelativeSourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 30, 9);
        BindingExtension bindingExtension13;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension13 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 30, 9);
        Type type7;
        VisualDiagnostics.RegisterSourceInfo((object) (type7 = typeof (CalendarPageViewModel)), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 9);
        RelativeSourceExtension relativeSourceExtension7;
        VisualDiagnostics.RegisterSourceInfo((object) (relativeSourceExtension7 = new RelativeSourceExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 9);
        BindingExtension bindingExtension14;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension14 = new BindingExtension()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 9);
        CalendarHeader calendarHeader;
        VisualDiagnostics.RegisterSourceInfo((object) (calendarHeader = new CalendarHeader()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 14);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 38, 14);
        Xamarin.Plugin.Calendar.Controls.Calendar calendar;
        VisualDiagnostics.RegisterSourceInfo((object) (calendar = new Xamarin.Plugin.Calendar.Controls.Calendar()), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 10);
        CalendarPage calendarPage;
        VisualDiagnostics.RegisterSourceInfo((object) (calendarPage = this), new Uri("CalendarPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) calendarPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) calendarPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("calendarPage", (object) calendarPage);
        if (((Element) calendarPage).StyleId == null)
          ((Element) calendarPage).StyleId = "calendarPage";
        this.calendarPage = (ContentPage) calendarPage;
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type8 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) calendarPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type8, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type9 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver1.Add("controls", "clr-namespace:SCIEToday.Controls");
        namespaceResolver1.Add("plugin", "clr-namespace:Xamarin.Plugin.Calendar.Controls;assembly=Xamarin.Plugin.Calendar");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (CalendarPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type9, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type10 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) calendarPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type10, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type11 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver2.Add("controls", "clr-namespace:SCIEToday.Controls");
        namespaceResolver2.Add("plugin", "clr-namespace:Xamarin.Plugin.Calendar.Controls;assembly=Xamarin.Plugin.Calendar");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (CalendarPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type11, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension15 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type12 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) calendarPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type12, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type13 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver3.Add("controls", "clr-namespace:SCIEToday.Controls");
        namespaceResolver3.Add("plugin", "clr-namespace:Xamarin.Plugin.Calendar.Controls;assembly=Xamarin.Plugin.Calendar");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (CalendarPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type13, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension15).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) calendarPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) calendarPage).SetValue(Page.TitleProperty, (object) "Calendar");
        ((BindableObject) calendar).SetValue(View.MarginProperty, (object) new Thickness(16.0, 0.0, 16.0, 24.0));
        bindingExtension2.Path = "Events";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.EventsProperty, bindingBase2);
        ((BindableObject) calendar).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        bindingExtension3.Path = "MaximumDate";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.MaximumDateProperty, bindingBase3);
        bindingExtension4.Path = "MinimumDate";
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.MinimumDateProperty, bindingBase4);
        bindingExtension5.Path = "Month";
        BindingBase bindingBase5 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.MonthProperty, bindingBase5);
        bindingExtension6.Path = "SelectedDate";
        BindingBase bindingBase6 = ((IMarkupExtension<BindingBase>) bindingExtension6).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.SelectedDateProperty, bindingBase6);
        ((BindableObject) calendar).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        relativeSourceExtension1.AncestorType = type1;
        RelativeBindingSource relativeBindingSource1 = ((IMarkupExtension<RelativeBindingSource>) relativeSourceExtension1).ProvideValue((IServiceProvider) null);
        bindingExtension7.Source = (object) relativeBindingSource1;
        bindingExtension7.Path = "primaryHouseColor";
        BindingBase bindingBase7 = ((IMarkupExtension<BindingBase>) bindingExtension7).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.DaysTitleColorProperty, bindingBase7);
        relativeSourceExtension2.AncestorType = type2;
        RelativeBindingSource relativeBindingSource2 = ((IMarkupExtension<RelativeBindingSource>) relativeSourceExtension2).ProvideValue((IServiceProvider) null);
        bindingExtension8.Source = (object) relativeBindingSource2;
        bindingExtension8.Path = "primaryHouseColor";
        BindingBase bindingBase8 = ((IMarkupExtension<BindingBase>) bindingExtension8).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.TodayOutlineColorProperty, bindingBase8);
        relativeSourceExtension3.AncestorType = type3;
        RelativeBindingSource relativeBindingSource3 = ((IMarkupExtension<RelativeBindingSource>) relativeSourceExtension3).ProvideValue((IServiceProvider) null);
        bindingExtension9.Source = (object) relativeBindingSource3;
        bindingExtension9.Path = "primaryHouseColor";
        BindingBase bindingBase9 = ((IMarkupExtension<BindingBase>) bindingExtension9).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.MonthLabelColorProperty, bindingBase9);
        relativeSourceExtension4.AncestorType = type4;
        RelativeBindingSource relativeBindingSource4 = ((IMarkupExtension<RelativeBindingSource>) relativeSourceExtension4).ProvideValue((IServiceProvider) null);
        bindingExtension10.Source = (object) relativeBindingSource4;
        bindingExtension10.Path = "primaryHouseColor";
        BindingBase bindingBase10 = ((IMarkupExtension<BindingBase>) bindingExtension10).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.SelectedDateColorProperty, bindingBase10);
        relativeSourceExtension5.AncestorType = type5;
        RelativeBindingSource relativeBindingSource5 = ((IMarkupExtension<RelativeBindingSource>) relativeSourceExtension5).ProvideValue((IServiceProvider) null);
        bindingExtension11.Source = (object) relativeBindingSource5;
        bindingExtension11.Path = "primaryHouseColor";
        BindingBase bindingBase11 = ((IMarkupExtension<BindingBase>) bindingExtension11).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.SelectedDayBackgroundColorProperty, bindingBase11);
        ((BindableObject) calendar).SetValue(Xamarin.Plugin.Calendar.Controls.Calendar.SelectedDayTextColorProperty, (object) Color.White);
        bindingExtension12.Path = "Year";
        BindingBase bindingBase12 = ((IMarkupExtension<BindingBase>) bindingExtension12).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.YearProperty, bindingBase12);
        relativeSourceExtension6.AncestorType = type6;
        RelativeBindingSource relativeBindingSource6 = ((IMarkupExtension<RelativeBindingSource>) relativeSourceExtension6).ProvideValue((IServiceProvider) null);
        bindingExtension13.Source = (object) relativeBindingSource6;
        bindingExtension13.Path = "primaryHouseColor";
        BindingBase bindingBase13 = ((IMarkupExtension<BindingBase>) bindingExtension13).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.EventIndicatorSelectedColorProperty, bindingBase13);
        relativeSourceExtension7.AncestorType = type7;
        RelativeBindingSource relativeBindingSource7 = ((IMarkupExtension<RelativeBindingSource>) relativeSourceExtension7).ProvideValue((IServiceProvider) null);
        bindingExtension14.Source = (object) relativeBindingSource7;
        bindingExtension14.Path = "primaryHouseColor";
        BindingBase bindingBase14 = ((IMarkupExtension<BindingBase>) bindingExtension14).ProvideValue((IServiceProvider) null);
        ((BindableObject) calendar).SetBinding(Xamarin.Plugin.Calendar.Controls.Calendar.EventIndicatorColorProperty, bindingBase14);
        ((BindableObject) calendar).SetValue(Xamarin.Plugin.Calendar.Controls.Calendar.HeaderSectionTemplateProperty, (object) calendarHeader);
        DataTemplate dataTemplate2 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        CalendarPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_7 xamlCdataTemplate7 = new CalendarPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_7();
        object[] objArray4 = new object[0 + 3];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) calendar;
        objArray4[2] = (object) calendarPage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate7.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate7.root = calendarPage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate7.LoadDataTemplate);
        ((IDataTemplate) dataTemplate2).LoadTemplate = func;
        ((BindableObject) calendar).SetValue(Xamarin.Plugin.Calendar.Controls.Calendar.EventTemplateProperty, (object) dataTemplate1);
        ((BindableObject) calendarPage).SetValue(ContentPage.ContentProperty, (object) calendar);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<CalendarPage>(this, typeof (CalendarPage));
      this.calendarPage = NameScopeExtensions.FindByName<ContentPage>((Element) this, "calendarPage");
    }
  }
}
