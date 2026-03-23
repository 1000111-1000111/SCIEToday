// Decompiled with JetBrains decompiler
// Type: SCIEToday.AssessmentsMaster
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
namespace SCIEToday
{
  [XamlCompilation]
  [XamlFilePath("AssessmentsMaster.xaml")]
  public class AssessmentsMaster : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private CollectionView assessmentPage;

    public AssessmentsMaster() => this.InitializeComponent();

    public void InitializeView(AssessmentPageViewModel viewModel)
    {
      ((BindableObject) this).BindingContext = (object) viewModel;
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (AssessmentsMaster).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "AssessmentsMaster.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 21);
        DataTemplate dataTemplate1;
        VisualDiagnostics.RegisterSourceInfo((object) (dataTemplate1 = new DataTemplate()), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 18);
        BoxView boxView;
        VisualDiagnostics.RegisterSourceInfo((object) (boxView = new BoxView()), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 57, 18);
        CollectionView collectionView;
        VisualDiagnostics.RegisterSourceInfo((object) (collectionView = new CollectionView()), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 6);
        AssessmentsMaster assessmentsMaster;
        VisualDiagnostics.RegisterSourceInfo((object) (assessmentsMaster = this), new Uri("AssessmentsMaster.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) assessmentsMaster) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) assessmentsMaster, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("assessmentPage", (object) collectionView);
        if (((Element) collectionView).StyleId == null)
          ((Element) collectionView).StyleId = "assessmentPage";
        this.assessmentPage = collectionView;
        ((BindableObject) assessmentsMaster).SetValue(Page.TitleProperty, (object) "Assessments");
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) assessmentsMaster;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (AssessmentsMaster).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) assessmentsMaster;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (AssessmentsMaster).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension3 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) assessmentsMaster;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (AssessmentsMaster).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) assessmentsMaster).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        bindingExtension2.Path = "subjects";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) collectionView).SetBinding(ItemsView.ItemsSourceProperty, bindingBase2);
        ((BindableObject) collectionView).SetValue(ItemsView.ItemsUpdatingScrollModeProperty, (object) (ItemsUpdatingScrollMode) 0);
        ((BindableObject) collectionView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 0.0, 0.0));
        DataTemplate dataTemplate2 = dataTemplate1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        AssessmentsMaster.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_2 xamlCdataTemplate2 = new AssessmentsMaster.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_2();
        object[] objArray4 = new object[0 + 3];
        objArray4[0] = (object) dataTemplate1;
        objArray4[1] = (object) collectionView;
        objArray4[2] = (object) assessmentsMaster;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate2.parentValues = objArray4;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate2.root = assessmentsMaster;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate2.LoadDataTemplate);
        ((IDataTemplate) dataTemplate2).LoadTemplate = func;
        ((BindableObject) collectionView).SetValue(ItemsView.ItemTemplateProperty, (object) dataTemplate1);
        ((BindableObject) boxView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 0.0, 0.0));
        ((BindableObject) boxView).SetValue(VisualElement.OpacityProperty, (object) 0.0);
        ((BindableObject) boxView).SetValue(VisualElement.HeightRequestProperty, (object) 100.0);
        ((BindableObject) collectionView).SetValue(StructuredItemsView.FooterProperty, (object) boxView);
        ((BindableObject) assessmentsMaster).SetValue(ContentPage.ContentProperty, (object) collectionView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<AssessmentsMaster>(this, typeof (AssessmentsMaster));
      this.assessmentPage = NameScopeExtensions.FindByName<CollectionView>((Element) this, "assessmentPage");
    }
  }
}
