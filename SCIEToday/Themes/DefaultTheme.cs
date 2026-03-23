// Decompiled with JetBrains decompiler
// Type: SCIEToday.Themes.DefaultTheme
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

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
namespace SCIEToday.Themes
{
  [XamlFilePath("Themes/DefaultTheme.xaml")]
  public class DefaultTheme : ResourceDictionary
  {
    public DefaultTheme() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (DefaultTheme).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Themes/DefaultTheme.xaml",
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
        Color color1 = new Color(0.0, 0.0, 0.0, 1.0);
        Color white1 = Color.White;
        Color color2 = new Color(0.94901961088180542, 0.94901961088180542, 0.9686274528503418, 1.0);
        Color color3 = new Color(0.94901961088180542, 0.94901961088180542, 0.9686274528503418, 1.0);
        Color white2 = Color.White;
        Color color4 = new Color(0.94901961088180542, 0.94901961088180542, 0.9686274528503418, 1.0);
        Color color5 = new Color(0.94901961088180542, 0.94901961088180542, 0.9686274528503418, 1.0);
        Color white3 = Color.White;
        Color color6 = new Color(0.0, 0.0, 0.0, 1.0);
        Color color7 = new Color(0.10980392247438431, 0.10980392247438431, 0.11764705926179886, 1.0);
        Color color8 = new Color(0.17254902422428131, 0.17254902422428131, 0.18039216101169586, 1.0);
        Color color9 = new Color(0.17254902422428131, 0.17254902422428131, 0.18039216101169586, 1.0);
        Color color10 = new Color(1.0, 0.16862745583057404, 0.18039216101169586, 1.0);
        Color color11 = new Color(0.9529411792755127, 0.364705890417099, 0.37254902720451355, 1.0);
        Color color12 = new Color(0.039215687662363052, 0.529411792755127, 1.0, 1.0);
        Color color13 = new Color(0.239215686917305, 0.76862746477127075, 0.96470588445663452, 1.0);
        Color color14 = new Color(0.20392157137393951, 0.78039216995239258, 0.3490196168422699, 1.0);
        Color color15 = new Color(0.56078433990478516, 0.94117647409439087, 0.37647059559822083, 1.0);
        Color color16 = new Color(1.0, 0.800000011920929, 0.0, 1.0);
        Color color17 = new Color(0.98039215803146362, 0.70588237047195435, 0.13725490868091583, 1.0);
        StaticResourceExtension resourceExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 46);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 46);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 46);
        Setter setter1;
        VisualDiagnostics.RegisterSourceInfo((object) (setter1 = new Setter()), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 9);
        AppThemeBindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new AppThemeBindingExtension()), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 40);
        Setter setter2;
        VisualDiagnostics.RegisterSourceInfo((object) (setter2 = new Setter()), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 9);
        Style style;
        VisualDiagnostics.RegisterSourceInfo((object) (style = new Style(typeof (NavigationPage))), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 32, 6);
        ControlTemplate controlTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (controlTemplate1 = new ControlTemplate()), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 38, 7);
        DefaultTheme defaultTheme;
        VisualDiagnostics.RegisterSourceInfo((object) (defaultTheme = this), new Uri("Themes/DefaultTheme.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 1, 3);
        NameScope nameScope1 = new NameScope();
        NameScope nameScope2 = new NameScope();
        NameScope nameScope3 = new NameScope();
        defaultTheme.Add("LightTitleColor", (object) color1);
        defaultTheme.Add("LightPrimaryColor", (object) white1);
        defaultTheme.Add("LightBaseColor", (object) color2);
        defaultTheme.Add("LightBackgroundColor", (object) color3);
        defaultTheme.Add("LightSecondaryBackgroundColor", (object) white2);
        defaultTheme.Add("PrimaryHouseColor", (object) color4);
        defaultTheme.Add("SecondaryHouseColor", (object) color5);
        defaultTheme.Add("DarkTitleColor", (object) white3);
        defaultTheme.Add("DarkPrimaryColor", (object) color6);
        defaultTheme.Add("DarkBaseColor", (object) color7);
        defaultTheme.Add("DarkBackgroundColor", (object) color8);
        defaultTheme.Add("DarkSecondaryBackgroundColor", (object) color9);
        defaultTheme.Add("HouseFirePrimary", (object) color10);
        defaultTheme.Add("HouseFireSecondary", (object) color11);
        defaultTheme.Add("HouseWaterPrimary", (object) color12);
        defaultTheme.Add("HouseWaterSecondary", (object) color13);
        defaultTheme.Add("HouseWoodPrimary", (object) color14);
        defaultTheme.Add("HouseWoodSecondary", (object) color15);
        defaultTheme.Add("HouseMetalPrimary", (object) color16);
        defaultTheme.Add("HouseMetalSecondary", (object) color17);
        setter1.Property = NavigationPage.BarBackgroundColorProperty;
        resourceExtension1.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        int num1;
        object[] objArray1;
        object[] objArray2 = objArray1 = new object[(num1 = 0) + 4];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) setter1;
        objArray1[2] = (object) style;
        objArray1[3] = (object) defaultTheme;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope2));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (DefaultTheme).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(33, 46)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Dark = obj2;
        resourceExtension2.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        int num2;
        object[] objArray3;
        object[] objArray4 = objArray3 = new object[(num2 = 0) + 4];
        objArray3[0] = (object) bindingExtension1;
        objArray3[1] = (object) setter1;
        objArray3[2] = (object) style;
        objArray3[3] = (object) defaultTheme;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray3, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope2));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (DefaultTheme).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(33, 46)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Light = obj4;
        AppThemeBindingExtension bindingExtension3 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        int num3;
        object[] objArray5;
        object[] objArray6 = objArray5 = new object[(num3 = 0) + 3];
        objArray5[0] = (object) setter1;
        objArray5[1] = (object) style;
        objArray5[2] = (object) defaultTheme;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray5, (object) typeof (Setter).GetRuntimeProperty("Value"), (INameScope) nameScope2));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (DefaultTheme).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(33, 46)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) xamlServiceProvider3);
        setter1.Value = (object) bindingBase1;
        style.Setters.Add(setter1);
        setter2.Property = NavigationPage.BarTextColorProperty;
        bindingExtension2.Dark = (object) "White";
        bindingExtension2.Light = (object) "Black";
        AppThemeBindingExtension bindingExtension4 = bindingExtension2;
        XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
        Type type7 = typeof (IProvideValueTarget);
        int num4;
        object[] objArray7;
        object[] objArray8 = objArray7 = new object[(num4 = 0) + 3];
        objArray7[0] = (object) setter2;
        objArray7[1] = (object) style;
        objArray7[2] = (object) defaultTheme;
        SimpleValueTargetProvider valueTargetProvider4;
        object obj6 = (object) (valueTargetProvider4 = new SimpleValueTargetProvider(objArray7, (object) typeof (Setter).GetRuntimeProperty("Value"), (INameScope) nameScope3));
        xamlServiceProvider4.Add(type7, (object) valueTargetProvider4);
        xamlServiceProvider4.Add(typeof (IReferenceProvider), obj6);
        Type type8 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver4 = new XmlNamespaceResolver();
        namespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        XamlTypeResolver xamlTypeResolver4 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver4, typeof (DefaultTheme).GetTypeInfo().Assembly);
        xamlServiceProvider4.Add(type8, (object) xamlTypeResolver4);
        xamlServiceProvider4.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(34, 40)));
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) xamlServiceProvider4);
        setter2.Value = (object) bindingBase2;
        style.Setters.Add(setter2);
        defaultTheme.Add(style);
        ControlTemplate controlTemplate2 = controlTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        DefaultTheme.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_26 xamlCdataTemplate26 = new DefaultTheme.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_26();
        int num5;
        object[] objArray9;
        object[] objArray10 = objArray9 = new object[(num5 = 0) + 2];
        objArray9[0] = (object) controlTemplate1;
        objArray9[1] = (object) defaultTheme;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate26.parentValues = objArray9;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate26.root = defaultTheme;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate26.LoadDataTemplate);
        ((IDataTemplate) controlTemplate2).LoadTemplate = func;
        defaultTheme.Add("EmptyView", (object) controlTemplate1);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<DefaultTheme>(this, typeof (DefaultTheme));
    }
  }
}
