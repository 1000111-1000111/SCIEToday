// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.EmptyTheme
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
  [XamlFilePath("Themes/EmptyTheme.xaml")]
  public class EmptyTheme : ResourceDictionary
  {
    public EmptyTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (EmptyTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/EmptyTheme.xaml",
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
        Color color1 = new Color(0.800000011920929, 0.800000011920929, 0.800000011920929, 1.0);
        Color color2 = new Color(0.20000000298023224, 0.20000000298023224, 0.20000000298023224, 1.0);
        EmptyTheme emptyTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (emptyTheme = this), new Uri("Themes/EmptyTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope = new NameScope();
        emptyTheme.Add("PrimaryAccent", (object) color1);
        emptyTheme.Add("SecondaryAccent", (object) color2);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<EmptyTheme>(this, typeof (EmptyTheme));
    }
  }
}
