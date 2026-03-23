// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.MetalTheme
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
  [XamlFilePath("Themes/MetalTheme.xaml")]
  public class MetalTheme : ResourceDictionary
  {
    public MetalTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (MetalTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/MetalTheme.xaml",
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
        Color color1 = new Color(0.92156863212585449, 0.74117648601531982, 0.015686275437474251, 1.0);
        Color color2 = new Color(1.0, 0.54117649793624878, 0.0, 1.0);
        MetalTheme metalTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (metalTheme = this), new Uri("Themes/MetalTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope = new NameScope();
        metalTheme.Add("PrimaryAccent", (object) color1);
        metalTheme.Add("SecondaryAccent", (object) color2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<MetalTheme>(this, typeof (MetalTheme));
    }
  }
}
