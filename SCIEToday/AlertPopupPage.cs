// Decompiled with JetBrains decompiler
// Type: SCIEToday.AlertPopupPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Lottie.Forms;
using Rg.Plugins.Popup.Animations;
using Rg.Plugins.Popup.Animations.Base;
using Rg.Plugins.Popup.Converters.TypeConverters;
using Rg.Plugins.Popup.Enums;
using Rg.Plugins.Popup.Extensions;
using Rg.Plugins.Popup.Pages;
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PancakeView;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlCompilation]
  [XamlFilePath("AlertPopupPage.xaml")]
  public class AlertPopupPage : PopupPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private Label Title;

    public AlertPopupPage(string message)
    {
      this.InitializeComponent();
      this.Title.Text = message;
      this.Close();
    }

    private async void Close()
    {
      AlertPopupPage alertPopupPage = this;
      await Task.Delay(1400);
      await NavigationExtension.RemovePopupPageAsync(((NavigableElement) alertPopupPage).Navigation, (PopupPage) alertPopupPage, true);
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (AlertPopupPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "AlertPopupPage.xaml",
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
        ScaleAnimation scaleAnimation;
        VisualDiagnostics.RegisterSourceInfo((object) (scaleAnimation = new ScaleAnimation()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 10);
        StaticResourceExtension resourceExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 28, 9);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 28, 9);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 28, 9);
        DropShadow dropShadow;
        VisualDiagnostics.RegisterSourceInfo((object) (dropShadow = new DropShadow()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 32, 14);
        AnimationView animationView;
        VisualDiagnostics.RegisterSourceInfo((object) (animationView = new AnimationView()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 35, 14);
        Label label;
        VisualDiagnostics.RegisterSourceInfo((object) (label = new Label()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 42, 14);
        StackLayout stackLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout = new StackLayout()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 10);
        Xamarin.Forms.PancakeView.PancakeView pancakeView;
        VisualDiagnostics.RegisterSourceInfo((object) (pancakeView = new Xamarin.Forms.PancakeView.PancakeView()), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 25, 6);
        AlertPopupPage alertPopupPage;
        VisualDiagnostics.RegisterSourceInfo((object) (alertPopupPage = this), new Uri("AlertPopupPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) alertPopupPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) alertPopupPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("Title", (object) label);
        if (((Element) label).StyleId == null)
          ((Element) label).StyleId = "Title";
        this.Title = label;
        ((BindableObject) alertPopupPage).SetValue(PopupPage.BackgroundInputTransparentProperty, (object) true);
        ((BindableObject) alertPopupPage).SetValue(VisualElement.BackgroundColorProperty, (object) Color.Transparent);
        ((BindableObject) alertPopupPage).SetValue(PopupPage.CloseWhenBackgroundIsClickedProperty, (object) false);
        scaleAnimation.PositionIn = (MoveAnimationOptions) 3;
        scaleAnimation.PositionOut = (MoveAnimationOptions) 3;
        scaleAnimation.ScaleIn = 1.2;
        scaleAnimation.ScaleOut = 0.8;
        ((BaseAnimation) scaleAnimation).DurationIn = (uint) new UintTypeConverter().ConvertFromInvariantString("400");
        ((BaseAnimation) scaleAnimation).DurationOut = (uint) new UintTypeConverter().ConvertFromInvariantString("200");
        ((BaseAnimation) scaleAnimation).EasingIn = (Easing) new EasingTypeConverter().ConvertFromInvariantString("SinOut");
        ((BaseAnimation) scaleAnimation).EasingOut = (Easing) new EasingTypeConverter().ConvertFromInvariantString("SinIn");
        ((FadeAnimation) scaleAnimation).HasBackgroundAnimation = true;
        ((BindableObject) alertPopupPage).SetValue(PopupPage.AnimationProperty, (object) scaleAnimation);
        ((BindableObject) pancakeView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 16.0, 0.0));
        ((BindableObject) pancakeView).SetValue(Xamarin.Forms.PancakeView.PancakeView.CornerRadiusProperty, new CornerRadiusTypeConverter().ConvertFromInvariantString("16"));
        resourceExtension1.Key = "LightPrimaryColor";
        StaticResourceExtension resourceExtension3 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 3];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) pancakeView;
        objArray1[2] = (object) alertPopupPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("pages", "clr-namespace:Rg.Plugins.Popup.Pages;assembly=Rg.Plugins.Popup");
        namespaceResolver1.Add("animations", "clr-namespace:Rg.Plugins.Popup.Animations;assembly=Rg.Plugins.Popup");
        namespaceResolver1.Add("yummy", "clr-namespace:Xamarin.Forms.PancakeView;assembly=Xamarin.Forms.PancakeView");
        namespaceResolver1.Add("lottie", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (AlertPopupPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(28, 9)));
        object obj2 = ((IMarkupExtension) resourceExtension3).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBackgroundColor";
        StaticResourceExtension resourceExtension4 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 3];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) pancakeView;
        objArray2[2] = (object) alertPopupPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("pages", "clr-namespace:Rg.Plugins.Popup.Pages;assembly=Rg.Plugins.Popup");
        namespaceResolver2.Add("animations", "clr-namespace:Rg.Plugins.Popup.Animations;assembly=Rg.Plugins.Popup");
        namespaceResolver2.Add("yummy", "clr-namespace:Xamarin.Forms.PancakeView;assembly=Xamarin.Forms.PancakeView");
        namespaceResolver2.Add("lottie", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (AlertPopupPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(28, 9)));
        object obj4 = ((IMarkupExtension) resourceExtension4).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension2 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 2];
        objArray3[0] = (object) pancakeView;
        objArray3[1] = (object) alertPopupPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("pages", "clr-namespace:Rg.Plugins.Popup.Pages;assembly=Rg.Plugins.Popup");
        namespaceResolver3.Add("animations", "clr-namespace:Rg.Plugins.Popup.Animations;assembly=Rg.Plugins.Popup");
        namespaceResolver3.Add("yummy", "clr-namespace:Xamarin.Forms.PancakeView;assembly=Xamarin.Forms.PancakeView");
        namespaceResolver3.Add("lottie", "clr-namespace:Lottie.Forms;assembly=Lottie.Forms");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (AlertPopupPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(28, 9)));
        BindingBase bindingBase = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) pancakeView).SetBinding(VisualElement.BackgroundColorProperty, bindingBase);
        ((BindableObject) pancakeView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.Start);
        ((BindableObject) pancakeView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.End);
        ((BindableObject) dropShadow).SetValue(DropShadow.ColorProperty, (object) new Color(0.0, 0.0, 0.0, 1.0));
        ((BindableObject) dropShadow).SetValue(DropShadow.OffsetProperty, new PointTypeConverter().ConvertFromInvariantString("10,10"));
        ((BindableObject) dropShadow).SetValue(DropShadow.OpacityProperty, (object) 0.05f);
        ((BindableObject) pancakeView).SetValue(Xamarin.Forms.PancakeView.PancakeView.ShadowProperty, (object) dropShadow);
        ((BindableObject) stackLayout).SetValue(Layout.PaddingProperty, (object) new Thickness(8.0, 0.0, 8.0, 0.0));
        ((BindableObject) stackLayout).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 1);
        ((BindableObject) stackLayout).SetValue(StackLayout.SpacingProperty, (object) 0.0);
        ((BindableObject) animationView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.Start);
        ((BindableObject) animationView).SetValue(VisualElement.WidthRequestProperty, (object) 24.0);
        ((BindableObject) animationView).SetValue(VisualElement.HeightRequestProperty, (object) 24.0);
        ((BindableObject) animationView).SetValue(AnimationView.AnimationProperty, (object) "complete.json");
        ((BindableObject) animationView).SetValue(AnimationView.AnimationSourceProperty, (object) (AnimationSource) 0);
        ((BindableObject) animationView).SetValue(AnimationView.AutoPlayProperty, (object) true);
        ((Layout<View>) stackLayout).Children.Add((View) animationView);
        ((BindableObject) label).SetValue(Label.TextProperty, (object) "Refresh Complete");
        ((BindableObject) label).SetValue(Label.PaddingProperty, (object) new Thickness(6.0, 12.0, 12.0, 12.0));
        ((Layout<View>) stackLayout).Children.Add((View) label);
        ((BindableObject) pancakeView).SetValue(ContentView.ContentProperty, (object) stackLayout);
        ((BindableObject) alertPopupPage).SetValue(ContentPage.ContentProperty, (object) pancakeView);
      }
    }

    private void __InitComponentRuntime()
    {
      Xamarin.Forms.Xaml.Extensions.LoadFromXaml<AlertPopupPage>(this, typeof (AlertPopupPage));
      this.Title = NameScopeExtensions.FindByName<Label>((Element) this, "Title");
    }
  }
}
