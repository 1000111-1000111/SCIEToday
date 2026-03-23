// Decompiled with JetBrains decompiler
// Type: SCIEToday.DataWrite
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using SCIEToday.Models;
using SCIEToday.Util;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

#nullable enable
namespace SCIEToday
{
  public class DataWrite
  {
    private static 
    #nullable disable
    SQLiteAsyncConnection database;
    public static readonly AsyncLazy<DataWrite> Instance = new AsyncLazy<DataWrite>((Func<Task<DataWrite>>) (async () =>
    {
      DataWrite instance = new DataWrite();
      CreateTableResult tableAsync = await DataWrite.database.CreateTableAsync<DataItem>((CreateFlags) 0);
      DataWrite dataWrite = instance;
      instance = (DataWrite) null;
      return dataWrite;
    }));

    public DataWrite()
    {
      DataWrite.database = new SQLiteAsyncConnection(Constants.DatabasePath, (SQLiteOpenFlags) 131078, true);
    }

    public Task<List<DataItem>> GetItemsAsync()
    {
      return DataWrite.database.Table<DataItem>().ToListAsync();
    }

    public Task<DataItem> GetItemByKeyAsync(string key)
    {
      return DataWrite.database.Table<DataItem>().Where((Expression<Func<DataItem, bool>>) (i => i.Key == key)).FirstOrDefaultAsync();
    }

    public Task<int> SaveItemAsync(DataItem item)
    {
      return DataWrite.database.InsertOrReplaceAsync((object) item);
    }

    public Task<int> DeleteItemAsync(DataItem item)
    {
      return DataWrite.database.DeleteAsync((object) item);
    }
  }
}
