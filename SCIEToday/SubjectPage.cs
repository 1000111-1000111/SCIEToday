// Decompiled with JetBrains decompiler
// Type: SCIEToday.SubjectPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using PanCardView;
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
  [XamlFilePath("SubjectPage.xaml")]
  public class SubjectPage : ContentPage
  {
    private SubjectPageViewModel viewmodel;
    private DateTime lastRefreshed = DateTime.Now;
    private double chartHeight = 128.0;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private ScrollView scroll;

    public SubjectPage(string _className, double height)
    {
      this.chartHeight = height / 4.0;
      if (this.chartHeight > 380.0)
        this.chartHeight = 380.0;
      else if (this.chartHeight < 150.0)
        this.chartHeight = 150.0;
      this.InitializeComponent();
      this.viewmodel = new SubjectPageViewModel(_className, this.chartHeight);
      ((BindableObject) this).BindingContext = (object) this.viewmodel;
      this.scroll.ScrollToAsync(((VisualElement) this.scroll).X, -64.0, false);
      this.scroll.ScrollToAsync(((VisualElement) this.scroll).X, 0.0, false);
    }

    protected virtual void OnAppearing()
    {
      ((Page) this).OnAppearing();
      if ((DateTime.Now - this.lastRefreshed).TotalSeconds <= 30.0)
        return;
      this.lastRefreshed = DateTime.Now;
      CMS.GetAssessments();
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (SubjectPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "SubjectPage.xaml",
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
        BindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new BindingExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 14);
        StaticResourceExtension resourceExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 10, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 10, 14);
        AppThemeBindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new AppThemeBindingExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 10, 14);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 61);
        BindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new BindingExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 15, 17);
        BindingExtension bindingExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension5 = new BindingExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 15, 48);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 26);
        CarouselView carouselView;
        VisualDiagnostics.RegisterSourceInfo((object) (carouselView = new CarouselView()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 18);
        BindingExtension bindingExtension6;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension6 = new BindingExtension()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 30);
        DataTemplate dataTemplate2;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate2 = new DataTemplate()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 36, 26);
        StackLayout stackLayout1;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout1 = new StackLayout()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 18);
        BoxView boxView;
        VisualDiagnostics.RegisterSourceInfo((object) (boxView = new BoxView()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 92, 18);
        StackLayout stackLayout2;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout2 = new StackLayout()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 14);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 10);
        SubjectPage subjectPage;
        VisualDiagnostics.RegisterSourceInfo((object) (subjectPage = this), new Uri("SubjectPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) subjectPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) subjectPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("scroll", (object) scrollView);
        if (((Element) scrollView).StyleId == null)
          ((Element) scrollView).StyleId = "scroll";
        this.scroll = scrollView;
        bindingExtension1.Path = "subjectName";
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension1).ProvideValue((IServiceProvider) null);
        ((BindableObject) subjectPage).SetBinding(Page.TitleProperty, bindingBase1);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension2;
        objArray1[1] = (object) subjectPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver1.Add("control", "clr-namespace:ProgressRingControl.Forms.Plugin;assembly=ProgressRing.Forms.Plugin");
        namespaceResolver1.Add("forms", "clr-namespace:Microcharts.Forms;assembly=Microcharts.Forms");
        namespaceResolver1.Add("cardView", "clr-namespace:PanCardView;assembly=PanCardView");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (SubjectPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(10, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension2.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension2;
        objArray2[1] = (object) subjectPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver2.Add("control", "clr-namespace:ProgressRingControl.Forms.Plugin;assembly=ProgressRing.Forms.Plugin");
        namespaceResolver2.Add("forms", "clr-namespace:Microcharts.Forms;assembly=Microcharts.Forms");
        namespaceResolver2.Add("cardView", "clr-namespace:PanCardView;assembly=PanCardView");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (SubjectPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(10, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension2.Dark = obj4;
        AppThemeBindingExtension bindingExtension7 = bindingExtension2;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) subjectPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver3.Add("control", "clr-namespace:ProgressRingControl.Forms.Plugin;assembly=ProgressRing.Forms.Plugin");
        namespaceResolver3.Add("forms", "clr-namespace:Microcharts.Forms;assembly=Microcharts.Forms");
        namespaceResolver3.Add("cardView", "clr-namespace:PanCardView;assembly=PanCardView");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (SubjectPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(10, 14)));
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension7).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) subjectPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase2);
        ((BindableObject) carouselView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 0.0, 0.0, 12.0));
        bindingExtension3.Path = "scoreVisible";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) carouselView).SetBinding(VisualElement.IsVisibleProperty, bindingBase3);
        bindingExtension4.Path = "charts";
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) null);
        ((BindableObject) carouselView).SetBinding(CardsView.ItemsSourceProperty, bindingBase4);
        bindingExtension5.Path = "chartHeight";
        BindingBase bindingBase5 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) null);
        ((BindableObject) carouselView).SetBinding(VisualElement.HeightRequestProperty, bindingBase5);
        DataTemplate dataTemplate3 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        SubjectPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_24 xamlCdataTemplate24 = new SubjectPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_24();
        object[] objArray4 = new object[0 + 5];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) carouselView;
        objArray4[2] = (object) stackLayout2;
        objArray4[3] = (object) scrollView;
        objArray4[4] = (object) subjectPage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate24.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate24.root = subjectPage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func1 = new Func<object>(xamlCdataTemplate24.LoadDataTemplate);
        ((IDataTemplate) dataTemplate3).LoadTemplate = func1;
        ((BindableObject) carouselView).SetValue(CardsView.ItemTemplateProperty, (object) dataTemplate1);
        ((Layout<View>) stackLayout2).Children.Add((View) carouselView);
        bindingExtension6.Path = "tests";
        BindingBase bindingBase6 = ((IMarkupExtension<BindingBase>) bindingExtension6).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout1).SetBinding(BindableLayout.ItemsSourceProperty, bindingBase6);
        ((BindableObject) stackLayout1).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 0);
        DataTemplate dataTemplate4 = dataTemplate2;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        SubjectPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_25 xamlCdataTemplate25 = new SubjectPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_25();
        object[] objArray5 = new object[0 + 5];
        objArray5[0] = (object) dataTemplate2;
        objArray5[1] = (object) stackLayout1;
        objArray5[2] = (object) stackLayout2;
        objArray5[3] = (object) scrollView;
        objArray5[4] = (object) subjectPage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate25.parentValues = objArray5;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate25.root = subjectPage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func2 = new Func<object>(xamlCdataTemplate25.LoadDataTemplate);
        ((IDataTemplate) dataTemplate4).LoadTemplate = func2;
        ((BindableObject) stackLayout1).SetValue(BindableLayout.ItemTemplateProperty, (object) dataTemplate2);
        ((Layout<View>) stackLayout2).Children.Add((View) stackLayout1);
        ((BindableObject) boxView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 0.0, 0.0));
        ((BindableObject) boxView).SetValue(VisualElement.OpacityProperty, (object) 0.0);
        ((BindableObject) boxView).SetValue(VisualElement.HeightRequestProperty, (object) 100.0);
        ((Layout<View>) stackLayout2).Children.Add((View) boxView);
        scrollView.Content = (View) stackLayout2;
        ((BindableObject) subjectPage).SetValue(ContentPage.ContentProperty, (object) scrollView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<SubjectPage>(this, typeof (SubjectPage));
      this.scroll = NameScopeExtensions.FindByName<ScrollView>((Element) this, "scroll");
    }
  }
}
