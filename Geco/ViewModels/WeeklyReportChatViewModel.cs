using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Geco.Core.Database;
using Geco.Views;
using Geco.Views.Helpers;
using Google.Gemini;
using Microsoft.Extensions.AI;
using MPowerKit.VirtualizeListView;
using SpeechToTextOptions = CommunityToolkit.Maui.Media.SpeechToTextOptions;

namespace Geco.ViewModels;

public partial class WeeklyReportChatViewModel : ChatViewModel, IQueryAttributable
{
	public async void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		try
		{
#if ANDROID
			// validate intent action
			var intent = Platform.CurrentActivity?.Intent;
			if (intent?.Action != "GecoWeeklyReportNotif")
				return;

			// after execution, set action to null to avoid repeating chat initialization
			intent.SetAction(null);

#endif
			if (!(query.TryGetValue("historyid", out object? obj) && obj is string historyId))
				return;

			var chatRepo = GlobalContext.Services.GetRequiredService<ChatRepository>();
			var currentGecoConversation = await chatRepo.GetHistoryById(historyId);
			await chatRepo.LoadChats(currentGecoConversation);

			HistoryId = currentGecoConversation.Id;
			ChatMessages = currentGecoConversation.Messages;
		}
		catch (Exception e)
		{
			GlobalContext.Logger.Error<WeeklyReportChatViewModel>(e);
		}
	}
}
