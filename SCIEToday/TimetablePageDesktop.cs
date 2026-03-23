// Decompiled with JetBrains decompiler
// Type: SCIEToday.TimetablePageDesktop
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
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
  [XamlFilePath("TimetablePageDesktop.xaml")]
  public class TimetablePageDesktop : ContentPage
  {
    public TimetablePageDesktop()
    {
      this.InitializeComponent();
      MainProgram.timetablePage = (TimetablePageBaseViewModel) new TimetablePageDesktopViewModel();
      ((BindableObject) this).BindingContext = (object) new TimetablePageDesktopViewModel();
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (TimetablePageDesktop).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "TimetablePageDesktop.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 5);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 30);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 26);
        StackLayout stackLayout1;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout1 = new StackLayout()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 18);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 37, 34);
        DataTemplate dataTemplate2;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate2 = new DataTemplate()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 41, 30);
        StackLayout stackLayout2;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout2 = new StackLayout()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 37, 22);
        ScrollView scrollView1;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView1 = new ScrollView()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 36, 18);
        StackLayout stackLayout3;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout3 = new StackLayout()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 14);
        ScrollView scrollView2;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView2 = new ScrollView()), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 10);
        TimetablePageDesktop timetablePageDesktop;
        VisualDiagnostics.RegisterSourceInfo((object) (timetablePageDesktop = this), new Uri("TimetablePageDesktop.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) timetablePageDesktop) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) timetablePageDesktop, (INameScope) nameScope);
        ((BindableObject) timetablePageDesktop).SetValue(Page.UseSafeAreaProperty, (object) true);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) timetablePageDesktop;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver1.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (TimetablePageDesktop).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(9, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) timetablePageDesktop;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver2.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (TimetablePageDesktop).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(9, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension4 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) timetablePageDesktop;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver3.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (TimetablePageDesktop).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(9, 5)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) timetablePageDesktop).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) scrollView2).SetValue(ScrollView.OrientationProperty, (object) (ScrollOrientation) 1);
        ((BindableObject) scrollView2).SetValue(ScrollView.HorizontalScrollBarVisibilityProperty, (object) (ScrollBarVisibility) 2);
        ((BindableObject) stackLayout3).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 0);
        ((BindableObject) stackLayout3).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        bindingExtension2.Path = "days";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout1).SetBinding(BindableLayout.ItemsSourceProperty, bindingBase2);
        ((BindableObject) stackLayout1).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.Center);
        ((BindableObject) stackLayout1).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 1);
        ((BindableObject) stackLayout1).SetValue(View.MarginProperty, (object) new Thickness(24.0, 0.0, 24.0, 0.0));
        DataTemplate dataTemplate3 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        TimetablePageDesktop.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_30 xamlCdataTemplate30 = new TimetablePageDesktop.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_30();
        object[] objArray4 = new object[0 + 5];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) stackLayout1;
        objArray4[2] = (object) stackLayout3;
        objArray4[3] = (object) scrollView2;
        objArray4[4] = (object) timetablePageDesktop;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate30.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate30.root = timetablePageDesktop;
        // ISSUE: reference to a compiler-generated method
        Func<object> func1 = new Func<object>(xamlCdataTemplate30.LoadDataTemplate);
        ((IDataTemplate) dataTemplate3).LoadTemplate = func1;
        ((BindableObject) stackLayout1).SetValue(BindableLayout.ItemTemplateProperty, (object) dataTemplate1);
        ((Layout<View>) stackLayout3).Children.Add((View) stackLayout1);
        ((BindableObject) scrollView1).SetValue(ScrollView.OrientationProperty, (object) (ScrollOrientation) 0);
        ((BindableObject) scrollView1).SetValue(ScrollView.VerticalScrollBarVisibilityProperty, (object) (ScrollBarVisibility) 2);
        ((BindableObject) scrollView1).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.Center);
        bindingExtension3.Path = "timetable";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout2).SetBinding(BindableLayout.ItemsSourceProperty, bindingBase3);
        ((BindableObject) stackLayout2).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 1);
        ((BindableObject) stackLayout2).SetValue(Layout.PaddingProperty, (object) new Thickness(24.0));
        DataTemplate dataTemplate4 = dataTemplate2;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        TimetablePageDesktop.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_31 xamlCdataTemplate31 = new TimetablePageDesktop.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_31();
        object[] objArray5 = new object[0 + 6];
        objArray5[0] = (object) dataTemplate2;
        objArray5[1] = (object) stackLayout2;
        objArray5[2] = (object) scrollView1;
        objArray5[3] = (object) stackLayout3;
        objArray5[4] = (object) scrollView2;
        objArray5[5] = (object) timetablePageDesktop;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate31.parentValues = objArray5;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate31.root = timetablePageDesktop;
        // ISSUE: reference to a compiler-generated method
        Func<object> func2 = new Func<object>(xamlCdataTemplate31.LoadDataTemplate);
        ((IDataTemplate) dataTemplate4).LoadTemplate = func2;
        ((BindableObject) stackLayout2).SetValue(BindableLayout.ItemTemplateProperty, (object) dataTemplate2);
        scrollView1.Content = (View) stackLayout2;
        ((Layout<View>) stackLayout3).Children.Add((View) scrollView1);
        scrollView2.Content = (View) stackLayout3;
        ((BindableObject) timetablePageDesktop).SetValue(ContentPage.ContentProperty, (object) scrollView2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<TimetablePageDesktop>(this, typeof (TimetablePageDesktop));
    }
  }
}
