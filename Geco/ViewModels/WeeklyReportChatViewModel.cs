using Geco.Core.Database;

namespace Geco.ViewModels;

public class WeeklyReportChatViewModel : ChatViewModel, IQueryAttributable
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
			currentGecoConversation.Messages.Clear();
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
