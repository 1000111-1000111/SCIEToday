// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.WaterTheme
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
  [XamlFilePath("Themes/WaterTheme.xaml")]
  public class WaterTheme : ResourceDictionary
  {
    public WaterTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (WaterTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/WaterTheme.xaml",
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
        Color color1 = new Color(0.039215687662363052, 0.529411792755127, 1.0, 1.0);
        Color color2 = new Color(0.239215686917305, 0.76862746477127075, 0.96470588445663452, 1.0);
        WaterTheme waterTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (waterTheme = this), new Uri("Themes/WaterTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope = new NameScope();
        waterTheme.Add("PrimaryAccent", (object) color1);
        waterTheme.Add("SecondaryAccent", (object) color2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<WaterTheme>(this, typeof (WaterTheme));
    }
  }
}
