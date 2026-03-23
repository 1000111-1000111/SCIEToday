// Decompiled with JetBrains decompiler
// Type: SCIEToday.App
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using OneSignalSDK.Xamarin;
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
  [XamlFilePath("App.xaml")]
  public class App : Application
  {
    public static IReviewPrompt ReviewPrompt { get; private set; }

    public static void Init(IReviewPrompt reviewPromptImpl) => App.ReviewPrompt = reviewPromptImpl;

    public App()
    {
      Filewrite.Init();
      this.InitializeComponent();
      this.MainPage = (Page) new MainPageDetail();
      ((BindableObject) this).BindingContext = (object) new AppViewModel();
      OneSignal.Default.Initialize("4a9eda29-9e73-495d-b8cf-dfac64bcb66d");
      OneSignal.Default.PromptForPushNotificationsWithUserResponse();
    }

    protected virtual void OnStart()
    {
      Microsoft.AppCenter.AppCenter.Start("ios=08266efa-1467-409f-aa67-fdf786916435;android=e998761e-0759-46e6-a1fa-405407b150e7;", new Type[2]
      {
        typeof (Microsoft.AppCenter.Analytics.Analytics),
        typeof (Microsoft.AppCenter.Crashes.Crashes)
      });
    }

    protected virtual void OnSleep()
    {
    }

    protected virtual void OnResume() => MainProgram.AppAppear();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (App).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "App.xaml",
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
        ResourceDictionary resourceDictionary1;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceDictionary1 = new ResourceDictionary()), new Uri("App.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 18);
        ResourceDictionary resourceDictionary2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceDictionary2 = new ResourceDictionary()), new Uri("App.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 18);
        ResourceDictionary resourceDictionary3;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceDictionary3 = new ResourceDictionary()), new Uri("App.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 6, 10);
        App app;
        VisualDiagnostics.RegisterSourceInfo((object) (app = this), new Uri("App.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) app) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) app, (INameScope) nameScope);
        app.Resources = resourceDictionary3;
        ResourceDictionary resourceDictionary4 = resourceDictionary1;
        Uri uri1;
        resourceDictionary1.SetAndLoadSource(uri1 = new Uri("Themes/DefaultTheme.xaml;assembly=SCIEToday", UriKind.RelativeOrAbsolute), "Themes/DefaultTheme.xaml", typeof (App).GetTypeInfo().Assembly, (IXmlLineInfo) new XmlLineInfo(8, 37));
        Uri uri2 = uri1;
        resourceDictionary4.Source = uri2;
        resourceDictionary3.MergedDictionaries.Add(resourceDictionary1);
        ResourceDictionary resourceDictionary5 = resourceDictionary2;
        Uri uri3;
        resourceDictionary2.SetAndLoadSource(uri3 = new Uri("Themes/EmptyTheme.xaml;assembly=SCIEToday", UriKind.RelativeOrAbsolute), "Themes/EmptyTheme.xaml", typeof (App).GetTypeInfo().Assembly, (IXmlLineInfo) new XmlLineInfo(9, 37));
        Uri uri4 = uri3;
        resourceDictionary5.Source = uri4;
        resourceDictionary3.MergedDictionaries.Add(resourceDictionary2);
        app.Resources = resourceDictionary3;
      }
    }

    private void __InitComponentRuntime() => Extensions.LoadFromXaml<App>(this, typeof (App));
  }
}
