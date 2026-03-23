// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.Test
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System.Text.RegularExpressions;
using Xamarin.Essentials;

#nullable disable
namespace SCIEToday.Models
{
  public class Test
  {
    [JsonIgnore]
    public string subject;
    [JsonIgnore]
    public string className;

    public string date { get; set; }

    public string teacher { get; set; }

    public string name { get; set; }

    public string type { get; set; }

    public string color { get; set; }

    public string score { get; set; }

    public string max { get; set; }

    public string avg { get; set; }

    [JsonIgnore]
    public string ScoreText
    {
      get => this.score + " / " + this.max;
      set
      {
      }
    }

    [JsonIgnore]
    public string AverageText
    {
      get => "Average: " + this.avg;
      set
      {
      }
    }

    [JsonIgnore]
    public bool isValue
    {
      get
      {
        if (!Preferences.Get("EnableScoreRing", true))
          return false;
        Regex regex = new Regex("[^\\d]");
        string s1 = "";
        bool flag = false;
        for (int index = 0; index < this.score.Length && ('0' <= this.score[index] && this.score[index] <= '9' || this.score[index] == '.' && !flag); ++index)
        {
          s1 += this.score[index].ToString();
          if (this.score[index] == '.')
            flag = true;
        }
        string s2 = regex.Replace(this.max, "");
        double result;
        return double.TryParse(s1, out result) && double.TryParse(s2, out result);
      }
      set
      {
      }
    }

    [JsonIgnore]
    public double scoreProgress
    {
      get
      {
        if (!this.isValue)
          return -1.0;
        Regex regex = new Regex("[^\\d]");
        string str = "";
        bool flag = false;
        for (int index = 0; index < this.score.Length && ('0' <= this.score[index] && this.score[index] <= '9' || this.score[index] == '.' && !flag); ++index)
        {
          str += this.score[index].ToString();
          if (this.score[index] == '.')
            flag = true;
        }
        string s = regex.Replace(this.max, "");
        double num1 = double.Parse(str.ToString());
        double num2 = double.Parse(s);
        return num1 > num2 ? 1.0 : num1 / num2;
      }
      set
      {
      }
    }

    [JsonIgnore]
    public string testColor
    {
      get => this.color == "#76EE00" ? "#30d158" : "#ffcc22";
      set
      {
      }
    }
  }
}
