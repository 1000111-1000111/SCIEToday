// Decompiled with JetBrains decompiler
// Type: SCIEToday.MailLeave
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;
using Xamarin.Forms.Shapes;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlFilePath("MailLeave.xaml")]
  public class MailLeave : ContentPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private Label EmailTime;
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private WebView wv;

    public MailLeave()
    {
      this.InitializeComponent();
      using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SCIEToday.Resources.leave.html"))
      {
        using (StreamReader streamReader = new StreamReader(manifestResourceStream))
        {
          string str = streamReader.ReadToEnd().Replace("startTime", DateTime.Now.ToString("yyyy-MM-dd 00:00:00")).Replace("endTime", DateTime.Now.ToString("yyyy-MM-dd 23:59:00")).Replace("receiveName", MainProgram.Profile.Name).Replace("timeSent", DateTime.Now.ToString("yyyy-MM-dd"));
          this.wv.Source = (WebViewSource) new HtmlWebViewSource()
          {
            Html = str
          };
        }
      }
      this.EmailTime.Text = DateTime.Now.ToString("M月d日");
      ((VisualElement) this.wv).IsEnabled = false;
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (MailLeave).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "MailLeave.xaml",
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
        Label label1;
        VisualDiagnostics.RegisterSourceInfo((object) (label1 = new Label()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 11, 18);
        Ellipse ellipse;
        VisualDiagnostics.RegisterSourceInfo((object) (ellipse = new Ellipse()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 15, 30);
        Label label2;
        VisualDiagnostics.RegisterSourceInfo((object) (label2 = new Label()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 19, 30);
        Grid grid;
        VisualDiagnostics.RegisterSourceInfo((object) (grid = new Grid()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 14, 26);
        Label label3;
        VisualDiagnostics.RegisterSourceInfo((object) (label3 = new Label()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 26, 30);
        Label label4;
        VisualDiagnostics.RegisterSourceInfo((object) (label4 = new Label()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 27, 30);
        StackLayout stackLayout1;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout1 = new StackLayout()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 25, 26);
        Label label5;
        VisualDiagnostics.RegisterSourceInfo((object) (label5 = new Label()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 30, 30);
        Label label6;
        VisualDiagnostics.RegisterSourceInfo((object) (label6 = new Label()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 30);
        StackLayout stackLayout2;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout2 = new StackLayout()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 29, 26);
        StackLayout stackLayout3;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout3 = new StackLayout()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 13, 22);
        WebView webView;
        VisualDiagnostics.RegisterSourceInfo((object) (webView = new WebView()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 34, 22);
        StackLayout stackLayout4;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout4 = new StackLayout()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 12, 18);
        StackLayout stackLayout5;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout5 = new StackLayout()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 10, 14);
        ScrollView scrollView;
        VisualDiagnostics.RegisterSourceInfo((object) (scrollView = new ScrollView()), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 9, 10);
        MailLeave mailLeave;
        VisualDiagnostics.RegisterSourceInfo((object) (mailLeave = this), new Uri("MailLeave.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) mailLeave) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) mailLeave, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("EmailTime", (object) label5);
        if (((Element) label5).StyleId == null)
          ((Element) label5).StyleId = "EmailTime";
        ((INameScope) nameScope).RegisterName("wv", (object) webView);
        if (((Element) webView).StyleId == null)
          ((Element) webView).StyleId = "wv";
        this.EmailTime = label5;
        this.wv = webView;
        ((BindableObject) mailLeave).SetValue(NavigationPage.PrefersLargeTitlesProperty, (object) false);
        ((BindableObject) mailLeave).SetValue(VisualElement.BackgroundColorProperty, (object) new Color(0.0, 0.0, 0.0, 1.0));
        ((BindableObject) stackLayout5).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) stackLayout5).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) label1).SetValue(View.MarginProperty, (object) new Thickness(16.0, 16.0, 16.0, 24.0));
        ((BindableObject) label1).SetValue(Label.FontAttributesProperty, new FontAttributesConverter().ConvertFromInvariantString("Bold"));
        ((BindableObject) label1).SetValue(Label.TextProperty, (object) "Response to your leave application");
        ((Layout<View>) stackLayout5).Children.Add((View) label1);
        ((BindableObject) stackLayout4).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) stackLayout4).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) stackLayout4).SetValue(VisualElement.BackgroundColorProperty, (object) new Color(0.11764705926179886, 0.11372549086809158, 0.11764705926179886, 1.0));
        ((BindableObject) stackLayout3).SetValue(StackLayout.OrientationProperty, (object) (StackOrientation) 1);
        ((BindableObject) stackLayout3).SetValue(View.MarginProperty, (object) new Thickness(16.0, 16.0, 16.0, 0.0));
        ((BindableObject) stackLayout3).SetValue(StackLayout.SpacingProperty, (object) 12.0);
        ((BindableObject) stackLayout3).SetValue(VisualElement.HeightRequestProperty, (object) 48.0);
        ((BindableObject) ellipse).SetValue(Shape.FillProperty, new BrushTypeConverter().ConvertFromInvariantString("#56318b"));
        ((BindableObject) ellipse).SetValue(Grid.ColumnProperty, (object) 0);
        ((BindableObject) ellipse).SetValue(Grid.RowProperty, (object) 0);
        ((BindableObject) ellipse).SetValue(VisualElement.WidthRequestProperty, (object) 48.0);
        ((BindableObject) ellipse).SetValue(VisualElement.HeightRequestProperty, (object) 48.0);
        ((BindableObject) ellipse).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.Start);
        ((ICollection<View>) grid.Children).Add((View) ellipse);
        ((BindableObject) label2).SetValue(Label.TextProperty, (object) "C");
        ((BindableObject) label2).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.Center);
        ((BindableObject) label2).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.Center);
        ((BindableObject) label2).SetValue(Grid.ColumnProperty, (object) 0);
        ((BindableObject) label2).SetValue(Grid.RowProperty, (object) 0);
        ((ICollection<View>) grid.Children).Add((View) label2);
        ((Layout<View>) stackLayout3).Children.Add((View) grid);
        ((BindableObject) label3).SetValue(Label.TextProperty, (object) "CMS");
        ((Layout<View>) stackLayout1).Children.Add((View) label3);
        Label label7 = label4;
        BindableProperty fontSizeProperty1 = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter1 = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider1 = new XamlServiceProvider();
        Type type1 = typeof (IProvideValueTarget);
        object[] objArray1 = new object[0 + 7];
        objArray1[0] = (object) label4;
        objArray1[1] = (object) stackLayout1;
        objArray1[2] = (object) stackLayout3;
        objArray1[3] = (object) stackLayout4;
        objArray1[4] = (object) stackLayout5;
        objArray1[5] = (object) scrollView;
        objArray1[6] = (object) mailLeave;
        SimpleValueTargetProvider valueTargetProvider1;
        object obj1 = (object) (valueTargetProvider1 = new SimpleValueTargetProvider(objArray1, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider1.Add(type1, (object) valueTargetProvider1);
        xamlServiceProvider1.Add(typeof (IReferenceProvider), obj1);
        Type type2 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver1 = new XmlNamespaceResolver();
        namespaceResolver1.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver1.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver1.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver1 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver1, typeof (MailLeave).GetTypeInfo().Assembly);
        xamlServiceProvider1.Add(type2, (object) xamlTypeResolver1);
        xamlServiceProvider1.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(27, 36)));
        object obj2 = ((IExtendedTypeConverter) fontSizeConverter1).ConvertFromInvariantString("14", (IServiceProvider) xamlServiceProvider1);
        ((BindableObject) label7).SetValue(fontSizeProperty1, obj2);
        ((BindableObject) label4).SetValue(VisualElement.OpacityProperty, (object) 0.6);
        ((BindableObject) label4).SetValue(Label.TextProperty, (object) "收件人 你自己");
        ((Layout<View>) stackLayout1).Children.Add((View) label4);
        ((Layout<View>) stackLayout3).Children.Add((View) stackLayout1);
        ((BindableObject) stackLayout2).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.EndAndExpand);
        ((BindableObject) label5).SetValue(VisualElement.OpacityProperty, (object) 0.6);
        Label label8 = label5;
        BindableProperty fontSizeProperty2 = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter2 = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
        Type type3 = typeof (IProvideValueTarget);
        object[] objArray2 = new object[0 + 7];
        objArray2[0] = (object) label5;
        objArray2[1] = (object) stackLayout2;
        objArray2[2] = (object) stackLayout3;
        objArray2[3] = (object) stackLayout4;
        objArray2[4] = (object) stackLayout5;
        objArray2[5] = (object) scrollView;
        objArray2[6] = (object) mailLeave;
        SimpleValueTargetProvider valueTargetProvider2;
        object obj3 = (object) (valueTargetProvider2 = new SimpleValueTargetProvider(objArray2, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider2.Add(type3, (object) valueTargetProvider2);
        xamlServiceProvider2.Add(typeof (IReferenceProvider), obj3);
        Type type4 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver2 = new XmlNamespaceResolver();
        namespaceResolver2.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver2.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver2 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver2, typeof (MailLeave).GetTypeInfo().Assembly);
        xamlServiceProvider2.Add(type4, (object) xamlTypeResolver2);
        xamlServiceProvider2.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(30, 69)));
        object obj4 = ((IExtendedTypeConverter) fontSizeConverter2).ConvertFromInvariantString("14", (IServiceProvider) xamlServiceProvider2);
        ((BindableObject) label8).SetValue(fontSizeProperty2, obj4);
        ((BindableObject) label5).SetValue(Label.TextProperty, (object) "11月25日");
        ((Layout<View>) stackLayout2).Children.Add((View) label5);
        ((BindableObject) label6).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.EndAndExpand);
        ((BindableObject) label6).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.EndAndExpand);
        Label label9 = label6;
        BindableProperty fontSizeProperty3 = Label.FontSizeProperty;
        FontSizeConverter fontSizeConverter3 = new FontSizeConverter();
        XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
        Type type5 = typeof (IProvideValueTarget);
        object[] objArray3 = new object[0 + 7];
        objArray3[0] = (object) label6;
        objArray3[1] = (object) stackLayout2;
        objArray3[2] = (object) stackLayout3;
        objArray3[3] = (object) stackLayout4;
        objArray3[4] = (object) stackLayout5;
        objArray3[5] = (object) scrollView;
        objArray3[6] = (object) mailLeave;
        SimpleValueTargetProvider valueTargetProvider3;
        object obj5 = (object) (valueTargetProvider3 = new SimpleValueTargetProvider(objArray3, (object) Label.FontSizeProperty, (INameScope) nameScope));
        xamlServiceProvider3.Add(type5, (object) valueTargetProvider3);
        xamlServiceProvider3.Add(typeof (IReferenceProvider), obj5);
        Type type6 = typeof (IXamlTypeResolver);
        XmlNamespaceResolver namespaceResolver3 = new XmlNamespaceResolver();
        namespaceResolver3.Add("", "http://xamarin.com/schemas/2014/forms");
        namespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
        namespaceResolver3.Add("ios", "clr-namespace:Xamarin.Forms.PlatformConfiguration.iOSSpecific;assembly=Xamarin.Forms.Core");
        XamlTypeResolver xamlTypeResolver3 = new XamlTypeResolver((IXmlNamespaceResolver) namespaceResolver3, typeof (MailLeave).GetTypeInfo().Assembly);
        xamlServiceProvider3.Add(type6, (object) xamlTypeResolver3);
        xamlServiceProvider3.Add(typeof (IXmlLineInfoProvider), (object) new XmlLineInfoProvider((IXmlLineInfo) new XmlLineInfo(31, 100)));
        object obj6 = ((IExtendedTypeConverter) fontSizeConverter3).ConvertFromInvariantString("18", (IServiceProvider) xamlServiceProvider3);
        ((BindableObject) label9).SetValue(fontSizeProperty3, obj6);
        ((BindableObject) label6).SetValue(VisualElement.OpacityProperty, (object) 0.6);
        ((BindableObject) label6).SetValue(Label.TextProperty, (object) "···");
        ((Layout<View>) stackLayout2).Children.Add((View) label6);
        ((Layout<View>) stackLayout3).Children.Add((View) stackLayout2);
        ((Layout<View>) stackLayout4).Children.Add((View) stackLayout3);
        ((BindableObject) webView).SetValue(View.MarginProperty, (object) new Thickness(0.0, 24.0, 0.0, 24.0));
        ((BindableObject) webView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) webView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((Layout<View>) stackLayout4).Children.Add((View) webView);
        ((Layout<View>) stackLayout5).Children.Add((View) stackLayout4);
        scrollView.Content = (View) stackLayout5;
        ((BindableObject) mailLeave).SetValue(ContentPage.ContentProperty, (object) scrollView);
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<MailLeave>(this, typeof (MailLeave));
      this.EmailTime = NameScopeExtensions.FindByName<Label>((Element) this, "EmailTime");
      this.wv = NameScopeExtensions.FindByName<WebView>((Element) this, "wv");
    }
  }
}
