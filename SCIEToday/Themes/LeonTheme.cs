// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.LeonTheme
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
  [XamlFilePath("Themes/LeonTheme.xaml")]
  public class LeonTheme : ResourceDictionary
  {
    public LeonTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (LeonTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/LeonTheme.xaml",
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
        Color color1 = new Color(0.85098040103912354, 0.48627451062202454, 0.93725490570068359, 1.0);
        Color color2 = new Color(0.97254902124404907, 0.55686277151107788, 0.69803923368453979, 1.0);
        LeonTheme leonTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (leonTheme = this), new Uri("Themes/LeonTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope = new NameScope();
        leonTheme.Add("PrimaryAccent", (object) color1);
        leonTheme.Add("SecondaryAccent", (object) color2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<LeonTheme>(this, typeof (LeonTheme));
    }
  }
}
