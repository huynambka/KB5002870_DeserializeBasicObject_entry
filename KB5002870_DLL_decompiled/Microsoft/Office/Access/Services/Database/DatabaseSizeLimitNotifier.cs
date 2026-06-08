using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class DatabaseSizeLimitNotifier : INotifier
{
	private const string SizeLimitHelpLink = "https://go.microsoft.com/fwlink/?LinkID=324160&clcid=0x409";

	private const int WarningThresholdPercentage = 70;

	private const int ErrorThresholdPercentage = 100;

	private readonly IDatabase database;

	private readonly UserRole role;

	public DatabaseSizeLimitNotifier(IDatabase database, UserRole role)
	{
		this.database = database;
		this.role = role;
	}

	public IEnumerable<Notification> GetNotifications(HashSet<MessageSeverity> severities)
	{
		List<Notification> list = new List<Notification>();
		ULS.SendTraceTag(4322722u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DatabaseSizeLimitNotifier.GetNotifications : Begin");
		if (ShouldProcess(severities))
		{
			decimal sizeMB = database.GetSizeMB();
			if (sizeMB > 0m)
			{
				decimal capacityMB = database.GetCapacityMB();
				if (capacityMB > 0m)
				{
					float num = (float)(sizeMB / capacityMB * 100m);
					ULS.SendTraceTag(4322752u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DatabaseSizeLimitNotifier.GetNotifications : percentage = '{0}'", num);
					MessageSeverity messageSeverity = MessageSeverity.Info;
					string message = string.Empty;
					bool flag;
					if (severities.Contains(MessageSeverity.Error) && num >= 100f)
					{
						messageSeverity = MessageSeverity.Error;
						flag = true;
						message = string.Format(CultureInfo.InvariantCulture, StringManager.GetString(StringManager.StringId.DatabaseSizeErrorNotificationFormat), new object[2] { sizeMB, capacityMB });
					}
					else if (severities.Contains(MessageSeverity.Warn) && num >= 70f && num < 100f)
					{
						messageSeverity = MessageSeverity.Warn;
						flag = true;
						message = string.Format(CultureInfo.InvariantCulture, StringManager.GetString(StringManager.StringId.DatabaseSizeWarnNotificationFormat), new object[3]
						{
							sizeMB,
							num.ToString("0.00", CultureInfo.InvariantCulture),
							capacityMB
						});
					}
					else
					{
						flag = false;
					}
					if (flag)
					{
						ULS.SendTraceTag(4322754u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DatabaseSizeLimitNotifier.GetNotifications : adding notification with severity '{0}'", messageSeverity);
						Notification notification = new Notification();
						notification.Message = message;
						notification.Severity = messageSeverity;
						notification.HelpLink = "https://go.microsoft.com/fwlink/?LinkID=324160&clcid=0x409";
						Notification item = notification;
						list.Add(item);
					}
				}
			}
		}
		ULS.SendTraceTag(4322755u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DatabaseSizeLimitNotifier.GetNotifications : End");
		return list;
	}

	private bool ShouldProcess(HashSet<MessageSeverity> severities)
	{
		return (severities.Contains(MessageSeverity.Error) || severities.Contains(MessageSeverity.Warn)) && (role == UserRole.Writer || role == UserRole.Author);
	}
}
