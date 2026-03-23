// Decompiled with JetBrains decompiler
// Type: SCIEToday.SyncTrelloAuthorizationPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("SyncTrelloAuthorizationPage.xaml")]
  public class SyncTrelloAuthorizationPage : ContentPage
  {
    private SyncTrelloPageViewModel vm;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private WebView webview;

    public SyncTrelloAuthorizationPage(SyncTrelloPageViewModel viewmodel)
    {
      this.InitializeComponent();
      this.webview.Source = WebViewSource.op_Implicit("https://trello.com/1/authorize?expiration=never&scope=read,write&response_type=fragment&name=SCIE%20Today&key=ad4b7ce2e7ea50f794f5d4a078802d64&callback_method=fragment&return_url=https://scie.today/e");
      this.webview.Navigating += new EventHandler<WebNavigatingEventArgs>(this.OnNavigation);
      this.vm = viewmodel;
    }

    private void OnNavigation(object sender, WebNavigatingEventArgs e)
    {
      if (!((WebNavigationEventArgs) e).Url.Contains("https://scie.today/e#"))
        return;
      this.vm.Authorize(((WebNavigationEventArgs) e).Url.Remove(0, 27));
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (SyncTrelloAuthorizationPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "SyncTrelloAuthorizationPage.xaml",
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
        WebView webView;
        VisualDiagnostics.RegisterSourceInfo((object) (webView = new WebView()), new Uri("SyncTrelloAuthorizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 10);
        SyncTrelloAuthorizationPage authorizationPage;
        VisualDiagnostics.RegisterSourceInfo((object) (authorizationPage = this), new Uri("SyncTrelloAuthorizationPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) authorizationPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) authorizationPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("webview", (object) webView);
        if (((Element) webView).StyleId == null)
          ((Element) webView).StyleId = "webview";
        this.webview = webView;
        ((BindableObject) authorizationPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        ((BindableObject) webView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 24.0, 0.0, 0.0));
        ((BindableObject) authorizationPage).SetValue(ContentPage.ContentProperty, (object) webView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<SyncTrelloAuthorizationPage>(this, typeof (SyncTrelloAuthorizationPage));
      this.webview = NameScopeExtensions.FindByName<WebView>((Element) this, "webview");
    }
  }
}
