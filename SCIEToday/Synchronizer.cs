// Decompiled with JetBrains decompiler
// Type: SCIEToday.Synchronizer
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Manatee.Trello;
using SCIEToday.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Todoist.Net;
using Todoist.Net.Models;
using Todoist.Net.Services;
using Xamarin.Forms;

#nullable enable
namespace SCIEToday
{
  public static class Synchronizer
  {
    private static 
    #nullable disable
    ITodoistClient todoistClient;
    private static bool isSyncing;

    public static SyncEventInterface eventkit { get; private set; }

    public static async void Init()
    {
      MainProgram.HomeworkRefresh += new MainProgram.EventHandler(Synchronizer.Sync);
      ITodoistTokenlessClient tokenlessClient = (ITodoistTokenlessClient) new TodoistTokenlessClient();
      if (await Synchronizer.TodoistConnected())
      {
        try
        {
          ITodoistTokenlessClient itodoistTokenlessClient = tokenlessClient;
          string str = await Filewrite.loadDataByKey("Todoist_Email");
          TodoistClient todoistClient = await itodoistTokenlessClient.LoginAsync(str, await Filewrite.loadDataByKey("Todoist_Password"));
          itodoistTokenlessClient = (ITodoistTokenlessClient) null;
          str = (string) null;
          Synchronizer.todoistClient = (ITodoistClient) todoistClient;
          Filewrite.saveDataByKey("Todoist", "Connected");
        }
        catch (Exception ex)
        {
          Synchronizer.todoistClient = (ITodoistClient) null;
          Filewrite.saveDataByKey("Todoist", "No");
        }
      }
      if (await Synchronizer.TrelloConnected())
      {
        try
        {
          TrelloAuthorization.Default.AppKey = "ad4b7ce2e7ea50f794f5d4a078802d64";
          TrelloAuthorization trelloAuthorization = TrelloAuthorization.Default;
          trelloAuthorization.UserToken = await Filewrite.loadDataByKey("TrelloUserCode");
          trelloAuthorization = (TrelloAuthorization) null;
          if ((await ((ITrelloFactory) new TrelloFactory()).Me((TrelloAuthorization) null, new CancellationToken())).UserName == "")
          {
            Filewrite.saveDataByKey("Trello", "No");
            tokenlessClient = (ITodoistTokenlessClient) null;
            return;
          }
        }
        catch (Exception ex)
        {
          Filewrite.saveDataByKey("Trello", "No");
        }
      }
      if (!(Device.RuntimePlatform == "iOS"))
      {
        tokenlessClient = (ITodoistTokenlessClient) null;
      }
      else
      {
        Synchronizer.eventkit = DependencyService.Get<SyncEventInterface>((DependencyFetchTarget) 0);
        tokenlessClient = (ITodoistTokenlessClient) null;
      }
    }

    public static async void Sync()
    {
      if (Synchronizer.isSyncing)
        return;
      Synchronizer.isSyncing = true;
      bool forgetPast = false;
      if (await Filewrite.loadDataByKey("SyncOverwrite", "false") == "true")
        forgetPast = true;
      Filewrite.saveDataByKey("SyncOverwrite", "false");
      List<Homework> homeworks;
      int i;
      Homework homework;
      try
      {
        if (Synchronizer.todoistClient != null)
        {
          IEnumerable<Project> async = await Synchronizer.todoistClient.Projects.GetAsync();
          bool flag1 = false;
          ComplexId projectID = new ComplexId();
          foreach (Project project in async)
          {
            if (project.Name == "SCIEToday")
            {
              flag1 = true;
              projectID = ((BaseEntity) project).Id;
              break;
            }
          }
          if (!flag1)
            projectID = await ((IProjectCommandService) Synchronizer.todoistClient.Projects).AddAsync(new Project("SCIEToday"));
          ITransaction transaction = Synchronizer.todoistClient.CreateTransaction();
          homeworks = MainProgram.Homeworks.homeworks;
          for (i = 0; i < homeworks.Count; ++i)
          {
            homework = homeworks[i];
            bool flag2 = forgetPast;
            if (!flag2)
              flag2 = await Filewrite.loadDataByKey("todoist" + homework.homeworkID, "NULL") == "NULL";
            if (flag2)
            {
              ComplexId complexId = await transaction.Items.AddAsync(new Item(homework.course + " - " + homework.desc, projectID)
              {
                DueDate = new DueDate(homework.parsedDatetime, true, (string) null)
              });
              Filewrite.saveDataByKey("todoist" + homework.homeworkID, "SYNCED");
            }
            homework = (Homework) null;
          }
          await transaction.CommitAsync();
          projectID = new ComplexId();
          transaction = (ITransaction) null;
          homeworks = (List<Homework>) null;
        }
      }
      catch (Exception ex)
      {
        Diagnostics.ReportError(ex);
      }
      if (await Synchronizer.TrelloConnected())
      {
        string boardID = await Filewrite.loadDataByKey("TrelloSyncBoard", "null");
        string str = await Filewrite.loadDataByKey("TrelloSyncList", "null");
        if (boardID != "null" && str != "null")
        {
          IList list = ((ITrelloFactory) new TrelloFactory()).List(str, (TrelloAuthorization) null);
          homeworks = MainProgram.Homeworks.homeworks;
          for (i = 0; i < homeworks.Count; ++i)
          {
            homework = homeworks[i];
            bool flag = forgetPast;
            if (!flag)
              flag = await Filewrite.loadDataByKey("trello" + homework.homeworkID, "NULL") == "NULL";
            if (flag)
            {
              ICard icard = await list.Cards.Add(homework.course, (string) null, (Position) null, new DateTime?(), new bool?(), (IEnumerable<IMember>) null, (IEnumerable<ILabel>) null, new CancellationToken());
              icard.DueDate = new DateTime?(homework.parsedDatetime.AddDays(1.0));
              icard.Description = homework.desc;
              await ((IRefreshable) icard).Refresh(false, new CancellationToken());
              Filewrite.saveDataByKey("trello" + homework.homeworkID, "SYNCED");
            }
            homework = (Homework) null;
          }
          list = (IList) null;
          homeworks = (List<Homework>) null;
        }
        boardID = (string) null;
      }
      Synchronizer.isSyncing = false;
    }

    public static async Task<List<IBoard>> TrelloGetBoards()
    {
      return ((IEnumerable<IBoard>) (await ((ITrelloFactory) new TrelloFactory()).Me((TrelloAuthorization) null, new CancellationToken())).Boards).ToList<IBoard>();
    }

    public static async Task<bool> TodoistLogin(string email, string password)
    {
      ITodoistTokenlessClient itodoistTokenlessClient = (ITodoistTokenlessClient) new TodoistTokenlessClient();
      try
      {
        Synchronizer.todoistClient = (ITodoistClient) await itodoistTokenlessClient.LoginAsync(email, password);
        Filewrite.saveDataByKey("Todoist", "Connected");
        Filewrite.saveDataByKey("Todoist_Email", email);
        Filewrite.saveDataByKey("Todoist_Password", password);
      }
      catch (Exception ex)
      {
        Synchronizer.todoistClient = (ITodoistClient) null;
        return false;
      }
      return true;
    }

    public static async Task<bool> TodoistConnected()
    {
      return await Filewrite.loadDataByKey("Todoist", "No") == "Connected";
    }

    public static async Task<bool> TrelloConnected()
    {
      return await Filewrite.loadDataByKey("Trello", "No") == "Connected";
    }

    public static async Task<bool> TrelloVerification(string code)
    {
      TrelloAuthorization.Default.AppKey = "ad4b7ce2e7ea50f794f5d4a078802d64";
      TrelloAuthorization.Default.UserToken = code;
      Filewrite.saveDataByKey("Trello", "Connected");
      Filewrite.saveDataByKey("TrelloUserCode", code);
      return true;
    }

    public static async Task<bool> RemindersConnect()
    {
      int num = Device.RuntimePlatform == "iOS" ? 1 : 0;
      return false;
    }
  }
}
