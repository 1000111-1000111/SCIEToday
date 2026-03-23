// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.WoodTheme
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday.Themes
{
  [XamlFilePath("Themes/WoodTheme.xaml")]
  public class WoodTheme : ResourceDictionary
  {
    public WoodTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (WoodTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/WoodTheme.xaml",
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
        Color color = new Color(0.20392157137393951, 0.7803921699523926, 0.3490196168422699, 1.0);
        Color color2 = new Color(0.5607843399047852, 0.9411764740943909, 0.3764705955982208, 1.0);
        WoodTheme woodTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (woodTheme = this), new Uri("Themes/WoodTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope = new NameScope();
        woodTheme.Add("PrimaryAccent", (object) color1);
        woodTheme.Add("SecondaryAccent", (object) color2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<WoodTheme>(this, typeof (WoodTheme));
    }
  }
}
