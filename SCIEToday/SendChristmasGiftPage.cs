// Decompiled with JetBrains decompiler
// Type: SCIEToday.SendChristmasGiftPage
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
  [XamlCompilation]
  [XamlFilePath("SendChristmasGiftPage.xaml")]
  public class SendChristmasGiftPage : ContentPage
  {
    public SendChristmasGiftPage()
    {
      this.InitializeComponent();
      ((BindableObject) this).BindingContext = (object) new SendChristmasGiftPageViewModel();
    }

    private void SendGift(object sender, EventArgs e)
    {
      (((BindableObject) this).BindingContext as SendChristmasGiftPageViewModel).Send();
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (SendChristmasGiftPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "SendChristmasGiftPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 8, 14);
        ImageResourceExtension resourceExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension3 = new ImageResourceExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 21);
        Image image;
        VisualDiagnostics.RegisterSourceInfo((object) (image = new Image()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 18);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 57);
        Entry entry;
        VisualDiagnostics.RegisterSourceInfo((object) (entry = new Entry()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 18);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 75);
        Editor editor;
        VisualDiagnostics.RegisterSourceInfo((object) (editor = new Editor()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 18);
        Easing cubicInOut;
        VisualDiagnostics.RegisterSourceInfo((object) (cubicInOut = Easing.CubicInOut), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 24);
        StaticResourceExtension resourceExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension4 = new StaticResourceExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 21, 24);
        StaticResourceExtension resourceExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension5 = new StaticResourceExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 21, 24);
        AppThemeBindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new AppThemeBindingExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 21, 24);
        TapGestureRecognizer gestureRecognizer;
        VisualDiagnostics.RegisterSourceInfo((object) (gestureRecognizer = new TapGestureRecognizer()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 29, 26);
        BindingExtension bindingExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension5 = new BindingExtension()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 27, 28);
        Label label1;
        VisualDiagnostics.RegisterSourceInfo((object) (label1 = new Label()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 22);
        Frame frame;
        VisualDiagnostics.RegisterSourceInfo((object) (frame = new Frame()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 18);
        StackLayout stackLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout = new StackLayout()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 14);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 10);
        SendChristmasGiftPage christmasGiftPage;
        VisualDiagnostics.RegisterSourceInfo((object) (christmasGiftPage = this), new Uri("SendChristmasGiftPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 3, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) christmasGiftPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) christmasGiftPage, (INameScope) nameScope);
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension6 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) christmasGiftPage;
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
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        object obj2 = ((IMarkupExtension) resourceExtension6).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension7 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) christmasGiftPage;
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
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        object obj4 = ((IMarkupExtension) resourceExtension7).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension6 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) christmasGiftPage;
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
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(8, 14)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension6).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) christmasGiftPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) christmasGiftPage).SetValue(Page.TitleProperty, (object) "Send Gift");
        ((BindableObject) stackLayout).SetValue(Layout.PaddingProperty, (object) new Thickness(16.0, 0.0, 16.0, 0.0));
        ((BindableObject) stackLayout).SetValue(StackLayout.SpacingProperty, (object) 24.0);
        resourceExtension3.Source = "SCIEToday.Images.Christmas.gift_icon.png";
        ImageResourceExtension resourceExtension8 = resourceExtension3;
        XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
        Type type7 = typeof (IProvideValueTarget);
        object[] objArray4 = new object[0 + 4];
        objArray4[0] = (object) image;
        objArray4[1] = (object) stackLayout;
        objArray4[2] = (object) scrollView;
        objArray4[3] = (object) christmasGiftPage;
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
        XamlTypeResolver xamlTypeResolver4 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver4, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider4.Add(type8, (object) xamlTypeResolver4);
        xamlServiceProvider4.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(14, 21)));
        object obj7 = ((IMarkupExtension) resourceExtension8).ProvideValue((IServiceProvider) xamlServiceProvider4);
        image.Source = (ImageSource) obj7;
        ((BindableObject) image).SetValue(VisualElement.WidthRequestProperty, (object) 100.0);
        ((Layout<View>) stackLayout).Children.Add((View) image);
        ((BindableObject) entry).SetValue(Entry.PlaceholderProperty, (object) "Recipient (s00000)");
        bindingExtension2.Path = "Recipient";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) entry).SetBinding(Entry.TextProperty, bindingBase2);
        ((Layout<View>) stackLayout).Children.Add((View) entry);
        ((BindableObject) editor).SetValue(VisualElement.HeightRequestProperty, (object) 300.0);
        ((BindableObject) editor).SetValue(Editor.PlaceholderProperty, (object) "Merry Christmas");
        bindingExtension3.Path = "Message";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) editor).SetBinding(Editor.TextProperty, bindingBase3);
        ((Layout<View>) stackLayout).Children.Add((View) editor);
        ((BindableObject) frame).SetValue(TouchEffect.AnimationDurationProperty, (object) 250);
        ((BindableObject) frame).SetValue(TouchEffect.AnimationEasingProperty, (object) cubicInOut);
        ((BindableObject) frame).SetValue(TouchEffect.PressedScaleProperty, (object) 0.9);
        resourceExtension4.Key = "LightPrimaryColor";
        StaticResourceExtension resourceExtension9 = resourceExtension4;
        XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
        Type type9 = typeof (IProvideValueTarget);
        object[] objArray5 = new object[0 + 5];
        objArray5[0] = (object) bindingExtension4;
        objArray5[1] = (object) frame;
        objArray5[2] = (object) stackLayout;
        objArray5[3] = (object) scrollView;
        objArray5[4] = (object) christmasGiftPage;
        SimpleValueTargetProvider valueTargetProvider5;
        object obj8 = (object) (valueTargetProvider5 = new SimpleValueTargetProvider(objArray5, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider5.Add(type9, (object) valueTargetProvider5);
        xamlServiceProvider5.Add(typeof (IReferenceProvider), obj8);
        Type type10 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver5 = new XmlNamespaceResolver();
        namespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver5.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver5.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver5 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver5, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider5.Add(type10, (object) xamlTypeResolver5);
        xamlServiceProvider5.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(21, 24)));
        object obj9 = ((IMarkupExtension) resourceExtension9).ProvideValue((IServiceProvider) xamlServiceProvider5);
        bindingExtension4.Light = obj9;
        resourceExtension5.Key = "DarkBackgroundColor";
        StaticResourceExtension resourceExtension10 = resourceExtension5;
        XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
        Type type11 = typeof (IProvideValueTarget);
        object[] objArray6 = new object[0 + 5];
        objArray6[0] = (object) bindingExtension4;
        objArray6[1] = (object) frame;
        objArray6[2] = (object) stackLayout;
        objArray6[3] = (object) scrollView;
        objArray6[4] = (object) christmasGiftPage;
        SimpleValueTargetProvider valueTargetProvider6;
        object obj10 = (object) (valueTargetProvider6 = new SimpleValueTargetProvider(objArray6, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider6.Add(type11, (object) valueTargetProvider6);
        xamlServiceProvider6.Add(typeof (IReferenceProvider), obj10);
        Type type12 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver6 = new XmlNamespaceResolver();
        namespaceResolver6.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver6.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver6.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver6 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver6, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider6.Add(type12, (object) xamlTypeResolver6);
        xamlServiceProvider6.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(21, 24)));
        object obj11 = ((IMarkupExtension) resourceExtension10).ProvideValue((IServiceProvider) xamlServiceProvider6);
        bindingExtension4.Dark = obj11;
        AppThemeBindingExtension bindingExtension7 = bindingExtension4;
        XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
        Type type13 = typeof (IProvideValueTarget);
        object[] objArray7 = new object[0 + 4];
        objArray7[0] = (object) frame;
        objArray7[1] = (object) stackLayout;
        objArray7[2] = (object) scrollView;
        objArray7[3] = (object) christmasGiftPage;
        SimpleValueTargetProvider valueTargetProvider7;
        object obj12 = (object) (valueTargetProvider7 = new SimpleValueTargetProvider(objArray7, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider7.Add(type13, (object) valueTargetProvider7);
        xamlServiceProvider7.Add(typeof (IReferenceProvider), obj12);
        Type type14 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver7 = new XmlNamespaceResolver();
        namespaceResolver7.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver7.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver7.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver7 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver7, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider7.Add(type14, (object) xamlTypeResolver7);
        xamlServiceProvider7.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(21, 24)));
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension7).ProvideValue((IServiceProvider) xamlServiceProvider7);
        ((BindableObject) frame).SetBinding(VisualElement.BackgroundColorProperty, bindingBase4);
        ((BindableObject) frame).SetValue(Layout.PaddingProperty, (object) new Thickness(24.0, 12.0, 24.0, 12.0));
        ((BindableObject) frame).SetValue(Frame.HasShadowProperty, (object) false);
        ((BindableObject) frame).SetValue(Frame.CornerRadiusProperty, (object) 8f);
        gestureRecognizer.Tapped += new System.EventHandler(christmasGiftPage.SendGift);
        ((View) frame).GestureRecognizers.Add((IGestureRecognizer) gestureRecognizer);
        Label label2 = label1;
        BindableProperty fontSizeProperty = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
        Type type15 = typeof (IProvideValueTarget);
        object[] objArray8 = new object[0 + 5];
        objArray8[0] = (object) label1;
        objArray8[1] = (object) frame;
        objArray8[2] = (object) stackLayout;
        objArray8[3] = (object) scrollView;
        objArray8[4] = (object) christmasGiftPage;
        SimpleValueTargetProvider valueTargetProvider8;
        object obj13 = (object) (valueTargetProvider8 = new SimpleValueTargetProvider(objArray8, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider8.Add(type15, (object) valueTargetProvider8);
        xamlServiceProvider8.Add(typeof (IReferenceProvider), obj13);
        Type type16 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver8 = new XmlNamespaceResolver();
        namespaceResolver8.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver8.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        namespaceResolver8.Add("xct", "http://xamarin.com/schemas/2020/toolkit");
        XamlTypeResolver xamlTypeResolver8 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver8, typeof (SendChristmasGiftPage).GetTypeInfo().Assembly);
        xamlServiceProvider8.Add(type16, (object) xamlTypeResolver8);
        xamlServiceProvider8.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(24, 28)));
        object obj14 = ((IExtendedTypeConverter) fontSizeConverter).ConvertFromInvariantString("18", (IServiceProvider) xamlServiceProvider8);
        ((BindableObject) label2).SetValue(fontSizeProperty, obj14);
        ((BindableObject) label1).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        ((BindableObject) label1).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        bindingExtension5.Path = "ButtonMessage";
        BindingBase bindingBase5 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) null);
        ((BindableObject) label1).SetBinding(Label.TextProperty, bindingBase5);
        ((BindableObject) frame).SetValue(ContentView.ContentProperty, (object) label1);
        ((Layout<View>) stackLayout).Children.Add((View) frame);
        scrollView.Content = (View) stackLayout;
        ((BindableObject) christmasGiftPage).SetValue(ContentPage.ContentProperty, (object) scrollView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<SendChristmasGiftPage>(this, typeof (SendChristmasGiftPage));
    }
  }
}
