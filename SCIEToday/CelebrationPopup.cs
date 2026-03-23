// Decompiled with JetBrains decompiler
// Type: SCIEToday.CelebrationPopup
// Assembly: SCIEToday, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 068E0C82-1154-4812-9C78-2A3BE2CA9A2D
// Assembly location: C:\Users\Administrator\Desktop\SCIEToday.dll

using Lottie.Forms;
using Rg.Plugins.Popup.Animations;
using Rg.Plugins.Popup.Animations.Base;
using Rg.Plugins.Popup.Converters.TypeConverters;
using Rg.Plugins.Popup.Enums;
using Rg.Plugins.Popup.Extensions;
using Rg.Plugins.Popup.Pages;
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using Xamarin.Forms.Xaml.Diagnostics;
using Xamarin.Forms.Xaml.Internals;

#nullable disable
namespace SCIEToday
{
  [XamlCompilation]
  [XamlFilePath("CelebrationPopup.xaml")]
  public class CelebrationPopup : PopupPage
  {
    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private AnimationView animationView;

    public CelebrationPopup()
    {
      this.InitializeComponent();
      this.Close();
    }

    private async void Close()
    {
      CelebrationPopup celebrationPopup = this;
      await Task.Delay(3000);
      await NavigationExtension.RemovePopupPageAsync(((NavigableElement) celebrationPopup).Navigation, (PopupPage) celebrationPopup, true);
    }

    [GeneratedCode("Xamarin.Forms.Build.Tasks.XamlG", "2.0.0.0")]
    private void InitializeComponent()
    {
      if (ResourceLoader.IsEnabled)
      {
        if (ResourceLoader.CanProvideContentFor(new ResourceLoader.ResourceLoadingQuery()
        {
          AssemblyName = typeof (CelebrationPopup).GetTypeInfo().Assembly.GetName(),
          ResourcePath = "CelebrationPopup.xaml",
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
        ScaleAnimation scaleAnimation;
        VisualDiagnostics.RegisterSourceInfo((object) (scaleAnimation = new ScaleAnimation()), new Uri("CelebrationPopup.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 16, 10);
        AnimationView animationView;
        VisualDiagnostics.RegisterSourceInfo((object) (animationView = new AnimationView()), new Uri("CelebrationPopup.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 31, 10);
        StackLayout stackLayout;
        VisualDiagnostics.RegisterSourceInfo((object) (stackLayout = new StackLayout()), new Uri("CelebrationPopup.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 28, 6);
        CelebrationPopup celebrationPopup;
        VisualDiagnostics.RegisterSourceInfo((object) (celebrationPopup = this), new Uri("CelebrationPopup.xaml" + ";assembly=" + "SCIEToday", UriKind.RelativeOrAbsolute), 2, 2);
        NameScope nameScope = (NameScope) ((object) NameScope.GetNameScope((BindableObject) celebrationPopup) ?? (object) new NameScope());
        NameScope.SetNameScope((BindableObject) celebrationPopup, (INameScope) nameScope);
        ((INameScope) nameScope).RegisterName("animationView", (object) animationView);
        if (((Element) animationView).StyleId == null)
          ((Element) animationView).StyleId = "animationView";
        this.animationView = animationView;
        ((BindableObject) celebrationPopup).SetValue(PopupPage.BackgroundInputTransparentProperty, (object) true);
        ((BindableObject) celebrationPopup).SetValue(VisualElement.InputTransparentProperty, (object) true);
        ((BindableObject) celebrationPopup).SetValue(VisualElement.BackgroundColorProperty, (object) Color.Transparent);
        ((BindableObject) celebrationPopup).SetValue(PopupPage.CloseWhenBackgroundIsClickedProperty, (object) false);
        scaleAnimation.PositionIn = (MoveAnimationOptions) 0;
        scaleAnimation.PositionOut = (MoveAnimationOptions) 0;
        scaleAnimation.ScaleIn = 1.2;
        scaleAnimation.ScaleOut = 1.0;
        ((BaseAnimation) scaleAnimation).DurationIn = (uint) new UintTypeConverter().ConvertFromInvariantString("500");
        ((BaseAnimation) scaleAnimation).DurationOut = (uint) new UintTypeConverter().ConvertFromInvariantString("400");
        ((BaseAnimation) scaleAnimation).EasingIn = (Easing) new EasingTypeConverter().ConvertFromInvariantString("SinOut");
        ((BaseAnimation) scaleAnimation).EasingOut = (Easing) new EasingTypeConverter().ConvertFromInvariantString("SinIn");
        ((FadeAnimation) scaleAnimation).HasBackgroundAnimation = true;
        ((BindableObject) celebrationPopup).SetValue(PopupPage.AnimationProperty, (object) scaleAnimation);
        ((BindableObject) stackLayout).SetValue(VisualElement.InputTransparentProperty, (object) true);
        ((BindableObject) stackLayout).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) stackLayout).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) animationView).SetValue(View.HorizontalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) animationView).SetValue(View.VerticalOptionsProperty, (object) LayoutOptions.FillAndExpand);
        ((BindableObject) animationView).SetValue(AnimationView.RepeatModeProperty, (object) (RepeatMode) 0);
        ((BindableObject) animationView).SetValue(AnimationView.AnimationSourceProperty, (object) (AnimationSource) 0);
        ((BindableObject) animationView).SetValue(AnimationView.AnimationProperty, (object) "confetti.json");
        ((BindableObject) animationView).SetValue(AnimationView.AutoPlayProperty, (object) true);
        ((Layout<View>) stackLayout).Children.Add((View) animationView);
        ((BindableObject) celebrationPopup).SetValue(ContentPage.ContentProperty, (object) stackLayout);
      }
    }

    private void __InitComponentRuntime()
    {
      Xamarin.Forms.Xaml.Extensions.LoadFromXaml<CelebrationPopup>(this, typeof (CelebrationPopup));
      this.animationView = NameScopeExtensions.FindByName<AnimationView>((Element) this, "animationView");
    }
  }
}
