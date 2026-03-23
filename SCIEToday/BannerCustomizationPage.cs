// Decompiled with JetBrains decompiler
// Type: SCIEToday.BannerCustomizationPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Lottie.Forms;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using Xamarin.CommunityToolkit.UI.Views;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable enable
namespace SCIEToday
{
  [XamlFilePath("BannerCustomizationPage.xaml")]
  public class BannerCustomizationPage : ContentPage
  {
    private 
    #nullable disable
    BannerCustomizationViewModel vm;

    public BannerCustomizationPage()
    {
      this.InitializeComponent();
      this.vm = new BannerCustomizationViewModel(this);
      ((BindableObject) this).BindingContext = (object) this.vm;
    }

    private async void SelectBanner(object sender, EventArgs e)
    {
      string bannerId = (string) ((TappedEventArgs) e).Parameter;
      await ThemeManager.SetBanner(this.vm.Banners.First<Banner>((Func<Banner, bool>) (x => x.id == bannerId)));
      this.vm.UpdateBanners();
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (BannerCustomizationPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "BannerCustomizationPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 5);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 15);
        AnimationView animationView;
        VisualDiagnostics.RegisterSourceInfo((object) (animationView = new AnimationView()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 20, 18);
        StateView stateView1;
        VisualDiagnostics.RegisterSourceInfo((object) (stateView1 = new StateView()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 18);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 38);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 38, 38);
        StackLayout stackLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout = new StackLayout()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 26);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 32, 22);
        StateView stateView2;
        VisualDiagnostics.RegisterSourceInfo((object) (stateView2 = new StateView()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 18);
        Grid grid;
        VisualDiagnostics.RegisterSourceInfo((object) (grid = new Grid()), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 10);
        BannerCustomizationPage customizationPage;
        VisualDiagnostics.RegisterSourceInfo((object) (customizationPage = this), new Uri("BannerCustomizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) customizationPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) customizationPage, (INameScope) nameScope);
        ((BindableObject) customizationPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        ((BindableObject) customizationPage).SetValue(Page.UseSafeAreaProperty, (object) true);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) customizationPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver1.Add("cardView", "clr-namespace:PanCardView;assembly=PanCardView");
        namespaceResolver1.Add("yummy", "clr-namespace:Xamarin.Forms.PancakeView;assembly=Xamarin.Forms.PancakeView");
        namespaceResolver1.Add("views", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver1.Add("forms", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (BannerCustomizationPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) customizationPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver2.Add("cardView", "clr-namespace:PanCardView;assembly=PanCardView");
        namespaceResolver2.Add("yummy", "clr-namespace:Xamarin.Forms.PancakeView;assembly=Xamarin.Forms.PancakeView");
        namespaceResolver2.Add("views", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver2.Add("forms", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (BannerCustomizationPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension4 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) customizationPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver3.Add("cardView", "clr-namespace:PanCardView;assembly=PanCardView");
        namespaceResolver3.Add("yummy", "clr-namespace:Xamarin.Forms.PancakeView;assembly=Xamarin.Forms.PancakeView");
        namespaceResolver3.Add("views", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver3.Add("forms", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (BannerCustomizationPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 5)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) customizationPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) customizationPage).SetValue(Page.TitleProperty, (object) "Banners");
        bindingExtension2.Path = "currentState";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) grid).SetBinding(StateLayout.CurrentStateProperty, bindingBase2);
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
        ((ICollection<StateView>) ((BindableObject) grid).GetValue(StateLayout.StateViewsProperty)).Add(stateView1);
        ((BindableObject) stateView2).SetValue(StateView.StateKeyProperty, (object) (LayoutState) 5);
        ((BindableObject) stateView2).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) scrollView).SetValue(Layout.PaddingProperty, (object) new Thickness(0.0, 0.0, 0.0, 128.0));
        bindingExtension3.Path = "Banners";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout).SetBinding(BindableLayout.ItemsSourceProperty, bindingBase3);
        ((BindableObject) stackLayout).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 0);
        ((BindableObject) stackLayout).SetValue(StackLayout.SpacingProperty, (object) 24.0);
        ((BindableObject) stackLayout).SetValue(View.MarginProperty, (object) new Thickness(12.0, 12.0, 12.0, 12.0));
        DataTemplate dataTemplate2 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        BannerCustomizationPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_4 xamlCdataTemplate4 = new BannerCustomizationPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_4();
        object[] objArray4 = new object[0 + 6];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) stackLayout;
        objArray4[2] = (object) scrollView;
        objArray4[3] = (object) stateView2;
        objArray4[4] = (object) grid;
        objArray4[5] = (object) customizationPage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate4.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate4.root = customizationPage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate4.LoadDataTemplate);
        ((IDataTemplate) dataTemplate2).LoadTemplate = func;
        ((BindableObject) stackLayout).SetValue(BindableLayout.ItemTemplateProperty, (object) dataTemplate1);
        scrollView.Content = (View) stackLayout;
        ((BindableObject) stateView2).SetValue(ContentView.ContentProperty, (object) scrollView);
        ((ICollection<StateView>) ((BindableObject) grid).GetValue(StateLayout.StateViewsProperty)).Add(stateView2);
        ((BindableObject) customizationPage).SetValue(ContentPage.ContentProperty, (object) grid);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<BannerCustomizationPage>(this, typeof (BannerCustomizationPage));
    }
  }
}
