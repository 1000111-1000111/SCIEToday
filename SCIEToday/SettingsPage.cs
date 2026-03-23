// Decompiled with JetBrains decompiler
// Type: SCIEToday.SettingsPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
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
  [XamlFilePath("SettingsPage.xaml")]
  public class SettingsPage : ContentPage
  {
    private SettingsPageViewModel viewModel;

    public SettingsPage()
    {
      this.InitializeComponent();
      this.viewModel = new SettingsPageViewModel();
      ((BindableObject) this).BindingContext = (object) this.viewModel;
    }

    private void CommandHandle(object sender, ToggledEventArgs e) => this.viewModel.ToggleRing();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (SettingsPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "SettingsPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 5, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 5, 14);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 5, 14);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 58);
        DynamicResourceExtension resourceExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension3 = new DynamicResourceExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 109);
        SwitchCell switchCell1;
        VisualDiagnostics.RegisterSourceInfo((object) (switchCell1 = new SwitchCell()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 22);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 15, 55);
        DynamicResourceExtension resourceExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension4 = new DynamicResourceExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 15, 84);
        SwitchCell switchCell2;
        VisualDiagnostics.RegisterSourceInfo((object) (switchCell2 = new SwitchCell()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 15, 22);
        TableSection tableSection1;
        VisualDiagnostics.RegisterSourceInfo((object) (tableSection1 = new TableSection()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 18);
        BindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new BindingExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 57);
        DynamicResourceExtension resourceExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension5 = new DynamicResourceExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 87);
        SwitchCell switchCell3;
        VisualDiagnostics.RegisterSourceInfo((object) (switchCell3 = new SwitchCell()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 22);
        BindingExtension bindingExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension5 = new BindingExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 56);
        DynamicResourceExtension resourceExtension6;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension6 = new DynamicResourceExtension()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 86);
        SwitchCell switchCell4;
        VisualDiagnostics.RegisterSourceInfo((object) (switchCell4 = new SwitchCell()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 22);
        TableSection tableSection2;
        VisualDiagnostics.RegisterSourceInfo((object) (tableSection2 = new TableSection()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 18);
        TableRoot tableRoot;
        VisualDiagnostics.RegisterSourceInfo((object) (tableRoot = new TableRoot()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 14);
        TableView tableView;
        VisualDiagnostics.RegisterSourceInfo((object) (tableView = new TableView()), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 10, 10);
        SettingsPage settingsPage;
        VisualDiagnostics.RegisterSourceInfo((object) (settingsPage = this), new Uri("SettingsPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) settingsPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) settingsPage, (INameScope) nameScope);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension7 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) settingsPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (SettingsPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(5, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension7).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension8 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) settingsPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (SettingsPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(5, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension8).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension6 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) settingsPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (SettingsPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(5, 14)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension6).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) settingsPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) settingsPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        ((BindableObject) settingsPage).SetValue(Page.TitleProperty, (object) "Settings");
        tableView.Intent = (TableIntent) 1;
        ((BindableObject) tableView).SetValue(VisualElement.BackgroundColorProperty, (object) Color.Transparent);
        ((BindableObject) tableSection1).SetValue(TableSectionBase.TitleProperty, (object) "Display Settings");
        ((BindableObject) switchCell1).SetValue(SwitchCell.TextProperty, (object) "Enable Score Ring");
        bindingExtension2.Path = "scoreRing";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) switchCell1).SetBinding(SwitchCell.OnProperty, bindingBase2);
        switchCell1.OnChanged += new EventHandler<ToggledEventArgs>(settingsPage.CommandHandle);
        resourceExtension3.Key = "PrimaryAccent";
        DynamicResourceExtension resourceExtension9 = resourceExtension3;
        XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
        Type type7 = typeof (IProvideValueTarget);
        object[] objArray4 = new object[0 + 5];
        objArray4[0] = (object) switchCell1;
        objArray4[1] = (object) tableSection1;
        objArray4[2] = (object) tableRoot;
        objArray4[3] = (object) tableView;
        objArray4[4] = (object) settingsPage;
        SimpleValueTargetProvider valueTargetProvider4;
        object obj6 = (object) (valueTargetProvider4 = new SimpleValueTargetProvider(objArray4, (object) SwitchCell.OnColorProperty, (INameScope) nameScope));
        xamlServiceProvider4.Add(type7, (object) valueTargetProvider4);
        xamlServiceProvider4.Add(typeof (IReferenceProvider), obj6);
        Type type8 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver4 = new XmlNamespaceResolver();
        namespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver4.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver4 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver4, typeof (SettingsPage).GetTypeInfo().Assembly);
        xamlServiceProvider4.Add(type8, (object) xamlTypeResolver4);
        xamlServiceProvider4.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 109)));
        DynamicResource dynamicResource1 = ((IMarkupExtension<DynamicResource>) resourceExtension9).ProvideValue((IServiceProvider) xamlServiceProvider4);
        ((IDynamicResourceHandler) switchCell1).SetDynamicResource(SwitchCell.OnColorProperty, dynamicResource1.Key);
        ((TableSectionBase<Cell>) tableSection1).Add((Cell) switchCell1);
        ((BindableObject) switchCell2).SetValue(SwitchCell.TextProperty, (object) "Dynamic Banner");
        bindingExtension3.Path = "dynamicBanner";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) switchCell2).SetBinding(SwitchCell.OnProperty, bindingBase3);
        resourceExtension4.Key = "PrimaryAccent";
        DynamicResourceExtension resourceExtension10 = resourceExtension4;
        XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
        Type type9 = typeof (IProvideValueTarget);
        object[] objArray5 = new object[0 + 5];
        objArray5[0] = (object) switchCell2;
        objArray5[1] = (object) tableSection1;
        objArray5[2] = (object) tableRoot;
        objArray5[3] = (object) tableView;
        objArray5[4] = (object) settingsPage;
        SimpleValueTargetProvider valueTargetProvider5;
        object obj7 = (object) (valueTargetProvider5 = new SimpleValueTargetProvider(objArray5, (object) SwitchCell.OnColorProperty, (INameScope) nameScope));
        xamlServiceProvider5.Add(type9, (object) valueTargetProvider5);
        xamlServiceProvider5.Add(typeof (IReferenceProvider), obj7);
        Type type10 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver5 = new XmlNamespaceResolver();
        namespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver5.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver5 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver5, typeof (SettingsPage).GetTypeInfo().Assembly);
        xamlServiceProvider5.Add(type10, (object) xamlTypeResolver5);
        xamlServiceProvider5.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(15, 84)));
        DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>) resourceExtension10).ProvideValue((IServiceProvider) xamlServiceProvider5);
        ((IDynamicResourceHandler) switchCell2).SetDynamicResource(SwitchCell.OnColorProperty, dynamicResource2.Key);
        ((TableSectionBase<Cell>) tableSection1).Add((Cell) switchCell2);
        ((TableSectionBase<TableSection>) tableRoot).Add(tableSection1);
        ((BindableObject) tableSection2).SetValue(TableSectionBase.TitleProperty, (object) "Misc Settings");
        ((BindableObject) switchCell3).SetValue(SwitchCell.TextProperty, (object) "Enable Surprises");
        bindingExtension4.Path = "surpriseToggle";
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) null);
        ((BindableObject) switchCell3).SetBinding(SwitchCell.OnProperty, bindingBase4);
        resourceExtension5.Key = "PrimaryAccent";
        DynamicResourceExtension resourceExtension11 = resourceExtension5;
        XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
        Type type11 = typeof (IProvideValueTarget);
        object[] objArray6 = new object[0 + 5];
        objArray6[0] = (object) switchCell3;
        objArray6[1] = (object) tableSection2;
        objArray6[2] = (object) tableRoot;
        objArray6[3] = (object) tableView;
        objArray6[4] = (object) settingsPage;
        SimpleValueTargetProvider valueTargetProvider6;
        object obj8 = (object) (valueTargetProvider6 = new SimpleValueTargetProvider(objArray6, (object) SwitchCell.OnColorProperty, (INameScope) nameScope));
        xamlServiceProvider6.Add(type11, (object) valueTargetProvider6);
        xamlServiceProvider6.Add(typeof (IReferenceProvider), obj8);
        Type type12 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver6 = new XmlNamespaceResolver();
        namespaceResolver6.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver6.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver6 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver6, typeof (SettingsPage).GetTypeInfo().Assembly);
        xamlServiceProvider6.Add(type12, (object) xamlTypeResolver6);
        xamlServiceProvider6.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(18, 87)));
        DynamicResource dynamicResource3 = ((IMarkupExtension<DynamicResource>) resourceExtension11).ProvideValue((IServiceProvider) xamlServiceProvider6);
        ((IDynamicResourceHandler) switchCell3).SetDynamicResource(SwitchCell.OnColorProperty, dynamicResource3.Key);
        ((TableSectionBase<Cell>) tableSection2).Add((Cell) switchCell3);
        ((BindableObject) switchCell4).SetValue(SwitchCell.TextProperty, (object) "Enable Snowfall");
        bindingExtension5.Path = "snowfallToggle";
        BindingBase bindingBase5 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) null);
        ((BindableObject) switchCell4).SetBinding(SwitchCell.OnProperty, bindingBase5);
        resourceExtension6.Key = "PrimaryAccent";
        DynamicResourceExtension resourceExtension12 = resourceExtension6;
        XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
        Type type13 = typeof (IProvideValueTarget);
        object[] objArray7 = new object[0 + 5];
        objArray7[0] = (object) switchCell4;
        objArray7[1] = (object) tableSection2;
        objArray7[2] = (object) tableRoot;
        objArray7[3] = (object) tableView;
        objArray7[4] = (object) settingsPage;
        SimpleValueTargetProvider valueTargetProvider7;
        object obj9 = (object) (valueTargetProvider7 = new SimpleValueTargetProvider(objArray7, (object) SwitchCell.OnColorProperty, (INameScope) nameScope));
        xamlServiceProvider7.Add(type13, (object) valueTargetProvider7);
        xamlServiceProvider7.Add(typeof (IReferenceProvider), obj9);
        Type type14 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver7 = new XmlNamespaceResolver();
        namespaceResolver7.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver7.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver7 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver7, typeof (SettingsPage).GetTypeInfo().Assembly);
        xamlServiceProvider7.Add(type14, (object) xamlTypeResolver7);
        xamlServiceProvider7.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(19, 86)));
        DynamicResource dynamicResource4 = ((IMarkupExtension<DynamicResource>) resourceExtension12).ProvideValue((IServiceProvider) xamlServiceProvider7);
        ((IDynamicResourceHandler) switchCell4).SetDynamicResource(SwitchCell.OnColorProperty, dynamicResource4.Key);
        ((TableSectionBase<Cell>) tableSection2).Add((Cell) switchCell4);
        ((TableSectionBase<TableSection>) tableRoot).Add(tableSection2);
        tableView.Root = tableRoot;
        ((BindableObject) settingsPage).SetValue(ContentPage.ContentProperty, (object) tableView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<SettingsPage>(this, typeof (SettingsPage));
    }
  }
}
