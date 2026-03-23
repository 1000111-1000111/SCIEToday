// Decompiled with JetBrains decompiler
// Type: SCIEToday.SubjectPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Microcharts;
using SCIEToday.Models;
using SkiaSharp;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class SubjectPageViewModel : BasePageViewModel, INotifyPropertyChanged
  {
    public 
    #nullable disable
    LoginPage page;
    public CollectionView collectionView;
    private ObservableCollection<Test> _tests = new ObservableCollection<Test>();
    private ObservableCollection<ChartView> _charts = new ObservableCollection<ChartView>();
    private double _chartHeight = 128.0;
    private bool _scoreVisible = true;
    private string _primaryHouseColor = "#000000";

    public string subjectName { get; set; }

    public string className { get; set; }

    public ObservableCollection<ChartView> charts
    {
      get => this._charts;
      set
      {
        this.SetProperty<ObservableCollection<ChartView>>(ref this._charts, value, nameof (charts));
      }
    }

    public ObservableCollection<Test> tests
    {
      get => this._tests;
      set => this.SetProperty<ObservableCollection<Test>>(ref this._tests, value, nameof (tests));
    }

    public double chartHeight
    {
      get => this._chartHeight;
      set => this.SetProperty<double>(ref this._chartHeight, value, nameof (chartHeight));
    }

    public bool scoreVisible
    {
      get => this._scoreVisible;
      set => this.SetProperty<bool>(ref this._scoreVisible, value, nameof (scoreVisible));
    }

    public SubjectPageViewModel(string _className, double _chartHeight)
    {
      this.className = _className;
      MainProgram.AssessmentRefresh += new MainProgram.EventHandler(this.RefreshData);
      Subject subjectByClass = MainProgram.GetSubjectByClass(_className);
      this.subjectName = subjectByClass.subjectName;
      this.chartHeight = _chartHeight;
      List<ChartEntry> chartEntryList = new List<ChartEntry>();
      this.tests = new ObservableCollection<Test>(subjectByClass.tests);
      foreach (Test test in subjectByClass.tests)
      {
        if (test.isValue)
          chartEntryList.Add(new ChartEntry((float) test.scoreProgress * 100f)
          {
            Color = SKColor.Parse(test.testColor),
            Label = "",
            ValueLabel = ""
          });
      }
      chartEntryList.Reverse();
      if (chartEntryList.Count >= 2)
      {
        ObservableCollection<ChartView> charts1 = this.charts;
        ChartView chartView1 = new ChartView();
        LineChart lineChart = new LineChart();
        ((Chart) lineChart).MaxValue = 100f;
        ((SeriesChart) lineChart).Entries = (IEnumerable<ChartEntry>) chartEntryList;
        ((Chart) lineChart).BackgroundColor = SKColors.Transparent;
        lineChart.LineSize = 12f;
        ((Chart) lineChart).LabelTextSize = 32f;
        ((AxisBasedChart) lineChart).LabelOrientation = (Orientation) 1;
        ((AxisBasedChart) lineChart).ValueLabelOrientation = (Orientation) 1;
        chartView1.chart = (Chart) lineChart;
        chartView1.chartHeight = this.chartHeight;
        charts1.Add(chartView1);
        ObservableCollection<ChartView> charts2 = this.charts;
        ChartView chartView2 = new ChartView();
        BarChart barChart = new BarChart();
        ((Chart) barChart).MaxValue = 100f;
        ((SeriesChart) barChart).Entries = (IEnumerable<ChartEntry>) chartEntryList;
        ((Chart) barChart).BackgroundColor = SKColors.Transparent;
        ((Chart) barChart).LabelTextSize = 32f;
        ((AxisBasedChart) barChart).LabelOrientation = (Orientation) 1;
        ((AxisBasedChart) barChart).ValueLabelOrientation = (Orientation) 1;
        chartView2.chart = (Chart) barChart;
        chartView2.chartHeight = this.chartHeight;
        charts2.Add(chartView2);
      }
      else
        this.scoreVisible = false;
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
      if (chartEntryList.Count >= 2)
        return;
      this.scoreVisible = false;
    }

    public string truncate(string str, int count)
    {
      return str.Length > count ? str.Substring(0, count) : str;
    }

    public void GeneralInfoRefresh()
    {
      Color color = MainProgram.housePrimaryColor();
      this.primaryHouseColor = ((Color) ref color).ToHex();
    }

    public string primaryHouseColor
    {
      get => this._primaryHouseColor;
      set
      {
        this.SetProperty<string>(ref this._primaryHouseColor, value, nameof (primaryHouseColor));
      }
    }

    public void RefreshData()
    {
      Subject subjectByClass = MainProgram.GetSubjectByClass(this.className);
      if (subjectByClass == null)
        return;
      this.tests = new ObservableCollection<Test>(subjectByClass.tests);
    }
  }
}
