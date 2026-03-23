// Decompiled with JetBrains decompiler
// Type: SCIEToday.WebCmsPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("WebCmsPage.xaml")]
  public class WebCmsPage : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private WebView Web;

    public WebCmsPage()
    {
      this.InitializeComponent();
      this.Initialize();
    }

    public async void Initialize()
    {
      WebCmsPage webCmsPage = this;
      webCmsPage.Web.Navigated += new EventHandler<WebNavigatedEventArgs>(webCmsPage.OnWebViewNavigated);
      WebView webView = webCmsPage.Web;
      webView.Cookies = await Filewrite.LoadHTTPClient();
      webView = (WebView) null;
      webCmsPage.Web.Source = WebViewSource.op_Implicit("https://www.alevel.com.cn/user/s" + MainProgram.Profile.Number + "/");
    }

    private async void OnWebViewNavigated(object sender, WebNavigatedEventArgs e)
    {
      List<Task> tasks;
      if (((WebNavigationEventArgs) e).Url == "https://www.alevel.com.cn/login/")
      {
        int num = await MainProgram.ReconfirmLogin() ? 1 : 0;
        WebView webView = this.Web;
        webView.Cookies = await Filewrite.LoadHTTPClient();
        webView = (WebView) null;
        this.Web.Source = WebViewSource.op_Implicit("https://www.alevel.com.cn/user/s" + MainProgram.Profile.Number + "/");
        tasks = (List<Task>) null;
      }
      else if (await Filewrite.loadDataByKey("capabilities", "false") != "true")
      {
        tasks = (List<Task>) null;
      }
      else
      {
        tasks = new List<Task>();
        if (await Filewrite.loadDataByKey("WebCmsModifyDay", "null") == "true")
          tasks.Add((Task) this.Web.EvaluateJavaScriptAsync("const regex = new RegExp('(?:Boarding Student).{17}', 'g'); $(\"body\").html(String($('body').html()).replaceAll(regex, 'Day Student'));"));
        string str1 = await Filewrite.loadDataByKey("WebCmsModifyGrade", "null");
        if (str1 != "null")
        {
          tasks.Add((Task) this.Web.EvaluateJavaScriptAsync("$(\"body\").html(String($('body').html()).replaceAll('" + MainProgram.Profile.Class.Split('.', StringSplitOptions.None)[0] + "', '" + str1 + "'));"));
          DateTime dateTime = DateTime.Now;
          dateTime = dateTime.AddYears(1);
          int year = dateTime.Year;
          switch (str1)
          {
            case "G1":
              dateTime = DateTime.Now;
              dateTime = dateTime.AddYears(4);
              year = dateTime.Year;
              break;
            case "G2":
              dateTime = DateTime.Now;
              dateTime = dateTime.AddYears(3);
              year = dateTime.Year;
              break;
            case "A1":
              dateTime = DateTime.Now;
              dateTime = dateTime.AddYears(2);
              year = dateTime.Year;
              break;
          }
          tasks.Add((Task) this.Web.EvaluateJavaScriptAsync("$(\"body\").html(String($('body').html()).replaceAll('" + MainProgram.Profile.Graduation + "', '" + year.ToString() + "'));"));
        }
        string str2 = await Filewrite.loadDataByKey("WebCmsModifySid", "null");
        if (str2 != "null")
          tasks.Add((Task) this.Web.EvaluateJavaScriptAsync("$(\"body\").html(String($('body').html()).replaceAll('" + MainProgram.Profile.Number + "', '" + str2 + "'));"));
        await Task.WhenAll((IEnumerable<Task>) tasks);
        tasks = (List<Task>) null;
      }
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (WebCmsPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "WebCmsPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (webView = new WebView()), new Uri("WebCmsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 10);
        WebCmsPage webCmsPage;
        VisualDiagnostics.RegisterSourceInfo((object) (webCmsPage = this), new Uri("WebCmsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) webCmsPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) webCmsPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("Web", (object) webView);
        if (((Element) webView).StyleId == null)
          ((Element) webView).StyleId = "Web";
        this.Web = webView;
        ((BindableObject) webCmsPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        ((BindableObject) webCmsPage).SetValue(NavigationPage.PrefersLargeTitlesProperty, (object) false);
        ((BindableObject) webCmsPage).SetValue(Page.TitleProperty, (object) "CMS");
        ((BindableObject) webView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 0.0, 0.0, 120.0));
        ((BindableObject) webView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(WebView.EnableZoomControlsProperty, (object) true);
        ((BindableObject) webCmsPage).SetValue(ContentPage.ContentProperty, (object) webView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<WebCmsPage>(this, typeof (WebCmsPage));
      this.Web = NameScopeExtensions.FindByName<WebView>((Element) this, "Web");
    }
  }
}
