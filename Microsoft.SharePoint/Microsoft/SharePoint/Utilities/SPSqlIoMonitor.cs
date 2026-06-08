using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D3 RID: 8403
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSqlIoMonitor
	{
		// Token: 0x06014A03 RID: 84483 RVA: 0x007FB2F8 File Offset: 0x007F94F8
		public static void IncrementCounter(string database, string table, string caller, long numLogicalReads, long numPhysicalReads, long numLogicalLobReads, long numPhysicalLobReads)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			string agent = SPSqlIoMonitor.Agent;
			stringBuilder.Append(database);
			stringBuilder.Append(".");
			stringBuilder.Append(table);
			stringBuilder.Append(".");
			stringBuilder.Append((caller == null) ? "unknown" : caller);
			stringBuilder.Append(".");
			stringBuilder.Append(agent);
			string text = stringBuilder.ToString();
			SPSqlIoMonitorData orAdd = SPSqlIoMonitor.s_Data.GetOrAdd(text, new SPSqlIoMonitorData());
			orAdd.IncrementBy(database, table, caller, agent, numLogicalReads, numPhysicalReads, numLogicalLobReads, numPhysicalLobReads);
		}

		// Token: 0x170062B1 RID: 25265
		// (get) Token: 0x06014A04 RID: 84484 RVA: 0x007FB390 File Offset: 0x007F9590
		public static bool Enabled
		{
			get
			{
				if (SPFarm.IsBeingCreated)
				{
					return false;
				}
				if (SPSqlIoMonitor.s_Enabled == null)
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
						SPSqlIoMonitor.s_Enabled = new bool?(SPSqlIoUsageDefinition.Local.Enabled);
					}
					catch
					{
						return false;
					}
				}
				return SPSqlIoMonitor.s_Enabled.Value;
			}
		}

		// Token: 0x170062B2 RID: 25266
		// (get) Token: 0x06014A05 RID: 84485 RVA: 0x007FB408 File Offset: 0x007F9608
		private static string Agent
		{
			get
			{
				try
				{
					HttpContext httpContext = HttpContext.Current;
					if (httpContext != null)
					{
						bool flag = false;
						if (httpContext.Items.Contains("CellStorageCaller"))
						{
							if (!((string)httpContext.Items["CellStorageCaller"] == "Cobalt"))
							{
								return (string)httpContext.Items["CellStorageCaller"];
							}
							flag = true;
						}
						HttpRequest request = httpContext.Request;
						if (request != null && request.UserAgent != null)
						{
							string text = request.UserAgent.ToUpperInvariant();
							if (!string.IsNullOrEmpty(text))
							{
								int i = 0;
								while (i < SPSqlIoMonitor.s_AgentCount)
								{
									if (text.IndexOf(SPSqlIoMonitor.s_Agent[i, 0], StringComparison.Ordinal) >= 0)
									{
										if (flag)
										{
											return string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[]
											{
												"Cobalt",
												SPSqlIoMonitor.s_Agent[i, 1]
											});
										}
										return SPSqlIoMonitor.s_Agent[i, 1];
									}
									else
									{
										i++;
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
							return string.Format(CultureInfo.InvariantCulture, "{0} (Unknown)", new object[] { "Cobalt" });
						}
					}
					if (SPSqlIoMonitor.s_InstanceName == null)
					{
						SPSqlIoMonitor.s_InstanceName = SPSqlIoMonitor.GetInstanceName();
					}
				}
				catch
				{
				}
				if (SPSqlIoMonitor.s_InstanceName != null)
				{
					return SPSqlIoMonitor.s_InstanceName;
				}
				return "unknown";
			}
		}

		// Token: 0x06014A06 RID: 84486 RVA: 0x007FB5FC File Offset: 0x007F97FC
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

		// Token: 0x06014A08 RID: 84488 RVA: 0x007FB648 File Offset: 0x007F9848
		// Note: this type is marked as 'beforefieldinit'.
		static SPSqlIoMonitor()
		{
			string[,] array = new string[15, 2];
			array[0, 0] = "MICROSOFT WORD";
			array[0, 1] = "Word";
			array[1, 0] = "OFFICE WORD";
			array[1, 1] = "Word";
			array[2, 0] = "MS SEARCH";
			array[2, 1] = "Search Robot";
			array[3, 0] = "MICROSOFT ONENOTE";
			array[3, 1] = "OneNote";
			array[4, 0] = "OFFICE ONENOTE";
			array[4, 1] = "OneNote";
			array[5, 0] = "OFFICE OUTLOOK SOCIAL CONNECTOR";
			array[5, 1] = "Outlook Social Connector";
			array[6, 0] = "MSFRONTPAGE";
			array[6, 1] = "FrontPage";
			array[7, 0] = "MICROSOFT POWERPOINT";
			array[7, 1] = "PowerPoint";
			array[8, 0] = "OFFICE POWERPOINT";
			array[8, 1] = "PowerPoint";
			array[9, 0] = "WEBDAV";
			array[9, 1] = "WebDAV";
			array[10, 0] = "OFFICE SHAREPOINT WORKSPACE";
			array[10, 1] = "SharePoint Workspace";
			array[11, 0] = "MICROSOFT OUTLOOK";
			array[11, 1] = "Outlook";
			array[12, 0] = "OFFICE OUTLOOK";
			array[12, 1] = "Outlook";
			array[13, 0] = "OFFICE EXCEL";
			array[13, 1] = "Excel";
			array[14, 0] = "MICROSOFT EXCEL";
			array[14, 1] = "Excel";
			SPSqlIoMonitor.s_Agent = array;
			SPSqlIoMonitor.s_AgentCount = SPSqlIoMonitor.s_Agent.Length / 2;
			SPSqlIoMonitor.s_InstanceName = null;
		}

		// Token: 0x0400D739 RID: 55097
		private static ConcurrentDictionary<string, SPSqlIoMonitorData> s_Data = new ConcurrentDictionary<string, SPSqlIoMonitorData>();

		// Token: 0x0400D73A RID: 55098
		private static bool? s_Enabled = null;

		// Token: 0x0400D73B RID: 55099
		private static string[,] s_Agent;

		// Token: 0x0400D73C RID: 55100
		private static int s_AgentCount;

		// Token: 0x0400D73D RID: 55101
		private static string s_InstanceName;
	}
}
