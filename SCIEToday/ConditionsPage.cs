// Decompiled with JetBrains decompiler
// Type: SCIEToday.ConditionsPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.IO;
using System.Reflection;
using System.Xml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("ConditionsPage.xaml")]
  public class ConditionsPage : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private Label description;

    public ConditionsPage()
    {
      this.InitializeComponent();
      using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SCIEToday.Resources.TermsAndConditions.txt"))
      {
        using (StreamReader streamReader = new StreamReader(manifestResourceStream))
          this.description.Text = streamReader.ReadToEnd();
      }
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (ConditionsPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "ConditionsPage.xaml",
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
        StaticResourceExtension resourceExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        StaticResourceExtension resourceExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension3 = new StaticResourceExtension()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 21);
        StaticResourceExtension resourceExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension4 = new StaticResourceExtension()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 21);
        AppThemeBindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new AppThemeBindingExtension()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 21);
        Label label1;
        VisualDiagnostics.RegisterSourceInfo((object) (label1 = new Label()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 18);
        StackLayout stackLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout = new StackLayout()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 14);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 10, 10);
        ConditionsPage conditionsPage;
        VisualDiagnostics.RegisterSourceInfo((object) (conditionsPage = this), new Uri("ConditionsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) conditionsPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) conditionsPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("description", (object) label1);
        if (((Element) label1).StyleId == null)
          ((Element) label1).StyleId = "description";
        this.description = label1;
        ((BindableObject) conditionsPage).SetValue(Page.TitleProperty, (object) "Terms and Conditions");
        ((BindableObject) conditionsPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension5 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) conditionsPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (ConditionsPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension5).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension6 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) conditionsPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (ConditionsPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension6).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension3 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) conditionsPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (ConditionsPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) conditionsPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) scrollView).SetValue(View.MarginProperty, (object) new Thickness(24.0));
        ((BindableObject) stackLayout).SetValue(StackLayout.SpacingProperty, (object) 0.0);
        resourceExtension3.Key = "LightTitleColor";
        StaticResourceExtension resourceExtension7 = resourceExtension3;
        XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
        Type type7 = typeof (IProvideValueTarget);
        object[] objArray4 = new object[0 + 5];
        objArray4[0] = (object) bindingExtension2;
        objArray4[1] = (object) label1;
        objArray4[2] = (object) stackLayout;
        objArray4[3] = (object) scrollView;
        objArray4[4] = (object) conditionsPage;
        SimpleValueTargetProvider valueTargetProvider4;
        object obj6 = (object) (valueTargetProvider4 = new SimpleValueTargetProvider(objArray4, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider4.Add(type7, (object) valueTargetProvider4);
        xamlServiceProvider4.Add(typeof (IReferenceProvider), obj6);
        Type type8 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver4 = new XmlNamespaceResolver();
        namespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver4.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver4 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver4, typeof (ConditionsPage).GetTypeInfo().Assembly);
        xamlServiceProvider4.Add(type8, (object) xamlTypeResolver4);
        xamlServiceProvider4.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 21)));
        object obj7 = ((IMarkupExtension) resourceExtension7).ProvideValue((IServiceProvider) xamlServiceProvider4);
        bindingExtension2.Light = obj7;
        resourceExtension4.Key = "DarkTitleColor";
        StaticResourceExtension resourceExtension8 = resourceExtension4;
        XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
        Type type9 = typeof (IProvideValueTarget);
        object[] objArray5 = new object[0 + 5];
        objArray5[0] = (object) bindingExtension2;
        objArray5[1] = (object) label1;
        objArray5[2] = (object) stackLayout;
        objArray5[3] = (object) scrollView;
        objArray5[4] = (object) conditionsPage;
        SimpleValueTargetProvider valueTargetProvider5;
        object obj8 = (object) (valueTargetProvider5 = new SimpleValueTargetProvider(objArray5, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider5.Add(type9, (object) valueTargetProvider5);
        xamlServiceProvider5.Add(typeof (IReferenceProvider), obj8);
        Type type10 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver5 = new XmlNamespaceResolver();
        namespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver5.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver5 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver5, typeof (ConditionsPage).GetTypeInfo().Assembly);
        xamlServiceProvider5.Add(type10, (object) xamlTypeResolver5);
        xamlServiceProvider5.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 21)));
        object obj9 = ((IMarkupExtension) resourceExtension8).ProvideValue((IServiceProvider) xamlServiceProvider5);
        bindingExtension2.Dark = obj9;
        AppThemeBindingExtension bindingExtension4 = bindingExtension2;
        XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
        Type type11 = typeof (IProvideValueTarget);
        object[] objArray6 = new object[0 + 4];
        objArray6[0] = (object) label1;
        objArray6[1] = (object) stackLayout;
        objArray6[2] = (object) scrollView;
        objArray6[3] = (object) conditionsPage;
        SimpleValueTargetProvider valueTargetProvider6;
        object obj10 = (object) (valueTargetProvider6 = new SimpleValueTargetProvider(objArray6, (object) Label.TextColorProperty, (INameScope) nameScope));
        xamlServiceProvider6.Add(type11, (object) valueTargetProvider6);
        xamlServiceProvider6.Add(typeof (IReferenceProvider), obj10);
        Type type12 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver6 = new XmlNamespaceResolver();
        namespaceResolver6.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver6.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver6 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver6, typeof (ConditionsPage).GetTypeInfo().Assembly);
        xamlServiceProvider6.Add(type12, (object) xamlTypeResolver6);
        xamlServiceProvider6.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 21)));
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) xamlServiceProvider6);
        ((BindableObject) label1).SetBinding(Label.TextColorProperty, bindingBase2);
        Label label2 = label1;
        BindableProperty fontSizeProperty = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
        Type type13 = typeof (IProvideValueTarget);
        object[] objArray7 = new object[0 + 4];
        objArray7[0] = (object) label1;
        objArray7[1] = (object) stackLayout;
        objArray7[2] = (object) scrollView;
        objArray7[3] = (object) conditionsPage;
        SimpleValueTargetProvider valueTargetProvider7;
        object obj11 = (object) (valueTargetProvider7 = new SimpleValueTargetProvider(objArray7, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider7.Add(type13, (object) valueTargetProvider7);
        xamlServiceProvider7.Add(typeof (IReferenceProvider), obj11);
        Type type14 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver7 = new XmlNamespaceResolver();
        namespaceResolver7.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver7.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver7 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver7, typeof (ConditionsPage).GetTypeInfo().Assembly);
        xamlServiceProvider7.Add(type14, (object) xamlTypeResolver7);
        xamlServiceProvider7.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(15, 21)));
        object obj12 = ((IExtendedTypeConverter) fontSizeConverter).ConvertFromInvariantString("16", (IServiceProvider) xamlServiceProvider7);
        ((BindableObject) label2).SetValue(fontSizeProperty, obj12);
        ((Layout<View>) stackLayout).Children.Add((View) label1);
        scrollView.Content = (View) stackLayout;
        ((BindableObject) conditionsPage).SetValue(ContentPage.ContentProperty, (object) scrollView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<ConditionsPage>(this, typeof (ConditionsPage));
      this.description = NameScopeExtensions.FindByName<Label>((Element) this, "description");
    }
  }
}
