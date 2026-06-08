using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSqlIoMonitor
{
	private static ConcurrentDictionary<string, SPSqlIoMonitorData> s_Data = new ConcurrentDictionary<string, SPSqlIoMonitorData>();

	private static bool? s_Enabled = null;

	private static string[,] s_Agent = new string[15, 2]
	{
		{ "MICROSOFT WORD", "Word" },
		{ "OFFICE WORD", "Word" },
		{ "MS SEARCH", "Search Robot" },
		{ "MICROSOFT ONENOTE", "OneNote" },
		{ "OFFICE ONENOTE", "OneNote" },
		{ "OFFICE OUTLOOK SOCIAL CONNECTOR", "Outlook Social Connector" },
		{ "MSFRONTPAGE", "FrontPage" },
		{ "MICROSOFT POWERPOINT", "PowerPoint" },
		{ "OFFICE POWERPOINT", "PowerPoint" },
		{ "WEBDAV", "WebDAV" },
		{ "OFFICE SHAREPOINT WORKSPACE", "SharePoint Workspace" },
		{ "MICROSOFT OUTLOOK", "Outlook" },
		{ "OFFICE OUTLOOK", "Outlook" },
		{ "OFFICE EXCEL", "Excel" },
		{ "MICROSOFT EXCEL", "Excel" }
	};

	private static int s_AgentCount = s_Agent.Length / 2;

	private static string s_InstanceName = null;

	public static bool Enabled
	{
		get
		{
			if (SPFarm.IsBeingCreated)
			{
				return false;
			}
			if (!s_Enabled.HasValue)
			{
				try
				{
					if (!SPFarm.IsSafeToGetLocal)
					{
						return false;
					}
					if (SPSqlIoUsageDefinition.Local == null)
					{
						return false;
					}
					s_Enabled = SPSqlIoUsageDefinition.Local.Enabled;
				}
				catch
				{
					return false;
				}
			}
			return s_Enabled.Value;
		}
	}

	private static string Agent
	{
		get
		{
			try
			{
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					bool flag = false;
					if (current.Items.Contains("CellStorageCaller"))
					{
						if (!((string)current.Items["CellStorageCaller"] == "Cobalt"))
						{
							return (string)current.Items["CellStorageCaller"];
						}
						flag = true;
					}
					HttpRequest request = current.Request;
					if (request != null && request.UserAgent != null)
					{
						string text = request.UserAgent.ToUpperInvariant();
						if (!string.IsNullOrEmpty(text))
						{
							for (int i = 0; i < s_AgentCount; i++)
							{
								if (text.IndexOf(s_Agent[i, 0], StringComparison.Ordinal) >= 0)
								{
									if (flag)
									{
										return string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2]
										{
											"Cobalt",
											s_Agent[i, 1]
										});
									}
									return s_Agent[i, 1];
								}
							}
							if (request.Browser != null && !string.IsNullOrEmpty(request.Browser.Type))
							{
								return request.Browser.Type;
							}
						}
					}
					if (flag)
					{
						return string.Format(CultureInfo.InvariantCulture, "{0} (Unknown)", new object[1] { "Cobalt" });
					}
				}
				if (s_InstanceName == null)
				{
					s_InstanceName = GetInstanceName();
				}
			}
			catch
			{
			}
			if (s_InstanceName != null)
			{
				return s_InstanceName;
			}
			return "unknown";
		}
	}

	public static void IncrementCounter(string database, string table, string caller, long numLogicalReads, long numPhysicalReads, long numLogicalLobReads, long numPhysicalLobReads)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		string agent = Agent;
		stringBuilder.Append(database);
		stringBuilder.Append(".");
		stringBuilder.Append(table);
		stringBuilder.Append(".");
		stringBuilder.Append((caller == null) ? "unknown" : caller);
		stringBuilder.Append(".");
		stringBuilder.Append(agent);
		string key = stringBuilder.ToString();
		SPSqlIoMonitorData orAdd = s_Data.GetOrAdd(key, new SPSqlIoMonitorData());
		orAdd.IncrementBy(database, table, caller, agent, numLogicalReads, numPhysicalReads, numLogicalLobReads, numPhysicalLobReads);
	}

	private static string GetInstanceName()
	{
		string instanceName = null;
		instanceName = SPSecurity.ProcessName;
		if (SPSecurity.CurrentProcessIsWebServer())
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				try
				{
					string applicationPoolName = SPUtility.GetApplicationPoolName();
					if (!string.IsNullOrEmpty(applicationPoolName))
					{
						instanceName = applicationPoolName;
					}
				}
				catch
				{
				}
			});
		}
		return instanceName;
	}
}
