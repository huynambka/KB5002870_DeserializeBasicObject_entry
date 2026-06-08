using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class SearchAlertO14UpgradeHandler
{
	private const char dataSeparator = '|';

	private const int NotifyScheduleInDays = 7;

	private const int NotifyMaxCount = 12;

	private int EmailNotificationSentCount;

	private DateTime EmailNotificationSentTime;

	internal void CleanInit()
	{
		EmailNotificationSentCount = 0;
		EmailNotificationSentTime = DateTime.Now;
	}

	internal SearchAlertO14UpgradeHandler()
	{
		CleanInit();
	}

	internal SearchAlertO14UpgradeHandler(string SearchAlertO14UpgradeHandlerInfo)
	{
		string[] array = SearchAlertO14UpgradeHandlerInfo.Split('|');
		if (array.Length != 2)
		{
			ULS.SendTraceTag(2376709u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Search alert: Wrong Format for O14UpgradeHandlerInfo <{0}>.", new object[1] { SearchAlertO14UpgradeHandlerInfo }));
			CleanInit();
		}
		else if (!DateTime.TryParse(array[0], out EmailNotificationSentTime) || !int.TryParse(array[1], out EmailNotificationSentCount))
		{
			ULS.SendTraceTag(2376710u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Search alert: Could not Parse O14UpgradeHandlerInfo <{0}>.", new object[1] { SearchAlertO14UpgradeHandlerInfo }));
			CleanInit();
		}
	}

	internal bool TimeToNotify()
	{
		return (DateTime.Now - EmailNotificationSentTime).TotalDays > 7.0;
	}

	internal bool NeedToNotify()
	{
		if (EmailNotificationSentCount != 12)
		{
			if (EmailNotificationSentCount != 0)
			{
				return TimeToNotify();
			}
			return true;
		}
		return false;
	}

	internal void OnNotify()
	{
		EmailNotificationSentCount++;
		EmailNotificationSentTime = DateTime.Now;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(EmailNotificationSentTime.ToString());
		stringBuilder.Append('|');
		stringBuilder.Append(EmailNotificationSentCount.ToString());
		return stringBuilder.ToString();
	}
}
