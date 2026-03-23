// Decompiled with JetBrains decompiler
// Type: SCIEToday.LeaveEmailPage
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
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
  [XamlFilePath("LeaveEmailPage.xaml")]
  public class LeaveEmailPage : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private DatePicker Date;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private Picker Duration;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private ActivityIndicator loadingStatus;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private Frame SendButton;

    public LeaveEmailPage()
    {
      this.InitializeComponent();
      this.Duration.ItemsSource = (IList) new List<int>()
      {
        0,
        1,
        2
      };
      this.Duration.SelectedIndex = 0;
    }

    private async void Send(object sender, EventArgs e)
    {
      LeaveEmail email = new LeaveEmail();
      email.day = this.Date.Date;
      email.duration = this.Duration.SelectedIndex;
      email.sid = "s" + MainProgram.Profile.Number;
      email.name = MainProgram.Profile.Name;
      email.sirname = MainProgram.Profile.FullName.Split(' ', StringSplitOptions.None)[0];
      ((VisualElement) this.SendButton).IsVisible = false;
      ((VisualElement) this.loadingStatus).IsVisible = true;
      string message = await HttpManager.SendLeaveEmail(email);
      MainProgram.mainPage.Notification(message);
      ((VisualElement) this.SendButton).IsVisible = true;
      ((VisualElement) this.loadingStatus).IsVisible = false;
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (LeaveEmailPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "LeaveEmailPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 5);
        Label label1;
        VisualDiagnostics.RegisterSourceInfo((object) (label1 = new Label()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 18);
        DatePicker datePicker;
        VisualDiagnostics.RegisterSourceInfo((object) (datePicker = new DatePicker()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 15, 18);
        Picker picker;
        VisualDiagnostics.RegisterSourceInfo((object) (picker = new Picker()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 18);
        ActivityIndicator activityIndicator;
        VisualDiagnostics.RegisterSourceInfo((object) (activityIndicator = new ActivityIndicator()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 18);
        StaticResourceExtension resourceExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension3 = new StaticResourceExtension()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 22, 25);
        StaticResourceExtension resourceExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension4 = new StaticResourceExtension()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 22, 25);
        AppThemeBindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new AppThemeBindingExtension()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 22, 25);
        TapGestureRecognizer gestureRecognizer;
        VisualDiagnostics.RegisterSourceInfo((object) (gestureRecognizer = new TapGestureRecognizer()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 26);
        Label label2;
        VisualDiagnostics.RegisterSourceInfo((object) (label2 = new Label()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 30);
        StackLayout stackLayout1;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout1 = new StackLayout()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 23, 26);
        Frame frame;
        VisualDiagnostics.RegisterSourceInfo((object) (frame = new Frame()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 18);
        StackLayout stackLayout2;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout2 = new StackLayout()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 14);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 10);
        LeaveEmailPage leaveEmailPage;
        VisualDiagnostics.RegisterSourceInfo((object) (leaveEmailPage = this), new Uri("LeaveEmailPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) leaveEmailPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) leaveEmailPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("Date", (object) datePicker);
        if (((Element) datePicker).StyleId == null)
          ((Element) datePicker).StyleId = "Date";
        ((INameScope) nameScope).RegisterName("Duration", (object) picker);
        if (((Element) picker).StyleId == null)
          ((Element) picker).StyleId = "Duration";
        ((INameScope) nameScope).RegisterName("loadingStatus", (object) activityIndicator);
        if (((Element) activityIndicator).StyleId == null)
          ((Element) activityIndicator).StyleId = "loadingStatus";
        ((INameScope) nameScope).RegisterName("SendButton", (object) frame);
        if (((Element) frame).StyleId == null)
          ((Element) frame).StyleId = "SendButton";
        this.Date = datePicker;
        this.Duration = picker;
        this.loadingStatus = activityIndicator;
        this.SendButton = frame;
        ((BindableObject) leaveEmailPage).SetValue(Page.ModalPresentationStyleProperty, (object) (UIModalPresentationStyle) 1);
        ((BindableObject) leaveEmailPage).SetValue(Page.UseSafeAreaProperty, (object) true);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension5 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(9, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension5).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension6 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(9, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension6).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension3 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(9, 5)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) leaveEmailPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) leaveEmailPage).SetValue(Page.TitleProperty, (object) "EmailSend");
        ((BindableObject) stackLayout2).SetValue(View.MarginProperty, (object) new Thickness(24.0));
        ((BindableObject) stackLayout2).SetValue(StackLayout.SpacingProperty, (object) 8.0);
        Label label3 = label1;
        BindableProperty fontSizeProperty1 = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter1 = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
        Type type7 = typeof (IProvideValueTarget);
        object[] objArray4 = new object[0 + 4];
        objArray4[0] = (object) label1;
        objArray4[1] = (object) stackLayout2;
        objArray4[2] = (object) scrollView;
        objArray4[3] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider4;
        object obj6 = (object) (valueTargetProvider4 = new SimpleValueTargetProvider(objArray4, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider4.Add(type7, (object) valueTargetProvider4);
        xamlServiceProvider4.Add(typeof (IReferenceProvider), obj6);
        Type type8 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver4 = new XmlNamespaceResolver();
        namespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver4.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver4 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver4, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider4.Add(type8, (object) xamlTypeResolver4);
        xamlServiceProvider4.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 24)));
        object obj7 = ((IExtendedTypeConverter) fontSizeConverter1).ConvertFromInvariantString("32", (IServiceProvider) xamlServiceProvider4);
        ((BindableObject) label3).SetValue(fontSizeProperty1, obj7);
        ((BindableObject) label1).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        ((BindableObject) label1).SetValue(Label.TextProperty, (object) "Apply for leave");
        ((Layout<View>) stackLayout2).Children.Add((View) label1);
        ((Layout<View>) stackLayout2).Children.Add((View) datePicker);
        ((Layout<View>) stackLayout2).Children.Add((View) picker);
        ((BindableObject) activityIndicator).SetValue(VisualElement.IsVisibleProperty, new VisualElement.VisibilityConverter().ConvertFromInvariantString("False"));
        ((BindableObject) activityIndicator).SetValue(ActivityIndicator.IsRunningProperty, (object) true);
        ((Layout<View>) stackLayout2).Children.Add((View) activityIndicator);
        ((BindableObject) frame).SetValue(View.MarginProperty, (object) new Thickness(0.0, 32.0, 0.0, 0.0));
        ((BindableObject) frame).SetValue(Layout.PaddingProperty, (object) new Thickness(0.0));
        ((BindableObject) frame).SetValue(Frame.HasShadowProperty, (object) false);
        ((BindableObject) frame).SetValue(Frame.CornerRadiusProperty, (object) 8f);
        resourceExtension3.Key = "LightPrimaryColor";
        StaticResourceExtension resourceExtension7 = resourceExtension3;
        XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
        Type type9 = typeof (IProvideValueTarget);
        object[] objArray5 = new object[0 + 5];
        objArray5[0] = (object) bindingExtension2;
        objArray5[1] = (object) frame;
        objArray5[2] = (object) stackLayout2;
        objArray5[3] = (object) scrollView;
        objArray5[4] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider5;
        object obj8 = (object) (valueTargetProvider5 = new SimpleValueTargetProvider(objArray5, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider5.Add(type9, (object) valueTargetProvider5);
        xamlServiceProvider5.Add(typeof (IReferenceProvider), obj8);
        Type type10 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver5 = new XmlNamespaceResolver();
        namespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver5.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver5 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver5, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider5.Add(type10, (object) xamlTypeResolver5);
        xamlServiceProvider5.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(22, 25)));
        object obj9 = ((IMarkupExtension) resourceExtension7).ProvideValue((IServiceProvider) xamlServiceProvider5);
        bindingExtension2.Light = obj9;
        resourceExtension4.Key = "DarkBackgroundColor";
        StaticResourceExtension resourceExtension8 = resourceExtension4;
        XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
        Type type11 = typeof (IProvideValueTarget);
        object[] objArray6 = new object[0 + 5];
        objArray6[0] = (object) bindingExtension2;
        objArray6[1] = (object) frame;
        objArray6[2] = (object) stackLayout2;
        objArray6[3] = (object) scrollView;
        objArray6[4] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider6;
        object obj10 = (object) (valueTargetProvider6 = new SimpleValueTargetProvider(objArray6, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider6.Add(type11, (object) valueTargetProvider6);
        xamlServiceProvider6.Add(typeof (IReferenceProvider), obj10);
        Type type12 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver6 = new XmlNamespaceResolver();
        namespaceResolver6.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver6.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver6 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver6, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider6.Add(type12, (object) xamlTypeResolver6);
        xamlServiceProvider6.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(22, 25)));
        object obj11 = ((IMarkupExtension) resourceExtension8).ProvideValue((IServiceProvider) xamlServiceProvider6);
        bindingExtension2.Dark = obj11;
        AppThemeBindingExtension bindingExtension4 = bindingExtension2;
        XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
        Type type13 = typeof (IProvideValueTarget);
        object[] objArray7 = new object[0 + 4];
        objArray7[0] = (object) frame;
        objArray7[1] = (object) stackLayout2;
        objArray7[2] = (object) scrollView;
        objArray7[3] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider7;
        object obj12 = (object) (valueTargetProvider7 = new SimpleValueTargetProvider(objArray7, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider7.Add(type13, (object) valueTargetProvider7);
        xamlServiceProvider7.Add(typeof (IReferenceProvider), obj12);
        Type type14 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver7 = new XmlNamespaceResolver();
        namespaceResolver7.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver7.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver7 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver7, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider7.Add(type14, (object) xamlTypeResolver7);
        xamlServiceProvider7.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(22, 25)));
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) xamlServiceProvider7);
        ((BindableObject) frame).SetBinding(VisualElement.BackgroundColorProperty, bindingBase2);
        gestureRecognizer.Tapped += new System.EventHandler(leaveEmailPage.Send);
        ((View) frame).GestureRecognizers.Add((IGestureRecognizer) gestureRecognizer);
        ((BindableObject) stackLayout1).SetValue(View.MarginProperty, (object) new Thickness(18.0, 10.0, 18.0, 10.0));
        ((BindableObject) label2).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        Label label4 = label2;
        BindableProperty fontSizeProperty2 = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
        Type type15 = typeof (IProvideValueTarget);
        object[] objArray8 = new object[0 + 6];
        objArray8[0] = (object) label2;
        objArray8[1] = (object) stackLayout1;
        objArray8[2] = (object) frame;
        objArray8[3] = (object) stackLayout2;
        objArray8[4] = (object) scrollView;
        objArray8[5] = (object) leaveEmailPage;
        SimpleValueTargetProvider valueTargetProvider8;
        object obj13 = (object) (valueTargetProvider8 = new SimpleValueTargetProvider(objArray8, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider8.Add(type15, (object) valueTargetProvider8);
        xamlServiceProvider8.Add(typeof (IReferenceProvider), obj13);
        Type type16 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver8 = new XmlNamespaceResolver();
        namespaceResolver8.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver8.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver8 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver8, typeof (LeaveEmailPage).GetTypeInfo().Assembly);
        xamlServiceProvider8.Add(type16, (object) xamlTypeResolver8);
        xamlServiceProvider8.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(26, 33)));
        object obj14 = ((IExtendedTypeConverter) fontSizeConverter2).ConvertFromInvariantString("24", (IServiceProvider) xamlServiceProvider8);
        ((BindableObject) label4).SetValue(fontSizeProperty2, obj14);
        ((BindableObject) label2).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        ((BindableObject) label2).SetValue(Label.TextProperty, (object) "Send");
        ((Layout<View>) stackLayout1).Children.Add((View) label2);
        ((BindableObject) frame).SetValue(ContentView.ContentProperty, (object) stackLayout1);
        ((Layout<View>) stackLayout2).Children.Add((View) frame);
        scrollView.Content = (View) stackLayout2;
        ((BindableObject) leaveEmailPage).SetValue(ContentPage.ContentProperty, (object) scrollView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<LeaveEmailPage>(this, typeof (LeaveEmailPage));
      this.Date = NameScopeExtensions.FindByName<DatePicker>((Element) this, "Date");
      this.Duration = NameScopeExtensions.FindByName<Picker>((Element) this, "Duration");
      this.loadingStatus = NameScopeExtensions.FindByName<ActivityIndicator>((Element) this, "loadingStatus");
      this.SendButton = NameScopeExtensions.FindByName<Frame>((Element) this, "SendButton");
    }
  }
}
