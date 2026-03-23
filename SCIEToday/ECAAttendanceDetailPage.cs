// Decompiled with JetBrains decompiler
// Type: SCIEToday.ECAAttendanceDetailPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("ECAAttendanceDetailPage.xaml")]
  public class ECAAttendanceDetailPage : ContentPage
  {
    public ECAAttendanceDetailPage(List<ECAAttendance> attendances)
    {
      this.InitializeComponent();
      ((BindableObject) this).BindingContext = (object) new ECAAttendanceDetailPageViewModel(attendances);
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (ECAAttendanceDetailPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "ECAAttendanceDetailPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 25);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 18);
        BoxView boxView;
        VisualDiagnostics.RegisterSourceInfo((object) (boxView = new BoxView()), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 47, 18);
        CollectionView collectionView;
        VisualDiagnostics.RegisterSourceInfo((object) (collectionView = new CollectionView()), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 10);
        ECAAttendanceDetailPage attendanceDetailPage;
        VisualDiagnostics.RegisterSourceInfo((object) (attendanceDetailPage = this), new Uri("ECAAttendanceDetailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) attendanceDetailPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) attendanceDetailPage, (INameScope) nameScope);
        ((BindableObject) attendanceDetailPage).SetValue(Page.TitleProperty, (object) "Attendance");
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) attendanceDetailPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (ECAAttendanceDetailPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) attendanceDetailPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (ECAAttendanceDetailPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension3 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) attendanceDetailPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (ECAAttendanceDetailPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) attendanceDetailPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        bindingExtension2.Path = "attendance";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) collectionView).SetBinding(ItemsView.ItemsSourceProperty, bindingBase2);
        ((BindableObject) collectionView).SetValue(ItemsView.ItemsUpdatingScrollModeProperty, (object) (ItemsUpdatingScrollMode) 0);
        ((BindableObject) collectionView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 0.0, 0.0, 0.0));
        DataTemplate dataTemplate2 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        ECAAttendanceDetailPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_11 xamlCdataTemplate11 = new ECAAttendanceDetailPage.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_11();
        object[] objArray4 = new object[0 + 3];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) collectionView;
        objArray4[2] = (object) attendanceDetailPage;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate11.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate11.root = attendanceDetailPage;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate11.LoadDataTemplate);
        ((IDataTemplate) dataTemplate2).LoadTemplate = func;
        ((BindableObject) collectionView).SetValue(ItemsView.ItemTemplateProperty, (object) dataTemplate1);
        ((BindableObject) boxView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 0.0, 0.0));
        ((BindableObject) boxView).SetValue(VisualElement.OpacityProperty, (object) 0.0);
        ((BindableObject) boxView).SetValue(VisualElement.HeightRequestProperty, (object) 100.0);
        ((BindableObject) collectionView).SetValue(StructuredItemsView.FooterProperty, (object) boxView);
        ((BindableObject) attendanceDetailPage).SetValue(ContentPage.ContentProperty, (object) collectionView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<ECAAttendanceDetailPage>(this, typeof (ECAAttendanceDetailPage));
    }
  }
}
