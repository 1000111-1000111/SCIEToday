// Decompiled with JetBrains decompiler
// Type: SCIEToday.ReportPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Lottie.Forms;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using Xamarin.CommunityToolkit.UI.Views;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("ReportPage.xaml")]
  public class ReportPage : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private CollectionView collectionView;

    public ReportPage(string href, string title)
    {
      this.InitializeComponent();
      ((BindableObject) this).BindingContext = (object) new ReportPageViewModel(href);
      ((Page) this).Title = title;
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (ReportPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "ReportPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 5, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 5, 14);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 5, 14);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 15);
        AnimationView animationView;
        VisualDiagnostics.RegisterSourceInfo((object) (animationView = new AnimationView()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 18);
        StateView stateView1;
        VisualDiagnostics.RegisterSourceInfo((object) (stateView1 = new StateView()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 18);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 37);
        BindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new BindingExtension()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 29, 35);
        Image image;
        VisualDiagnostics.RegisterSourceInfo((object) (image = new Image()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 42);
        Label label;
        VisualDiagnostics.RegisterSourceInfo((object) (label = new Label()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 42);
        StackLayout stackLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout = new StackLayout()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 30, 36);
        Grid grid1;
        VisualDiagnostics.RegisterSourceInfo((object) (grid1 = new Grid()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 29, 30);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 38, 30);
        BoxView boxView;
        VisualDiagnostics.RegisterSourceInfo((object) (boxView = new BoxView()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 96, 30);
        CollectionView collectionView;
        VisualDiagnostics.RegisterSourceInfo((object) (collectionView = new CollectionView()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 22);
        StateView stateView2;
        VisualDiagnostics.RegisterSourceInfo((object) (stateView2 = new StateView()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 23, 18);
        BindingExtension bindingExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension5 = new BindingExtension()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 101, 96);
        WebView webView;
        VisualDiagnostics.RegisterSourceInfo((object) (webView = new WebView()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 101, 22);
        StateView stateView3;
        VisualDiagnostics.RegisterSourceInfo((object) (stateView3 = new StateView()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 100, 18);
        Grid grid2;
        VisualDiagnostics.RegisterSourceInfo((object) (grid2 = new Grid()), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 10);
        ReportPage reportPage;
        VisualDiagnostics.RegisterSourceInfo((object) (reportPage = this), new Uri("ReportPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) reportPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) reportPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("collectionView", (object) collectionView);
        if (((Element) collectionView).StyleId == null)
          ((Element) collectionView).StyleId = "collectionView";
        this.collectionView = collectionView;
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) reportPage;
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
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (ReportPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(5, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) reportPage;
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
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (ReportPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(5, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension6 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) reportPage;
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
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (ReportPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(5, 14)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension6).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) reportPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) reportPage).SetValue(Page.TitleProperty, (object) "Report");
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
        bindingExtension3.Path = "reports";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) collectionView).SetBinding(ItemsView.ItemsSourceProperty, bindingBase3);
        ((BindableObject) collectionView).SetValue(ItemsView.ItemsUpdatingScrollModeProperty, (object) (ItemsUpdatingScrollMode) 0);
        ((BindableObject) collectionView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 0.0, 0.0, 0.0));
        bindingExtension4.Path = "currentState";
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) null);
        ((BindableObject) grid1).SetBinding(StateLayout.CurrentStateProperty, bindingBase4);
        ((BindableObject) stackLayout).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.CenterAndExpand);
        ((BindableObject) stackLayout).SetValue(StackLayout.SpacingProperty, (object) 12.0);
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
        ReportPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_22 xamlCdataTemplate22 = new ReportPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_22();
        object[] objArray4 = new object[0 + 5];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) collectionView;
        objArray4[2] = (object) stateView2;
        objArray4[3] = (object) grid2;
        objArray4[4] = (object) reportPage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate22.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate22.root = reportPage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate22.LoadDataTemplate);
        ((IDataTemplate) dataTemplate2).LoadTemplate = func;
        ((BindableObject) collectionView).SetValue(ItemsView.ItemTemplateProperty, (object) dataTemplate1);
        ((BindableObject) boxView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 0.0, 0.0));
        ((BindableObject) boxView).SetValue(VisualElement.OpacityProperty, (object) 0.0);
        ((BindableObject) boxView).SetValue(VisualElement.HeightRequestProperty, (object) 100.0);
        ((BindableObject) collectionView).SetValue(StructuredItemsView.FooterProperty, (object) boxView);
        ((BindableObject) stateView2).SetValue(ContentView.ContentProperty, (object) collectionView);
        ((ICollection<StateView>) ((BindableObject) grid2).GetValue(StateLayout.StateViewsProperty)).Add(stateView2);
        ((BindableObject) stateView3).SetValue(StateView.StateKeyProperty, (object) (LayoutState) 3);
        ((BindableObject) stateView3).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) stateView3).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        bindingExtension5.Path = "webSource";
        BindingBase bindingBase5 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) null);
        ((BindableObject) webView).SetBinding(WebView.SourceProperty, bindingBase5);
        ((BindableObject) stateView3).SetValue(ContentView.ContentProperty, (object) webView);
        ((ICollection<StateView>) ((BindableObject) grid2).GetValue(StateLayout.StateViewsProperty)).Add(stateView3);
        ((BindableObject) reportPage).SetValue(ContentPage.ContentProperty, (object) grid2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<ReportPage>(this, typeof (ReportPage));
      this.collectionView = NameScopeExtensions.FindByName<CollectionView>((Element) this, "collectionView");
    }
  }
}
