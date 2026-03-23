// Decompiled with JetBrains decompiler
// Type: SCIEToday.SyncTodoistPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Xml;
using Xamarin.CommunityToolkit.Effects;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("SyncTodoistPage.xaml")]
  public class SyncTodoistPage : ContentPage
  {
    private SyncTodoistPageViewModel viewmodel;

    public SyncTodoistPage()
    {
      this.InitializeComponent();
      this.viewmodel = new SyncTodoistPageViewModel();
      ((BindableObject) this).BindingContext = (object) this.viewmodel;
    }

    private void Login(object sender, EventArgs e) => this.viewmodel.AttemptLogin();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (SyncTodoistPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "SyncTodoistPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 5);
        ImageResourceExtension resourceExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension3 = new ImageResourceExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 25);
        Image image;
        VisualDiagnostics.RegisterSourceInfo((object) (image = new Image()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 18);
        BooleanConverter booleanConverter1;
        VisualDiagnostics.RegisterSourceInfo((object) (booleanConverter1 = new BooleanConverter()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 30);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 30);
        Label label1;
        VisualDiagnostics.RegisterSourceInfo((object) (label1 = new Label()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 22);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 21, 28);
        Entry entry1;
        VisualDiagnostics.RegisterSourceInfo((object) (entry1 = new Entry()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 20, 22);
        BindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new BindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 28);
        Entry entry2;
        VisualDiagnostics.RegisterSourceInfo((object) (entry2 = new Entry()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 23, 22);
        BindingExtension bindingExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension5 = new BindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 28, 37);
        Easing cubicInOut;
        VisualDiagnostics.RegisterSourceInfo((object) (cubicInOut = Easing.CubicInOut), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 25);
        StaticResourceExtension resourceExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension4 = new StaticResourceExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 25);
        StaticResourceExtension resourceExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension5 = new StaticResourceExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 25);
        AppThemeBindingExtension bindingExtension6;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension6 = new AppThemeBindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 33, 25);
        TapGestureRecognizer gestureRecognizer;
        VisualDiagnostics.RegisterSourceInfo((object) (gestureRecognizer = new TapGestureRecognizer()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 42, 26);
        Label label2;
        VisualDiagnostics.RegisterSourceInfo((object) (label2 = new Label()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 35, 30);
        StackLayout stackLayout1;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout1 = new StackLayout()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 26);
        Frame frame;
        VisualDiagnostics.RegisterSourceInfo((object) (frame = new Frame()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 27, 22);
        BindingExtension bindingExtension7;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension7 = new BindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 45, 40);
        BindingExtension bindingExtension8;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension8 = new BindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 45, 72);
        ActivityIndicator activityIndicator;
        VisualDiagnostics.RegisterSourceInfo((object) (activityIndicator = new ActivityIndicator()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 45, 22);
        StackLayout stackLayout2;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout2 = new StackLayout()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 18);
        BindingExtension bindingExtension9;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension9 = new BindingExtension()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 48, 30);
        Label label3;
        VisualDiagnostics.RegisterSourceInfo((object) (label3 = new Label()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 49, 22);
        StackLayout stackLayout3;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout3 = new StackLayout()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 48, 18);
        StackLayout stackLayout4;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout4 = new StackLayout()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 14);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 10);
        SyncTodoistPage syncTodoistPage;
        VisualDiagnostics.RegisterSourceInfo((object) (syncTodoistPage = this), new Uri("SyncTodoistPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) syncTodoistPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) syncTodoistPage, (INameScope) nameScope);
        ((BindableObject) syncTodoistPage).SetValue(Page.TitleProperty, (object) "Todoist");
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension6 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver1.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension6).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension7 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver2.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension7).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension10 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver3.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 5)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension10).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) syncTodoistPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) scrollView).SetValue(ScrollView.VerticalScrollBarVisibilityProperty, (object) (ScrollBarVisibility) 2);
        ((BindableObject) stackLayout4).SetValue(View.MarginProperty, (object) new Thickness(26.0, 32.0, 26.0, 16.0));
        ((BindableObject) image).SetValue(VisualElement.HeightRequestProperty, (object) 180.0);
        resourceExtension3.Source = "SCIEToday.Images.Logo.TodoistIcon.png";
        ImageResourceExtension resourceExtension8 = resourceExtension3;
        XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
        Type type7 = typeof (IProvideValueTarget);
        object[] objArray4 = new object[0 + 4];
        objArray4[0] = (object) image;
        objArray4[1] = (object) stackLayout4;
        objArray4[2] = (object) scrollView;
        objArray4[3] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider4;
        object obj6 = (object) (valueTargetProvider4 = new SimpleValueTargetProvider(objArray4, (object) Image.SourceProperty, (INameScope) nameScope));
        xamlServiceProvider4.Add(type7, (object) valueTargetProvider4);
        xamlServiceProvider4.Add(typeof (IReferenceProvider), obj6);
        Type type8 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver4 = new XmlNamespaceResolver();
        namespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver4.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver4.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver4 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver4, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider4.Add(type8, (object) xamlTypeResolver4);
        xamlServiceProvider4.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 25)));
        object obj7 = ((IMarkupExtension) resourceExtension8).ProvideValue((IServiceProvider) xamlServiceProvider4);
        image.Source = (ImageSource) obj7;
        ((BindableObject) image).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.CenterAndExpand);
        ((BindableObject) image).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.Start);
        ((Layout<View>) stackLayout4).Children.Add((View) image);
        BooleanConverter booleanConverter2 = booleanConverter1;
        XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
        Type type9 = typeof (IProvideValueTarget);
        object[] objArray5 = new object[0 + 5];
        objArray5[0] = (object) bindingExtension2;
        objArray5[1] = (object) stackLayout2;
        objArray5[2] = (object) stackLayout4;
        objArray5[3] = (object) scrollView;
        objArray5[4] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider5;
        object obj8 = (object) (valueTargetProvider5 = new SimpleValueTargetProvider(objArray5, (object) typeof (BindingExtension).GetRuntimeProperty("Converter"), (INameScope) nameScope));
        xamlServiceProvider5.Add(type9, (object) valueTargetProvider5);
        xamlServiceProvider5.Add(typeof (IReferenceProvider), obj8);
        Type type10 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver5 = new XmlNamespaceResolver();
        namespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver5.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver5.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver5 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver5, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider5.Add(type10, (object) xamlTypeResolver5);
        xamlServiceProvider5.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(17, 30)));
        object obj9 = ((IMarkupExtension) booleanConverter2).ProvideValue((IServiceProvider) xamlServiceProvider5);
        bindingExtension2.Converter = (IValueConverter) obj9;
        bindingExtension2.Path = "isConnected";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout2).SetBinding(VisualElement.IsVisibleProperty, bindingBase2);
        ((BindableObject) label1).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        ((BindableObject) label1).SetValue(Label.TextProperty, (object) "Login with your Todoist account");
        ((Layout<View>) stackLayout2).Children.Add((View) label1);
        ((BindableObject) entry1).SetValue(View.MarginProperty, (object) new Thickness(0.0, 24.0, 0.0, 0.0));
        ((BindableObject) entry1).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.End);
        bindingExtension3.Path = "Email";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) entry1).SetBinding(Entry.TextProperty, bindingBase3);
        ((BindableObject) entry1).SetValue(Entry.PlaceholderProperty, (object) "Email");
        ((Layout<View>) stackLayout2).Children.Add((View) entry1);
        ((BindableObject) entry2).SetValue(View.MarginProperty, (object) new Thickness(0.0, 16.0, 0.0, 0.0));
        ((BindableObject) entry2).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.End);
        bindingExtension4.Path = "Password";
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) null);
        ((BindableObject) entry2).SetBinding(Entry.TextProperty, bindingBase4);
        ((BindableObject) entry2).SetValue(Entry.PlaceholderProperty, (object) "Password");
        ((BindableObject) entry2).SetValue(Entry.IsPasswordProperty, (object) true);
        ((Layout<View>) stackLayout2).Children.Add((View) entry2);
        ((BindableObject) frame).SetValue(View.MarginProperty, (object) new Thickness(0.0, 32.0, 0.0, 0.0));
        ((BindableObject) frame).SetValue(Layout.PaddingProperty, (object) new Thickness(0.0));
        bindingExtension5.Path = "login";
        BindingBase bindingBase5 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) null);
        ((BindableObject) frame).SetBinding(VisualElement.IsVisibleProperty, bindingBase5);
        ((BindableObject) frame).SetValue(Frame.HasShadowProperty, (object) false);
        ((BindableObject) frame).SetValue(Frame.CornerRadiusProperty, (object) 8f);
        ((BindableObject) frame).SetValue(TouchEffect.AnimationDurationProperty, (object) 150);
        ((BindableObject) frame).SetValue(TouchEffect.AnimationEasingProperty, (object) cubicInOut);
        ((BindableObject) frame).SetValue(TouchEffect.PressedScaleProperty, (object) 0.9);
        resourceExtension4.Key = "LightPrimaryColor";
        StaticResourceExtension resourceExtension9 = resourceExtension4;
        XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
        Type type11 = typeof (IProvideValueTarget);
        object[] objArray6 = new object[0 + 6];
        objArray6[0] = (object) bindingExtension6;
        objArray6[1] = (object) frame;
        objArray6[2] = (object) stackLayout2;
        objArray6[3] = (object) stackLayout4;
        objArray6[4] = (object) scrollView;
        objArray6[5] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider6;
        object obj10 = (object) (valueTargetProvider6 = new SimpleValueTargetProvider(objArray6, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider6.Add(type11, (object) valueTargetProvider6);
        xamlServiceProvider6.Add(typeof (IReferenceProvider), obj10);
        Type type12 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver6 = new XmlNamespaceResolver();
        namespaceResolver6.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver6.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver6.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver6 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver6, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider6.Add(type12, (object) xamlTypeResolver6);
        xamlServiceProvider6.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(33, 25)));
        object obj11 = ((IMarkupExtension) resourceExtension9).ProvideValue((IServiceProvider) xamlServiceProvider6);
        bindingExtension6.Light = obj11;
        resourceExtension5.Key = "DarkBackgroundColor";
        StaticResourceExtension resourceExtension10 = resourceExtension5;
        XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
        Type type13 = typeof (IProvideValueTarget);
        object[] objArray7 = new object[0 + 6];
        objArray7[0] = (object) bindingExtension6;
        objArray7[1] = (object) frame;
        objArray7[2] = (object) stackLayout2;
        objArray7[3] = (object) stackLayout4;
        objArray7[4] = (object) scrollView;
        objArray7[5] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider7;
        object obj12 = (object) (valueTargetProvider7 = new SimpleValueTargetProvider(objArray7, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider7.Add(type13, (object) valueTargetProvider7);
        xamlServiceProvider7.Add(typeof (IReferenceProvider), obj12);
        Type type14 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver7 = new XmlNamespaceResolver();
        namespaceResolver7.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver7.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver7.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver7 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver7, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider7.Add(type14, (object) xamlTypeResolver7);
        xamlServiceProvider7.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(33, 25)));
        object obj13 = ((IMarkupExtension) resourceExtension10).ProvideValue((IServiceProvider) xamlServiceProvider7);
        bindingExtension6.Dark = obj13;
        AppThemeBindingExtension bindingExtension11 = bindingExtension6;
        XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
        Type type15 = typeof (IProvideValueTarget);
        object[] objArray8 = new object[0 + 5];
        objArray8[0] = (object) frame;
        objArray8[1] = (object) stackLayout2;
        objArray8[2] = (object) stackLayout4;
        objArray8[3] = (object) scrollView;
        objArray8[4] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider8;
        object obj14 = (object) (valueTargetProvider8 = new SimpleValueTargetProvider(objArray8, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider8.Add(type15, (object) valueTargetProvider8);
        xamlServiceProvider8.Add(typeof (IReferenceProvider), obj14);
        Type type16 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver8 = new XmlNamespaceResolver();
        namespaceResolver8.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver8.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver8.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver8 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver8, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider8.Add(type16, (object) xamlTypeResolver8);
        xamlServiceProvider8.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(33, 25)));
        BindingBase bindingBase6 = ((IMarkupExtension<BindingBase>) bindingExtension11).ProvideValue((IServiceProvider) xamlServiceProvider8);
        ((BindableObject) frame).SetBinding(VisualElement.BackgroundColorProperty, bindingBase6);
        gestureRecognizer.Tapped += new System.EventHandler(syncTodoistPage.Login);
        ((View) frame).GestureRecognizers.Add((IGestureRecognizer) gestureRecognizer);
        ((BindableObject) stackLayout1).SetValue(View.MarginProperty, (object) new Thickness(18.0, 10.0, 18.0, 10.0));
        ((BindableObject) label2).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        Label label4 = label2;
        BindableProperty fontSizeProperty = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
        Type type17 = typeof (IProvideValueTarget);
        object[] objArray9 = new object[0 + 7];
        objArray9[0] = (object) label2;
        objArray9[1] = (object) stackLayout1;
        objArray9[2] = (object) frame;
        objArray9[3] = (object) stackLayout2;
        objArray9[4] = (object) stackLayout4;
        objArray9[5] = (object) scrollView;
        objArray9[6] = (object) syncTodoistPage;
        SimpleValueTargetProvider valueTargetProvider9;
        object obj15 = (object) (valueTargetProvider9 = new SimpleValueTargetProvider(objArray9, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider9.Add(type17, (object) valueTargetProvider9);
        xamlServiceProvider9.Add(typeof (IReferenceProvider), obj15);
        Type type18 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver9 = new XmlNamespaceResolver();
        namespaceResolver9.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver9.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver9.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver9 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver9, typeof (SyncTodoistPage).GetTypeInfo().Assembly);
        xamlServiceProvider9.Add(type18, (object) xamlTypeResolver9);
        xamlServiceProvider9.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(37, 33)));
        object obj16 = ((IExtendedTypeConverter) fontSizeConverter).ConvertFromInvariantString("24", (IServiceProvider) xamlServiceProvider9);
        ((BindableObject) label4).SetValue(fontSizeProperty, obj16);
        ((BindableObject) label2).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        ((BindableObject) label2).SetValue(Label.TextProperty, (object) "Connect");
        ((Layout<View>) stackLayout1).Children.Add((View) label2);
        ((BindableObject) frame).SetValue(ContentView.ContentProperty, (object) stackLayout1);
        ((Layout<View>) stackLayout2).Children.Add((View) frame);
        bindingExtension7.Path = "isRunning";
        BindingBase bindingBase7 = ((IMarkupExtension<BindingBase>) bindingExtension7).ProvideValue((IServiceProvider) null);
        ((BindableObject) activityIndicator).SetBinding(ActivityIndicator.IsRunningProperty, bindingBase7);
        bindingExtension8.Path = "isRunning";
        BindingBase bindingBase8 = ((IMarkupExtension<BindingBase>) bindingExtension8).ProvideValue((IServiceProvider) null);
        ((BindableObject) activityIndicator).SetBinding(VisualElement.IsVisibleProperty, bindingBase8);
        ((BindableObject) activityIndicator).SetValue(View.MarginProperty, (object) new Thickness(0.0, 24.0, 0.0, 0.0));
        ((Layout<View>) stackLayout2).Children.Add((View) activityIndicator);
        ((Layout<View>) stackLayout4).Children.Add((View) stackLayout2);
        bindingExtension9.Path = "isConnected";
        BindingBase bindingBase9 = ((IMarkupExtension<BindingBase>) bindingExtension9).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout3).SetBinding(VisualElement.IsVisibleProperty, bindingBase9);
        ((BindableObject) label3).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        ((BindableObject) label3).SetValue(Label.TextProperty, (object) "You are connectd to Todoist, your homework will be synced everytime SCIEToday updates from CMS.");
        ((Layout<View>) stackLayout3).Children.Add((View) label3);
        ((Layout<View>) stackLayout4).Children.Add((View) stackLayout3);
        scrollView.Content = (View) stackLayout4;
        ((BindableObject) syncTodoistPage).SetValue(ContentPage.ContentProperty, (object) scrollView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<SyncTodoistPage>(this, typeof (SyncTodoistPage));
    }
  }
}
