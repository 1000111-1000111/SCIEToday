// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.CyanTheme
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
  [XamlFilePath("Themes/CyanTheme.xaml")]
  public class CyanTheme : ResourceDictionary
  {
    public CyanTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (CyanTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/CyanTheme.xaml",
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
        Color color1 = new Color(0.043137256056070328, 0.67058825492858887, 0.83921569585800171, 1.0);
        Color color2 = new Color(0.43921568989753723, 0.86274510622024536, 0.87843137979507446, 1.0);
        CyanTheme cyanTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (cyanTheme = this), new Uri("Themes/CyanTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope = new NameScope();
        cyanTheme.Add("PrimaryAccent", (object) color1);
        cyanTheme.Add("SecondaryAccent", (object) color2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<CyanTheme>(this, typeof (CyanTheme));
    }
  }
}
