// Decompiled with JetBrains decompiler
// Type: SCIEToday.Assessments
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
  [XamlFilePath("Assessments.xaml")]
  public class Assessments : MasterDetailPage
  {
    private AssessmentPageViewModel viewModel;
    private double height;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private AssessmentsMaster MasterPage;

    public Assessments()
    {
      this.InitializeComponent();
      this.viewModel = new AssessmentPageViewModel()
      {
        tabletPage = this
      };
      this.MasterPage.InitializeView(this.viewModel);
    }

    public void LoadPage(string className, bool Animation = true)
    {
      ((FlyoutPage) this).Detail = (Page) new NavigationPage((Page) new SubjectPage(className, this.height));
    }

    protected virtual void OnSizeAllocated(double width, double _height)
    {
      ((Page) this).OnSizeAllocated(width, this.height);
      this.height = _height;
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (Assessments).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "Assessments.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("Assessments.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 19);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("Assessments.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 19);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("Assessments.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 19);
        AssessmentsMaster assessmentsMaster;
        VisualDiagnostics.RegisterSourceInfo((object) (assessmentsMaster = new AssessmentsMaster()), new Uri("Assessments.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 10);
        AssessmentsDetail assessmentsDetail;
        VisualDiagnostics.RegisterSourceInfo((object) (assessmentsDetail = new AssessmentsDetail()), new Uri("Assessments.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 18);
        NavigationPage navigationPage;
        VisualDiagnostics.RegisterSourceInfo((object) (navigationPage = new NavigationPage((Page) assessmentsDetail)), new Uri("Assessments.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 10);
        Assessments assessments;
        VisualDiagnostics.RegisterSourceInfo((object) (assessments = this), new Uri("Assessments.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) assessments) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) assessments, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("MasterPage", (object) assessmentsMaster);
        if (((Element) assessmentsMaster).StyleId == null)
          ((Element) assessmentsMaster).StyleId = "MasterPage";
        this.MasterPage = assessmentsMaster;
        ((BindableObject) assessments).SetValue(FlyoutPage.FlyoutLayoutBehaviorProperty, (object) (FlyoutLayoutBehavior) 2);
        resourceExtension1.Key = "LightPrimaryColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) assessments;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("pages", "clr-namespace:SCIEToday");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (Assessments).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 19)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkPrimaryColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) assessments;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("pages", "clr-namespace:SCIEToday");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (Assessments).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 19)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension2 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) assessments;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("pages", "clr-namespace:SCIEToday");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (Assessments).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 19)));
        BindingBase bindingBase = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) assessments).SetBinding(VisualElement.BackgroundColorProperty, bindingBase);
        assessments.Master = (Page) assessmentsMaster;
        ((FlyoutPage) assessments).Detail = (Page) navigationPage;
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<Assessments>(this, typeof (Assessments));
      this.MasterPage = NameScopeExtensions.FindByName<AssessmentsMaster>((Element) this, "MasterPage");
    }
  }
}
