// Decompiled with JetBrains decompiler
// Type: SCIEToday.SyncTrelloPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Manatee.Trello;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public class SyncTrelloPageViewModel : BasePageViewModel
  {
    private 
    #nullable disable
    SyncTrelloPage page;
    private List<IBoard> iboards = new List<IBoard>();
    private List<IList> ilists = new List<IList>();
    private string currentBoardID;
    private bool _isConnected;
    private bool _isRunning;
    private bool _login = true;
    private ObservableCollection<string> _boards = new ObservableCollection<string>();
    private ObservableCollection<string> _lists = new ObservableCollection<string>();

    public SyncTrelloPageViewModel(SyncTrelloPage _page)
    {
      this.page = _page;
      this.Init();
    }

    public async void Init()
    {
      this.isConnected = await Synchronizer.TrelloConnected();
      if (!this.isConnected)
        return;
      this.iboards = await Synchronizer.TrelloGetBoards();
      this.boards = new ObservableCollection<string>(this.iboards.Select<IBoard, string>((Func<IBoard, string>) (x => x.Name)));
    }

    public async void OnPickerChangeValue(object sender, EventArgs ev)
    {
      IBoard board = this.iboards[(sender as Picker).SelectedIndex];
      await ((IRefreshable) board.Lists).Refresh(false, new CancellationToken());
      this.currentBoardID = ((ICacheable) board).Id;
      this.ilists = ((IEnumerable<IList>) board.Lists).ToList<IList>();
      this.lists = new ObservableCollection<string>(this.ilists.Select<IList, string>((Func<IList, string>) (x => x.Name)));
      board = (IBoard) null;
    }

    public void SetSync()
    {
      string id = ((ICacheable) this.ilists[this.page.GetListPickerValue()]).Id;
      Filewrite.saveDataByKey("TrelloSyncBoard", this.currentBoardID);
      Filewrite.saveDataByKey("TrelloSyncList", id);
      ((Page) this.page).DisplayAlert("Success", "Set homework position for trello.", "Ok");
    }

    public async void Authorize(string code)
    {
      this.login = false;
      this.isRunning = true;
      Page page = await ((NavigableElement) this.page).Navigation.PopModalAsync();
      if (await Synchronizer.TrelloVerification(code))
        this.isConnected = true;
      this.isRunning = false;
      this.login = true;
    }

    public bool isConnected
    {
      get => this._isConnected;
      set => this.SetProperty<bool>(ref this._isConnected, value, nameof (isConnected));
    }

    public bool isRunning
    {
      get => this._isRunning;
      set => this.SetProperty<bool>(ref this._isRunning, value, nameof (isRunning));
    }

    public bool login
    {
      get => this._login;
      set => this.SetProperty<bool>(ref this._login, value, nameof (login));
    }

    public ObservableCollection<string> boards
    {
      get => this._boards;
      set
      {
        this.SetProperty<ObservableCollection<string>>(ref this._boards, value, nameof (boards));
      }
    }

    public ObservableCollection<string> lists
    {
      get => this._lists;
      set => this.SetProperty<ObservableCollection<string>>(ref this._lists, value, nameof (lists));
    }
  }
}
