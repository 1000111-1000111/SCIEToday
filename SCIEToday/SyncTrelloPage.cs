// Decompiled with JetBrains decompiler
// Type: SCIEToday.SyncTrelloPage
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
  [XamlFilePath("SyncTrelloPage.xaml")]
  public class SyncTrelloPage : ContentPage
  {
    private SyncTrelloPageViewModel viewmodel;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private Picker boardpicker;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private Picker listpicker;

    public SyncTrelloPage()
    {
      this.InitializeComponent();
      this.viewmodel = new SyncTrelloPageViewModel(this);
      ((BindableObject) this).BindingContext = (object) this.viewmodel;
      this.boardpicker.SelectedIndexChanged += new System.EventHandler(this.viewmodel.OnPickerChangeValue);
    }

    private async void Login(object sender, EventArgs e)
    {
      SyncTrelloPage syncTrelloPage = this;
      await ((NavigableElement) syncTrelloPage).Navigation.PushModalAsync((Page) new SyncTrelloAuthorizationPage(syncTrelloPage.viewmodel));
    }

    public int GetListPickerValue() => this.listpicker.SelectedIndex;

    private void SetSync(object sender, EventArgs e) => this.viewmodel.SetSync();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (SyncTrelloPage).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "SyncTrelloPage.xaml",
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
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension1 = new StaticResourceExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        StaticResourceExtension resourceExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension2 = new StaticResourceExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        AppThemeBindingExtension bindingExtension1;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension1 = new AppThemeBindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 7, 5);
        ImageResourceExtension resourceExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension3 = new ImageResourceExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 25);
        Image image;
        VisualDiagnostics.RegisterSourceInfo((object) (image = new Image()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 18);
        BindingExtension bindingExtension2;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension2 = new BindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 30);
        Label label1;
        VisualDiagnostics.RegisterSourceInfo((object) (label1 = new Label()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 17, 22);
        BindingExtension bindingExtension3;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension3 = new BindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 50);
        Picker picker1;
        VisualDiagnostics.RegisterSourceInfo((object) (picker1 = new Picker()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 18, 22);
        Label label2;
        VisualDiagnostics.RegisterSourceInfo((object) (label2 = new Label()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 22);
        BindingExtension bindingExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension4 = new BindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 20, 49);
        Picker picker2;
        VisualDiagnostics.RegisterSourceInfo((object) (picker2 = new Picker()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 20, 22);
        TapGestureRecognizer gestureRecognizer1;
        VisualDiagnostics.RegisterSourceInfo((object) (gestureRecognizer1 = new TapGestureRecognizer()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 32, 30);
        Label label3;
        VisualDiagnostics.RegisterSourceInfo((object) (label3 = new Label()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 25, 30);
        StackLayout stackLayout1;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout1 = new StackLayout()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 24, 26);
        Frame frame1;
        VisualDiagnostics.RegisterSourceInfo((object) (frame1 = new Frame()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 21, 22);
        StackLayout stackLayout2;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout2 = new StackLayout()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 18);
        BooleanConverter booleanConverter1;
        VisualDiagnostics.RegisterSourceInfo((object) (booleanConverter1 = new BooleanConverter()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 36, 30);
        BindingExtension bindingExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension5 = new BindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 36, 30);
        Label label4;
        VisualDiagnostics.RegisterSourceInfo((object) (label4 = new Label()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 37, 22);
        StaticResourceExtension resourceExtension4;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension4 = new StaticResourceExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 40, 29);
        StaticResourceExtension resourceExtension5;
        VisualDiagnostics.RegisterSourceInfo((object) (resourceExtension5 = new StaticResourceExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 40, 29);
        AppThemeBindingExtension bindingExtension6;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension6 = new AppThemeBindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 40, 29);
        BindingExtension bindingExtension7;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension7 = new BindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 41, 37);
        TapGestureRecognizer gestureRecognizer2;
        VisualDiagnostics.RegisterSourceInfo((object) (gestureRecognizer2 = new TapGestureRecognizer()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 51, 26);
        Label label5;
        VisualDiagnostics.RegisterSourceInfo((object) (label5 = new Label()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 44, 30);
        StackLayout stackLayout3;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout3 = new StackLayout()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 43, 26);
        Frame frame2;
        VisualDiagnostics.RegisterSourceInfo((object) (frame2 = new Frame()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 39, 22);
        BindingExtension bindingExtension8;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension8 = new BindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 54, 41);
        BindingExtension bindingExtension9;
        VisualDiagnostics.RegisterSourceInfo((object) (bindingExtension9 = new BindingExtension()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 54, 73);
        ActivityIndicator activityIndicator;
        VisualDiagnostics.RegisterSourceInfo((object) (activityIndicator = new ActivityIndicator()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 54, 23);
        StackLayout stackLayout4;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout4 = new StackLayout()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 36, 18);
        StackLayout stackLayout5;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout5 = new StackLayout()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 14);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 10, 10);
        SyncTrelloPage syncTrelloPage;
        VisualDiagnostics.RegisterSourceInfo((object) (syncTrelloPage = this), new Uri("SyncTrelloPage.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) syncTrelloPage) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) syncTrelloPage, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("boardpicker", (object) picker1);
        if (((Element) picker1).StyleId == null)
          ((Element) picker1).StyleId = "boardpicker";
        ((INameScope) nameScope).RegisterName("listpicker", (object) picker2);
        if (((Element) picker2).StyleId == null)
          ((Element) picker2).StyleId = "listpicker";
        this.boardpicker = picker1;
        this.listpicker = picker2;
        ((BindableObject) syncTrelloPage).SetValue(Page.TitleProperty, (object) "Trello");
        resourceExtension1.Key = "LightBaseColor";
        StaticResourceExtension resourceExtension6 = resourceExtension1;
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 2];
        objArray1[0] = (object) bindingExtension1;
        objArray1[1] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        object obj2 = ((IMarkupExtension) resourceExtension6).ProvideValue((IServiceProvider) xamlServiceProvider1);
        bindingExtension1.Light = obj2;
        resourceExtension2.Key = "DarkBaseColor";
        StaticResourceExtension resourceExtension7 = resourceExtension2;
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 2];
        objArray2[0] = (object) bindingExtension1;
        objArray2[1] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        object obj4 = ((IMarkupExtension) resourceExtension7).ProvideValue((IServiceProvider) xamlServiceProvider2);
        bindingExtension1.Dark = obj4;
        AppThemeBindingExtension bindingExtension10 = bindingExtension1;
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 1];
        objArray3[0] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(7, 5)));
        BindingBase bindingBase1 = ((IMarkupExtension<BindingBase>) bindingExtension10).ProvideValue((IServiceProvider) xamlServiceProvider3);
        ((BindableObject) syncTrelloPage).SetBinding(VisualElement.BackgroundColorProperty, bindingBase1);
        ((BindableObject) scrollView).SetValue(ScrollView.VerticalScrollBarVisibilityProperty, (object) (ScrollBarVisibility) 2);
        ((BindableObject) stackLayout5).SetValue(View.MarginProperty, (object) new Thickness(26.0, 32.0, 26.0, 16.0));
        ((BindableObject) image).SetValue(VisualElement.HeightRequestProperty, (object) 180.0);
        resourceExtension3.Source = "SCIEToday.Images.Logo.TrelloIcon.png";
        ImageResourceExtension resourceExtension8 = resourceExtension3;
        XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
        Type type7 = typeof (IProvideValueTarget);
        object[] objArray4 = new object[0 + 4];
        objArray4[0] = (object) image;
        objArray4[1] = (object) stackLayout5;
        objArray4[2] = (object) scrollView;
        objArray4[3] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider4;
        object obj6 = (object) (valueTargetProvider4 = new SimpleValueTargetProvider(objArray4, (object) Image.SourceProperty, (INameScope) nameScope));
        xamlServiceProvider4.Add(type7, (object) valueTargetProvider4);
        xamlServiceProvider4.Add(typeof (IReferenceProvider), obj6);
        Type type8 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver4 = new XmlNamespaceResolver();
        namespaceResolver4.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver4.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver4 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver4, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider4.Add(type8, (object) xamlTypeResolver4);
        xamlServiceProvider4.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(13, 25)));
        object obj7 = ((IMarkupExtension) resourceExtension8).ProvideValue((IServiceProvider) xamlServiceProvider4);
        image.Source = (ImageSource) obj7;
        ((BindableObject) image).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.CenterAndExpand);
        ((BindableObject) image).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.Start);
        ((Layout<View>) stackLayout5).Children.Add((View) image);
        bindingExtension2.Path = "isConnected";
        BindingBase bindingBase2 = ((IMarkupExtension<BindingBase>) bindingExtension2).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout2).SetBinding(VisualElement.IsVisibleProperty, bindingBase2);
        ((BindableObject) label1).SetValue(Label.TextProperty, (object) "Board");
        ((Layout<View>) stackLayout2).Children.Add((View) label1);
        bindingExtension3.Path = "boards";
        BindingBase bindingBase3 = ((IMarkupExtension<BindingBase>) bindingExtension3).ProvideValue((IServiceProvider) null);
        ((BindableObject) picker1).SetBinding(Picker.ItemsSourceProperty, bindingBase3);
        ((Layout<View>) stackLayout2).Children.Add((View) picker1);
        ((BindableObject) label2).SetValue(Label.TextProperty, (object) "List");
        ((Layout<View>) stackLayout2).Children.Add((View) label2);
        bindingExtension4.Path = "lists";
        BindingBase bindingBase4 = ((IMarkupExtension<BindingBase>) bindingExtension4).ProvideValue((IServiceProvider) null);
        ((BindableObject) picker2).SetBinding(Picker.ItemsSourceProperty, bindingBase4);
        ((Layout<View>) stackLayout2).Children.Add((View) picker2);
        ((BindableObject) frame1).SetValue(View.MarginProperty, (object) new Thickness(0.0, 32.0, 0.0, 0.0));
        ((BindableObject) frame1).SetValue(Layout.PaddingProperty, (object) new Thickness(0.0));
        ((BindableObject) frame1).SetValue(Frame.HasShadowProperty, (object) false);
        ((BindableObject) frame1).SetValue(Frame.CornerRadiusProperty, (object) 8f);
        gestureRecognizer1.Tapped += new System.EventHandler(syncTrelloPage.SetSync);
        ((View) frame1).GestureRecognizers.Add((IGestureRecognizer) gestureRecognizer1);
        ((BindableObject) stackLayout1).SetValue(View.MarginProperty, (object) new Thickness(18.0, 10.0, 18.0, 10.0));
        ((BindableObject) label3).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        Label label6 = label3;
        BindableProperty fontSizeProperty1 = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter1 = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
        Type type9 = typeof (IProvideValueTarget);
        object[] objArray5 = new object[0 + 7];
        objArray5[0] = (object) label3;
        objArray5[1] = (object) stackLayout1;
        objArray5[2] = (object) frame1;
        objArray5[3] = (object) stackLayout2;
        objArray5[4] = (object) stackLayout5;
        objArray5[5] = (object) scrollView;
        objArray5[6] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider5;
        object obj8 = (object) (valueTargetProvider5 = new SimpleValueTargetProvider(objArray5, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider5.Add(type9, (object) valueTargetProvider5);
        xamlServiceProvider5.Add(typeof (IReferenceProvider), obj8);
        Type type10 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver5 = new XmlNamespaceResolver();
        namespaceResolver5.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver5.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver5 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver5, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider5.Add(type10, (object) xamlTypeResolver5);
        xamlServiceProvider5.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(27, 33)));
        object obj9 = ((IExtendedTypeConverter) fontSizeConverter1).ConvertFromInvariantString("24", (IServiceProvider) xamlServiceProvider5);
        ((BindableObject) label6).SetValue(fontSizeProperty1, obj9);
        ((BindableObject) label3).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        ((BindableObject) label3).SetValue(Label.TextProperty, (object) "Set Sync Location");
        ((Layout<View>) stackLayout1).Children.Add((View) label3);
        ((BindableObject) frame1).SetValue(ContentView.ContentProperty, (object) stackLayout1);
        ((Layout<View>) stackLayout2).Children.Add((View) frame1);
        ((Layout<View>) stackLayout5).Children.Add((View) stackLayout2);
        BooleanConverter booleanConverter2 = booleanConverter1;
        XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
        Type type11 = typeof (IProvideValueTarget);
        object[] objArray6 = new object[0 + 5];
        objArray6[0] = (object) bindingExtension5;
        objArray6[1] = (object) stackLayout4;
        objArray6[2] = (object) stackLayout5;
        objArray6[3] = (object) scrollView;
        objArray6[4] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider6;
        object obj10 = (object) (valueTargetProvider6 = new SimpleValueTargetProvider(objArray6, (object) typeof (BindingExtension).GetRuntimeProperty("Converter"), (INameScope) nameScope));
        xamlServiceProvider6.Add(type11, (object) valueTargetProvider6);
        xamlServiceProvider6.Add(typeof (IReferenceProvider), obj10);
        Type type12 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver6 = new XmlNamespaceResolver();
        namespaceResolver6.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver6.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver6 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver6, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider6.Add(type12, (object) xamlTypeResolver6);
        xamlServiceProvider6.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(36, 30)));
        object obj11 = ((IMarkupExtension) booleanConverter2).ProvideValue((IServiceProvider) xamlServiceProvider6);
        bindingExtension5.Converter = (IValueConverter) obj11;
        bindingExtension5.Path = "isConnected";
        BindingBase bindingBase5 = ((IMarkupExtension<BindingBase>) bindingExtension5).ProvideValue((IServiceProvider) null);
        ((BindableObject) stackLayout4).SetBinding(VisualElement.IsVisibleProperty, bindingBase5);
        ((BindableObject) label4).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        ((BindableObject) label4).SetValue(Label.TextProperty, (object) "Authorize with your Trello account");
        ((Layout<View>) stackLayout4).Children.Add((View) label4);
        ((BindableObject) frame2).SetValue(View.MarginProperty, (object) new Thickness(0.0, 32.0, 0.0, 0.0));
        resourceExtension4.Key = "LightPrimaryColor";
        StaticResourceExtension resourceExtension9 = resourceExtension4;
        XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
        Type type13 = typeof (IProvideValueTarget);
        object[] objArray7 = new object[0 + 6];
        objArray7[0] = (object) bindingExtension6;
        objArray7[1] = (object) frame2;
        objArray7[2] = (object) stackLayout4;
        objArray7[3] = (object) stackLayout5;
        objArray7[4] = (object) scrollView;
        objArray7[5] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider7;
        object obj12 = (object) (valueTargetProvider7 = new SimpleValueTargetProvider(objArray7, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Light"), (INameScope) nameScope));
        xamlServiceProvider7.Add(type13, (object) valueTargetProvider7);
        xamlServiceProvider7.Add(typeof (IReferenceProvider), obj12);
        Type type14 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver7 = new XmlNamespaceResolver();
        namespaceResolver7.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver7.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver7 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver7, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider7.Add(type14, (object) xamlTypeResolver7);
        xamlServiceProvider7.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(40, 29)));
        object obj13 = ((IMarkupExtension) resourceExtension9).ProvideValue((IServiceProvider) xamlServiceProvider7);
        bindingExtension6.Light = obj13;
        resourceExtension5.Key = "DarkBackgroundColor";
        StaticResourceExtension resourceExtension10 = resourceExtension5;
        XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
        Type type15 = typeof (IProvideValueTarget);
        object[] objArray8 = new object[0 + 6];
        objArray8[0] = (object) bindingExtension6;
        objArray8[1] = (object) frame2;
        objArray8[2] = (object) stackLayout4;
        objArray8[3] = (object) stackLayout5;
        objArray8[4] = (object) scrollView;
        objArray8[5] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider8;
        object obj14 = (object) (valueTargetProvider8 = new SimpleValueTargetProvider(objArray8, (object) typeof (AppThemeBindingExtension).GetRuntimeProperty("Dark"), (INameScope) nameScope));
        xamlServiceProvider8.Add(type15, (object) valueTargetProvider8);
        xamlServiceProvider8.Add(typeof (IReferenceProvider), obj14);
        Type type16 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver8 = new XmlNamespaceResolver();
        namespaceResolver8.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver8.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver8 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver8, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider8.Add(type16, (object) xamlTypeResolver8);
        xamlServiceProvider8.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(40, 29)));
        object obj15 = ((IMarkupExtension) resourceExtension10).ProvideValue((IServiceProvider) xamlServiceProvider8);
        bindingExtension6.Dark = obj15;
        AppThemeBindingExtension bindingExtension11 = bindingExtension6;
        XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
        Type type17 = typeof (IProvideValueTarget);
        object[] objArray9 = new object[0 + 5];
        objArray9[0] = (object) frame2;
        objArray9[1] = (object) stackLayout4;
        objArray9[2] = (object) stackLayout5;
        objArray9[3] = (object) scrollView;
        objArray9[4] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider9;
        object obj16 = (object) (valueTargetProvider9 = new SimpleValueTargetProvider(objArray9, (object) VisualElement.BackgroundColorProperty, (INameScope) nameScope));
        xamlServiceProvider9.Add(type17, (object) valueTargetProvider9);
        xamlServiceProvider9.Add(typeof (IReferenceProvider), obj16);
        Type type18 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver9 = new XmlNamespaceResolver();
        namespaceResolver9.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver9.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver9 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver9, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider9.Add(type18, (object) xamlTypeResolver9);
        xamlServiceProvider9.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(40, 29)));
        BindingBase bindingBase6 = ((IMarkupExtension<BindingBase>) bindingExtension11).ProvideValue((IServiceProvider) xamlServiceProvider9);
        ((BindableObject) frame2).SetBinding(VisualElement.BackgroundColorProperty, bindingBase6);
        ((BindableObject) frame2).SetValue(Layout.PaddingProperty, (object) new Thickness(0.0));
        bindingExtension7.Path = "login";
        BindingBase bindingBase7 = ((IMarkupExtension<BindingBase>) bindingExtension7).ProvideValue((IServiceProvider) null);
        ((BindableObject) frame2).SetBinding(VisualElement.IsVisibleProperty, bindingBase7);
        ((BindableObject) frame2).SetValue(Frame.HasShadowProperty, (object) false);
        ((BindableObject) frame2).SetValue(Frame.CornerRadiusProperty, (object) 8f);
        gestureRecognizer2.Tapped += new System.EventHandler(syncTrelloPage.Login);
        ((View) frame2).GestureRecognizers.Add((IGestureRecognizer) gestureRecognizer2);
        ((BindableObject) stackLayout3).SetValue(View.MarginProperty, (object) new Thickness(18.0, 10.0, 18.0, 10.0));
        ((BindableObject) label5).SetValue(Label.HorizontalTextAlignmentProperty, new TextAlignmentConverter().ConvertFromInvariantString("Center"));
        Label label7 = label5;
        BindableProperty fontSizeProperty2 = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
        Type type19 = typeof (IProvideValueTarget);
        object[] objArray10 = new object[0 + 7];
        objArray10[0] = (object) label5;
        objArray10[1] = (object) stackLayout3;
        objArray10[2] = (object) frame2;
        objArray10[3] = (object) stackLayout4;
        objArray10[4] = (object) stackLayout5;
        objArray10[5] = (object) scrollView;
        objArray10[6] = (object) syncTrelloPage;
        SimpleValueTargetProvider valueTargetProvider10;
        object obj17 = (object) (valueTargetProvider10 = new SimpleValueTargetProvider(objArray10, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider10.Add(type19, (object) valueTargetProvider10);
        xamlServiceProvider10.Add(typeof (IReferenceProvider), obj17);
        Type type20 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver10 = new XmlNamespaceResolver();
        namespaceResolver10.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver10.Add("local", "clr-namespace:SCIEToday;assembly=SCIEToday");
        XamlTypeResolver xamlTypeResolver10 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver10, typeof (SyncTrelloPage).GetTypeInfo().Assembly);
        xamlServiceProvider10.Add(type20, (object) xamlTypeResolver10);
        xamlServiceProvider10.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(46, 33)));
        object obj18 = ((IExtendedTypeConverter) fontSizeConverter2).ConvertFromInvariantString("24", (IServiceProvider) xamlServiceProvider10);
        ((BindableObject) label7).SetValue(fontSizeProperty2, obj18);
        ((BindableObject) label5).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        ((BindableObject) label5).SetValue(Label.TextProperty, (object) "Authorize");
        ((Layout<View>) stackLayout3).Children.Add((View) label5);
        ((BindableObject) frame2).SetValue(ContentView.ContentProperty, (object) stackLayout3);
        ((Layout<View>) stackLayout4).Children.Add((View) frame2);
        bindingExtension8.Path = "isRunning";
        BindingBase bindingBase8 = ((IMarkupExtension<BindingBase>) bindingExtension8).ProvideValue((IServiceProvider) null);
        ((BindableObject) activityIndicator).SetBinding(ActivityIndicator.IsRunningProperty, bindingBase8);
        bindingExtension9.Path = "isRunning";
        BindingBase bindingBase9 = ((IMarkupExtension<BindingBase>) bindingExtension9).ProvideValue((IServiceProvider) null);
        ((BindableObject) activityIndicator).SetBinding(VisualElement.IsVisibleProperty, bindingBase9);
        ((BindableObject) activityIndicator).SetValue(View.MarginProperty, (object) new Thickness(0.0, 24.0, 0.0, 0.0));
        ((Layout<View>) stackLayout4).Children.Add((View) activityIndicator);
        ((Layout<View>) stackLayout5).Children.Add((View) stackLayout4);
        scrollView.Content = (View) stackLayout5;
        ((BindableObject) syncTrelloPage).SetValue(ContentPage.ContentProperty, (object) scrollView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<SyncTrelloPage>(this, typeof (SyncTrelloPage));
      this.boardpicker = NameScopeExtensions.FindByName<Picker>((Element) this, "boardpicker");
      this.listpicker = NameScopeExtensions.FindByName<Picker>((Element) this, "listpicker");
    }
  }
}
