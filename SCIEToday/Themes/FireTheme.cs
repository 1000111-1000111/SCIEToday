// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.FireTheme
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
  [XamlFilePath("Themes/FireTheme.xaml")]
  public class FireTheme : ResourceDictionary
  {
    public FireTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (FireTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/FireTheme.xaml",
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
        Color color1 = new Color(1.0, 0.16862745583057404, 0.18039216101169586, 1.0);
        Color color2 = new Color(1.0, 0.53333336114883423, 0.43921568989753723, 1.0);
        FireTheme fireTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (fireTheme = this), new Uri("Themes/FireTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope = new NameScope();
        fireTheme.Add("PrimaryAccent", (object) color1);
        fireTheme.Add("SecondaryAccent", (object) color2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<FireTheme>(this, typeof (FireTheme));
    }
  }
}
