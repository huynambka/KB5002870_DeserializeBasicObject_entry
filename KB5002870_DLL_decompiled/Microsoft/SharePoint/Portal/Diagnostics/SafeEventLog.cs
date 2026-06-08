using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SafeEventLog
{
	private EventLog m_EventLog;

	public EventLog EventLog
	{
		get
		{
			return m_EventLog;
		}
		set
		{
			m_EventLog = value;
		}
	}

	static SafeEventLog()
	{
		PortalLog.ShouldLog(PortalLogLevel.Critical);
	}

	public SafeEventLog()
		: this(null)
	{
	}

	public SafeEventLog(EventLog eventLog)
	{
		m_EventLog = eventLog;
	}

	public void WriteEntry(string description)
	{
		WriteEntry(description, null, EventLogEntryType.Information, 0);
	}

	public void WriteEntry(string description, EventLogEntryType type)
	{
		WriteEntry(description, null, type, 0);
	}

	public void WriteEntry(string description, EventLogEntryType type, int eventID)
	{
		WriteEntry(description, null, type, eventID);
	}

	public void WriteEntry(Exception e)
	{
		WriteEntry(null, e, EventLogEntryType.Error, 0);
	}

	public void WriteEntry(Exception e, int eventID)
	{
		WriteEntry(null, e, EventLogEntryType.Error, eventID);
	}

	public void WriteEntry(Exception e, EventLogEntryType type)
	{
		WriteEntry(null, e, type, 0);
	}

	public void WriteEntry(Exception e, EventLogEntryType type, int eventID)
	{
		WriteEntry(null, e, type, eventID);
	}

	public void WriteEntry(string description, Exception e)
	{
		WriteEntry(description, e, EventLogEntryType.Error, 0);
	}

	public void WriteEntry(string description, Exception e, int eventID)
	{
		WriteEntry(description, e, EventLogEntryType.Error, eventID);
	}

	public void WriteEntry(string message, Exception e, EventLogEntryType type, int eventID)
	{
		WriteEntry(m_EventLog, message, e, type, eventID, null);
	}

	internal static void WriteEntry(EventLog eventLog, string message, Exception e, EventLogEntryType type, int eventID, string data)
	{
		try
		{
			try
			{
				string text = ((data == null) ? null : "\r\n") + "AppDomain: " + AppDomain.CurrentDomain.FriendlyName;
				if (e != null)
				{
					if (message == null)
					{
						message = e.Message;
					}
					text += string.Format(CultureInfo.CurrentCulture, "\r\n{0}: {1}", new object[2]
					{
						e.GetType().FullName,
						e.ToString()
					});
				}
				data += text;
			}
			catch
			{
			}
			if (message == null)
			{
				return;
			}
			using (ServerApplication.BeginSecurityContext())
			{
				PortalLog.LogStringTag(925988452u, ULSCat.msoulscat_safeeventlog_cs, message, null);
				if (data != null)
				{
					PortalLog.LogStringTag(925988453u, ULSCat.msoulscat_safeeventlog_cs, data);
				}
				eventLog?.WriteEntry(message, type, eventID, 0, Encoding.Unicode.GetBytes(data));
			}
		}
		catch
		{
		}
	}

	public static implicit operator EventLog(SafeEventLog safeEventLog)
	{
		return safeEventLog?.m_EventLog;
	}
}
