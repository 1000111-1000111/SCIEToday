// Decompiled with JetBrains decompiler
// Type: SCIEToday.PrivacyPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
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
  [XamlFilePath("PrivacyPage.xaml")]
  public class PrivacyPage : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private WebView PrivacyWebView;

    public PrivacyPage()
    {
      this.InitializeComponent();
      this.Initialize();
    }

    public async void Initialize()
    {
      PrivacyPage privacyPage = this;
      WebView webView = privacyPage.PrivacyWebView;
      webView.Cookies = await Filewrite.LoadHTTPClient();
      webView = (WebView) null;
      privacyPage.PrivacyWebView.Source = WebViewSource.op_Implicit("https://sciedev.com/today/privacy");
      privacyPage.PrivacyWebView.Navigated += new EventHandler<WebNavigatedEventArgs>(privacyPage.OnWebViewNavigated);
    }

    private async void OnWebViewNavigated(object sender, WebNavigatedEventArgs e)
    {
      await Task.WhenAll((IEnumerable<Task>) new List<Task>()
      {
        (Task) this.PrivacyWebView.EvaluateJavaScriptAsync("$(\"header\").remove()"),
        (Task) this.PrivacyWebView.EvaluateJavaScriptAsync("$(\"footer\").remove()")
      });
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (PrivacyPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "PrivacyPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("PrivacyPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("PrivacyPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("PrivacyPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 5);
        WebView webView;
        VisualDiagnostics.RegisterSourceInfo((object) (webView = new WebView()), new Uri("PrivacyPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 10);
        PrivacyPage privacyPage;
        VisualDiagnostics.RegisterSourceInfo((object) (privacyPage = this), new Uri("PrivacyPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 3, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) privacyPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) privacyPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("PrivacyWebView", (object) webView);
        if (((Element) webView).StyleId == null)
          ((Element) webView).StyleId = "PrivacyWebView";
        this.PrivacyWebView = webView;
        ((BindableObject) privacyPage).SetValue(Page.TitleProperty, (object) "Privacy Policy");
        ((BindableObject) privacyPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) privacyPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver1.Add("android", "clr-namespace:Xamarin.Forms.PlatformConfiguration.AndroidSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (PrivacyPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(11, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) privacyPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver2.Add("android", "clr-namespace:Xamarin.Forms.PlatformConfiguration.AndroidSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (PrivacyPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(11, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension2 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) privacyPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        namespaceResolver3.Add("android", "clr-namespace:Xamarin.Forms.PlatformConfiguration.AndroidSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (PrivacyPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(11, 5)));
        BindingBase bindingBase = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) privacyPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase);
        ((BindableObject) webView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 0.0, 0.0, 120.0));
        ((BindableObject) webView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) privacyPage).SetValue(ContentPage.ContentProperty, (object) webView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<PrivacyPage>(this, typeof (PrivacyPage));
      this.PrivacyWebView = NameScopeExtensions.FindByName<WebView>((Element) this, "PrivacyWebView");
    }
  }
}
