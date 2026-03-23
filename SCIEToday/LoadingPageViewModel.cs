// Decompiled with JetBrains decompiler
// Type: SCIEToday.LoadingPageViewModel
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Xamarin.CommunityToolkit.UI.Views;

#nullable disable
namespace SCIEToday
{
  public class LoadingPageViewModel : BasePageViewModel
  {
    private LayoutState _currentState = (LayoutState) 1;

    public LayoutState currentState
    {
      get => this._currentState;
      set => this.SetProperty<LayoutState>(ref this._currentState, value, nameof (currentState));
    }

    public void isLoading() => this.currentState = (LayoutState) 1;

    public void completeLoading() => this.currentState = (LayoutState) 5;

    public void customState(LayoutState state) => this.currentState = state;
  }
}
