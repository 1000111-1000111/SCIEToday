// Decompiled with JetBrains decompiler
// Type: SCIEToday.WebEventsPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable enable
namespace SCIEToday
{
  [XamlFilePath("WebEventsPage.xaml")]
  public class WebEventsPage : ContentPage
  {
    private 
    #nullable disable
    string url;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private CustomHeaderWebView Web;

    public WebEventsPage(string _url)
    {
      this.url = _url;
      this.InitializeComponent();
      this.Initialize();
    }

    public async void Initialize()
    {
      WebEventsPage webEventsPage = this;
      webEventsPage.Web.Navigated += new EventHandler<WebNavigatedEventArgs>(webEventsPage.OnWebViewNavigated);
      if (Preferences.Get("token", "").Length != 40)
      {
        int num = await MainProgram.ReconfirmLogin(true) ? 1 : 0;
      }
      webEventsPage.Web.Source = WebViewSource.op_Implicit(webEventsPage.url);
    }

    private async void OnWebViewNavigated(object sender, WebNavigatedEventArgs e)
    {
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (WebEventsPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "WebEventsPage.xaml",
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
        CustomHeaderWebView customHeaderWebView;
        VisualDiagnostics.RegisterSourceInfo((object) (customHeaderWebView = new CustomHeaderWebView()), new Uri("WebEventsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 10);
        WebEventsPage webEventsPage;
        VisualDiagnostics.RegisterSourceInfo((object) (webEventsPage = this), new Uri("WebEventsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) webEventsPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) webEventsPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("Web", (object) customHeaderWebView);
        if (((Element) customHeaderWebView).StyleId == null)
          ((Element) customHeaderWebView).StyleId = "Web";
        this.Web = customHeaderWebView;
        ((BindableObject) webEventsPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        ((BindableObject) customHeaderWebView).SetValue(View.MarginProperty, (object) new Thickness(0.0));
        ((BindableObject) customHeaderWebView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) customHeaderWebView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webEventsPage).SetValue(ContentPage.ContentProperty, (object) customHeaderWebView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<WebEventsPage>(this, typeof (WebEventsPage));
      this.Web = NameScopeExtensions.FindByName<CustomHeaderWebView>((Element) this, "Web");
    }
  }
}
