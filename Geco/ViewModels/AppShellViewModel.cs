using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Geco.Core.Database;
using Geco.Core.Models.Chat;

namespace Geco.ViewModels;

public partial class AppShellViewModel : ObservableObject
{
	public AppShellViewModel()
	{
		ChatHistoryList = [];
		IsChatPage = false;
		IsChatInstance = false;
		PageTitle = "GECO";
	}

	[ObservableProperty] public partial ObservableCollection<GecoConversation> ChatHistoryList { get; set; }

	[ObservableProperty] public partial bool IsChatInstance { get; set; }

	[ObservableProperty] public partial bool IsChatPage { get; set; }

	[ObservableProperty] public partial string PageTitle { get; set; }

	[RelayCommand]
	async Task GotoSettings()
	{
		var currentShell = (AppShell)Shell.Current;

		// close flyout
		currentShell.FlyoutIsPresented = false;

		// navigate to settings
		await Shell.Current.GoToAsync("SettingsPage");
	}

	/// <summary>
	///     Deletes selected conversation
	/// </summary>
	[RelayCommand]
	async Task DeleteChat()
	{
		var currentShell = (AppShell)Shell.Current;

		// delete confirmation dialog
		bool deleteAns =
			await currentShell.DisplayAlertAsync("", "Are you sure you want to delete this conversation?", "Yes", "No");

		if (!deleteAns)
			return;

		// get selected chat
		var chatRepo = GlobalContext.Services.GetRequiredService<ChatRepository>();
		string? currentPageId = currentShell.CurrentPage.Parent.ClassId;
		var selectedChat = ChatHistoryList.First(x => x.Id == currentPageId);

		// delete history in flyout
		ChatHistoryList.Remove(selectedChat);

		// delete history in database
		await chatRepo.DeleteHistory(currentPageId);

		// go to new chat page
		await currentShell.GoToAsync("//ChatPage");
	}
}
