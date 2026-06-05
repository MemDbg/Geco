using CommunityToolkit.Maui.Alerts;
using Geco.ViewModels;
using Geco.Views.Helpers;

namespace Geco.Views;

public partial class WeeklyReportChatPage : ContentPage
{
	public WeeklyReportChatPage(WeeklyReportChatViewModel vm)
	{
		BindingContext = vm;
		CurrentViewModel = vm;
		InitializeComponent();

		CurrentViewModel.ListViewComponent = vList;
		Unloaded += OnUnloaded;
	}

	WeeklyReportChatViewModel CurrentViewModel { get; }

	private async void OnUnloaded(object? sender, EventArgs e)
	{
		if (BindingContext is IAsyncDisposable ad)
			await ad.DisposeAsync();
	}

	void WebView_OnNavigating(object? sender, WebNavigatingEventArgs e)
	{
		try
		{
			if (e.Url.StartsWith("https://") || e.Url.StartsWith("http://"))
			{
				e.Cancel = true;
				_ = Utils.OpenBrowserView(e.Url);
			}
		}
		catch (Exception exception)
		{
			GlobalContext.Logger.Error<WeeklyReportChatPage>(exception);
		}
	}

	void ChatEntry_OnTextChanged(object? sender, TextChangedEventArgs e) =>
		CurrentViewModel.ChatTextChanged(e.NewTextValue);

	async void TapGestureRecognizer_OnTapped(object? sender, TappedEventArgs e)
	{
		try
		{
			if (e.Parameter is not WebView wv)
				return;

			string copiedTxt = await wv.EvaluateJavaScriptAsync("document.body.innerText");
			await Clipboard.SetTextAsync(copiedTxt);
			await Toast.Make("Copied text to clipboard.").Show();
		}
		catch (Exception ex)
		{
			GlobalContext.Logger.Error<WeeklyReportChatPage>(ex);
		}
	}
}
