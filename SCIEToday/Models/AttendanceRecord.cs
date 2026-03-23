// Decompiled with JetBrains decompiler
// Type: SCIEToday.Models.AttendanceRecord
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Newtonsoft.Json;
using System;

#nullable disable
namespace SCIEToday.Models
{
  public class AttendanceRecord
  {
    public AttendanceRecord(string @class, string date, AttendanceType type)
    {
      this.Class = @class;
      this.Date = date;
      this.Type = type;
    }

    public AttendanceType Type { get; set; }

    public string Class { get; set; }

    public string Date { get; set; }

    [JsonIgnore]
    public string parsedDate
    {
      get => this.Date.Replace('_', ' ');
      set
      {
      }
    }

    [JsonIgnore]
    public string parsedType
    {
      get
      {
        string parsedType;
        switch (this.Type)
        {
          case AttendanceType.Late:
            parsedType = "Late";
            break;
          case AttendanceType.Unapproved:
            parsedType = "Unapproved";
            break;
          case AttendanceType.Unrecorded:
            parsedType = "Unrecorded";
            break;
          case AttendanceType.Sick:
            parsedType = "Sick";
            break;
          case AttendanceType.Approved:
            parsedType = "Approved";
            break;
          case AttendanceType.Early:
            parsedType = "Early";
            break;
          case AttendanceType.Present:
            parsedType = "Present";
            break;
          default:
            parsedType = "Unknown";
            break;
        }
        return parsedType;
      }
      set
      {
      }
    }

    [JsonIgnore]
    public string TypeString
    {
      get
      {
        string typeString;
        switch (this.Type)
        {
          case AttendanceType.Late:
            typeString = "#ff453a";
            break;
          case AttendanceType.Unapproved:
            typeString = "#5e5ce6";
            break;
          case AttendanceType.Unrecorded:
            typeString = "#d1d1d6";
            break;
          case AttendanceType.Sick:
            typeString = "#f4cb00";
            break;
          case AttendanceType.Approved:
            typeString = "#0a84ff";
            break;
          case AttendanceType.Early:
            typeString = "#30d158";
            break;
          default:
            typeString = "#5ac7fa";
            break;
        }
        return typeString;
      }
      set
      {
      }
    }

    [JsonIgnore]
    public DateTime parsedDatetime
    {
      get
      {
        string[] strArray = this.Date.Split('_', StringSplitOptions.None);
        DateTime result;
        return strArray.Length >= 2 && DateTime.TryParse(strArray[1], out result) ? result : DateTime.Today.AddYears(-10);
      }
      set
      {
      }
    }
  }
}
