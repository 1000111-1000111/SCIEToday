// Decompiled with JetBrains decompiler
// Type: SCIEToday.TimetablePage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("TimetablePage.xaml")]
  public class TimetablePage : ContentPage
  {
    public TimetablePageBaseViewModel viewModel;
    public List<Frame> frames = new List<Frame>();
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private FlexLayout daySelection;

    public TimetablePage()
    {
      this.viewModel = (TimetablePageBaseViewModel) new TimetablePageViewModel(this);
      MainProgram.timetablePage = this.viewModel;
      this.InitializeComponent();
      ((BindableObject) this).BindingContext = (object) this.viewModel;
      this.Init();
    }

    private void Init()
    {
      NavigationPage.SetHasNavigationBar((BindableObject) this, false);
      for (int index = 0; index < 5; ++index)
        this.frames.Add((Frame) ((Layout<View>) this.daySelection).Children[index]);
      int num = (int) DateTime.Now.DayOfWeek;
      switch (num)
      {
        case 0:
        case 6:
          num = 1;
          break;
      }
      this.SelectDayUI(num - 1);
    }

    protected virtual void OnAppearing() => ((Page) this).OnAppearing();

    protected virtual void OnSizeAllocated(double width, double height)
    {
      ((Page) this).OnSizeAllocated(width, height);
      if (Device.Idiom != 2)
        ;
    }

    private void DaySelected(object sender, EventArgs e)
    {
      this.viewModel.SelectDay((int) ((TappedEventArgs) e).Parameter);
    }

    public void SelectDayUI(int index)
    {
      foreach (VisualElement frame in this.frames)
        VisualStateManager.GoToState(frame, "Unselected");
      VisualStateManager.GoToState((VisualElement) this.frames[index], "Selected");
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (TimetablePage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "TimetablePage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 14);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 14);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 25);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 22);
        FlexLayout flexLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (flexLayout = new FlexLayout()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 14);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 63, 30);
        DataTemplate dataTemplate2;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate2 = new DataTemplate()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 67, 26);
        StackLayout stackLayout1;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout1 = new StackLayout()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 63, 18);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 62, 14);
        StackLayout stackLayout2;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout2 = new StackLayout()), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 10);
        TimetablePage timetablePage;
        VisualDiagnostics.RegisterSourceInfo((object) (timetablePage = this), new Uri("TimetablePage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) timetablePage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) timetablePage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("daySelection", (object) flexLayout);
        if (((Element) flexLayout).StyleId == null)
          ((Element) flexLayout).StyleId = "daySelection";
        this.daySelection = flexLayout;
        ((BindableObject) timetablePage).SetValue(Page.UseSafeAreaProperty, (object) true);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) timetablePage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver1.Add("controls", "clr-namespace:SCIEToday.Controls");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver1.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (TimetablePage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) timetablePage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver2.Add("controls", "clr-namespace:SCIEToday.Controls");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver2.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (TimetablePage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension4 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) timetablePage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver3.Add("controls", "clr-namespace:SCIEToday.Controls");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver3.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (TimetablePage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 14)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) timetablePage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) timetablePage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        ((BindableObject) stackLayout2).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) flexLayout).SetValue(FlexLayout.JustifyContentProperty, new FlexJustifyTypeConverter().ConvertFromInvariantString("SpaceBetween"));
        ((BindableObject) flexLayout).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.Start);
        bindingExtension2.Path = "Dates";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) flexLayout).SetBinding(BindableLayout.ItemsSourceProperty, bindingBase2);
        ((BindableObject) flexLayout).SetValue(View.MarginProperty, (object) new Thickness(18.0, 6.0, 18.0, 6.0));
        DataTemplate dataTemplate3 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        TimetablePage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_28 xamlCdataTemplate28 = new TimetablePage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_28();
        object[] objArray4 = new object[0 + 4];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) flexLayout;
        objArray4[2] = (object) stackLayout2;
        objArray4[3] = (object) timetablePage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate28.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate28.root = timetablePage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func1 = new Func<object>(xamlCdataTemplate28.LoadDataTemplate);
        ((IDataTemplate) dataTemplate3).LoadTemplate = func1;
        ((BindableObject) flexLayout).SetValue(BindableLayout.ItemTemplateProperty, (object) dataTemplate1);
        ((Layout<View>) stackLayout2).Children.Add((View) flexLayout);
        ((BindableObject) scrollView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        bindingExtension3.Path = "sessions";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout1).SetBinding(BindableLayout.ItemsSourceProperty, bindingBase3);
        ((BindableObject) stackLayout1).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 0);
        ((BindableObject) stackLayout1).SetValue(Layout.PaddingProperty, (object) new Thickness(0.0, 0.0, 0.0, 84.0));
        DataTemplate dataTemplate4 = dataTemplate2;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        TimetablePage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_29 xamlCdataTemplate29 = new TimetablePage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_29();
        object[] objArray5 = new object[0 + 5];
        objArray5[0] = (object) dataTemplate2;
        objArray5[1] = (object) stackLayout1;
        objArray5[2] = (object) scrollView;
        objArray5[3] = (object) stackLayout2;
        objArray5[4] = (object) timetablePage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate29.parentValues = objArray5;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate29.root = timetablePage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func2 = new Func<object>(xamlCdataTemplate29.LoadDataTemplate);
        ((IDataTemplate) dataTemplate4).LoadTemplate = func2;
        ((BindableObject) stackLayout1).SetValue(BindableLayout.ItemTemplateProperty, (object) dataTemplate2);
        scrollView.Content = (View) stackLayout1;
        ((Layout<View>) stackLayout2).Children.Add((View) scrollView);
        ((BindableObject) timetablePage).SetValue(ContentPage.ContentProperty, (object) stackLayout2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<TimetablePage>(this, typeof (TimetablePage));
      this.daySelection = NameScopeExtensions.FindByName<FlexLayout>((Element) this, "daySelection");
    }
  }
}
