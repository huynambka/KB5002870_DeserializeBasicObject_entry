using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.Diagnostics;

internal sealed class PortalEventLog
{
	private const string PORTAL_EVENT_SOURCE = "SharePoint Portal Server";

	private static readonly EventLog s_EventLog;

	private PortalEventLog()
	{
	}

	static PortalEventLog()
	{
		try
		{
			s_EventLog = null;
			using (ServerApplication.BeginSecurityContext())
			{
				if (EventLog.SourceExists("SharePoint Portal Server"))
				{
					s_EventLog = new EventLog("Application", ".", "SharePoint Portal Server");
					return;
				}
				PortalLog.LogStringTag(925988454u, ULSCat.msoulscat_safeeventlog_cs, string.Format(CultureInfo.InvariantCulture, "Event source '{0}' does not exist. Events will not be logged.", new object[1] { "SharePoint Portal Server" }));
			}
		}
		catch (Exception ex)
		{
			try
			{
				PortalLog.LogStringTag(925988455u, ULSCat.msoulscat_safeeventlog_cs, "Failed to initialize event log '{0}'. Events will not be logged.\r\n{1}", "SharePoint Portal Server", ex);
			}
			catch
			{
			}
		}
	}

	internal static void WriteEntry(PortalEventID eventID, EventLogEntryType type, string message)
	{
		WriteEntry(eventID, type, null, message, null);
	}

	internal static void WriteEntry(PortalEventID eventID, EventLogEntryType type, string message, string data)
	{
		WriteEntry(eventID, type, null, message, data);
	}

	internal static void WriteEntry(PortalEventID eventID, EventLogEntryType type, Exception e, string message)
	{
		WriteEntry(eventID, type, e, message, null);
	}

	internal static void WriteEntry(PortalEventID eventID, EventLogEntryType type, Exception e, string message, string data)
	{
		if (data == null)
		{
			SafeEventLog.WriteEntry(s_EventLog, message, e, type, (int)eventID, null);
		}
		else
		{
			SafeEventLog.WriteEntry(s_EventLog, message, e, type, (int)eventID, data);
		}
	}
}
