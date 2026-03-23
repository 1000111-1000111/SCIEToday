// Decompiled with JetBrains decompiler
// Type: SCIEToday.Controls.CalendarHeader
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday.Controls
{
  [XamlCompilation]
  [XamlFilePath("CalendarHeader.xaml")]
  public class CalendarHeader : DataTemplate
  {
    public CalendarHeader() => this.InitializeComponent();

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (CalendarHeader).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "CalendarHeader.xaml",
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
        CalendarHeader calendarHeader1;
        VisualDiagnostics.RegisterSourceInfo((object) (calendarHeader1 = this), new Uri("CalendarHeader.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = new NameScope();
        CalendarHeader calendarHeader2 = calendarHeader1;
        // ISSUE: object of a compiler-generated type is created
        // ISSUE: variable of a compiler-generated type
        CalendarHeader.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_6 xamlCdataTemplate6 = new CalendarHeader.\u003CInitializeComponent\u003E_anonXamlCDataTemplate_6();
        int num;
        object[] objArray1;
        object[] objArray2 = objArray1 = new object[(num = 0) + 1];
        objArray1[0] = (object) calendarHeader1;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate6.parentValues = objArray1;
        // ISSUE: reference to a compiler-generated field
        xamlCdataTemplate6.root = calendarHeader1;
        // ISSUE: reference to a compiler-generated method
        Func<object> func = new Func<object>(xamlCdataTemplate6.LoadDataTemplate);
        ((IDataTemplate) calendarHeader2).LoadTemplate = func;
      }
    }

    private void __InitComponentRuntime()
    {
      Extensions.LoadFromXaml<CalendarHeader>(this, typeof (CalendarHeader));
    }
  }
}
