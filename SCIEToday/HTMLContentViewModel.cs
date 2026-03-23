// Decompiled with JetBrains decompiler
// Type: SCIEToday.HTMLContentViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

#nullable disable
namespace SCIEToday
{
  public class HTMLContentViewModel : BasePageViewModel
  {
    private double DPI = 50.0;
    private const double dpiMultiplier = 0.16;

    public string GetOvverideRes(string res)
    {
      return "<html><head><meta name='viewport' content='width=device-width,initial-scale=1,maximum-scale=1'></head><body><style>p {font-size:" + (this.DPI * 0.16 * 2.0).ToString() + "; font-family:arial;} a {font-size:" + (this.DPI * 0.16 * 1.0).ToString() + " font-family:arial;} div { font-family:arial; } strong { font-family:arial; } body { background-color: #f2f2f7;}img { width: 100%; }@media (prefers-color-scheme: dark) { body { background-color: #1C1C1E;} p { color: white;} div { color: white;} strong { color: white;} }</style>" + res.Replace("18px", string.Format("{0}px", (object) (this.DPI * 0.16 * 3.0))).Replace("12px", string.Format("{0}px", (object) (this.DPI * 0.16 * 2.0))).Replace("color:#555;", "") + "</body></html>";
    }
  }
}
