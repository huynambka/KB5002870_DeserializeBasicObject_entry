using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019C6 RID: 6598
	[Guid("8923E8C1-E1E9-48b1-9874-3EE67552C4CC")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsEventLogProvider : SPDiagnosticsProvider
	{
		// Token: 0x06010A14 RID: 68116 RVA: 0x00660A18 File Offset: 0x0065EC18
		public SPDiagnosticsEventLogProvider()
		{
		}

		// Token: 0x06010A15 RID: 68117 RVA: 0x00660A20 File Offset: 0x0065EC20
		public SPDiagnosticsEventLogProvider(SPService service)
			: base(SPResource.GetString("SPDiagnosticsEventLogProviderTitle", new object[0]), "job-diagnostics-event-log-provider", "every 1 minutes", service, SPJobLockType.None)
		{
			this.m_ExcludedEvents = new List<ushort>();
			this.m_ExcludedEvents.Add(10016);
		}

		// Token: 0x17005279 RID: 21113
		// (get) Token: 0x06010A16 RID: 68118 RVA: 0x00660A5F File Offset: 0x0065EC5F
		public IList<ushort> ExcludedEvents
		{
			get
			{
				if (this.m_ExcludedEvents == null)
				{
					this.m_ExcludedEvents = new List<ushort>();
				}
				return this.m_ExcludedEvents;
			}
		}

		// Token: 0x1700527A RID: 21114
		// (get) Token: 0x06010A17 RID: 68119 RVA: 0x00660A7C File Offset: 0x0065EC7C
		public IList<ushort> IncludedEvents
		{
			get
			{
				if (this.m_IncludedEvents == null)
				{
					this.m_IncludedEvents = new List<ushort>();
					this.m_IncludedEvents.Add(3201);
					this.m_IncludedEvents.Add(3202);
					this.m_IncludedEvents.Add(5074);
					this.m_IncludedEvents.Add(5075);
					this.m_IncludedEvents.Add(5076);
					this.m_IncludedEvents.Add(5077);
					this.m_IncludedEvents.Add(5079);
					this.m_IncludedEvents.Add(5080);
					this.m_IncludedEvents.Add(5117);
					this.m_IncludedEvents.Add(5186);
					this.m_IncludedEvents.Add(1001);
					this.m_IncludedEvents.Add(6);
					this.m_IncludedEvents.Add(106);
					this.m_IncludedEvents.Add(110);
					this.m_IncludedEvents.Add(111);
					this.m_IncludedEvents.Add(112);
					this.m_IncludedEvents.Add(113);
					this.m_IncludedEvents.Add(7034);
					this.m_IncludedEvents.Add(7031);
					this.m_IncludedEvents.Add(3);
					this.m_IncludedEvents.Add(8032);
					this.m_IncludedEvents.Add(8320);
					this.m_IncludedEvents.Add(8062);
					this.m_IncludedEvents.Add(3279);
					this.m_IncludedEvents.Add(8356);
					this.m_IncludedEvents.Add(8357);
					this.m_IncludedEvents.Add(8361);
					this.m_IncludedEvents.Add(8362);
					this.m_IncludedEvents.Add(8363);
					this.m_IncludedEvents.Add(8364);
					this.m_IncludedEvents.Add(8372);
					this.m_IncludedEvents.Add(8373);
					this.m_IncludedEvents.Add(8374);
					this.m_IncludedEvents.Add(8375);
					this.m_IncludedEvents.Add(8376);
					this.m_IncludedEvents.Add(12219);
					this.m_IncludedEvents.Add(12240);
					this.m_IncludedEvents.Add(101);
					this.m_IncludedEvents.Add(104);
					this.m_IncludedEvents.Add(102);
					this.m_IncludedEvents.Add(100);
					this.m_IncludedEvents.Add(41);
					this.m_IncludedEvents.Add(12);
					this.m_IncludedEvents.Add(5615);
					this.m_IncludedEvents.Add(0);
					this.m_IncludedEvents.Add(7777);
					this.m_IncludedEvents.Add(4999);
				}
				return this.m_IncludedEvents;
			}
		}

		// Token: 0x1700527B RID: 21115
		// (get) Token: 0x06010A18 RID: 68120 RVA: 0x00660D68 File Offset: 0x0065EF68
		public override string TableName
		{
			get
			{
				return "NTEventLog";
			}
		}

		// Token: 0x1700527C RID: 21116
		// (get) Token: 0x06010A19 RID: 68121 RVA: 0x00660D70 File Offset: 0x0065EF70
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("LogType", SqlDbType.TinyInt),
					new SPColumnDefinition("Severity", SqlDbType.TinyInt),
					new SPColumnDefinition("Source", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Event", SqlDbType.BigInt),
					new SPColumnDefinition("Category", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Description", SqlDbType.NVarChar, -1)
				};
			}
		}

		// Token: 0x1700527D RID: 21117
		// (get) Token: 0x06010A1A RID: 68122 RVA: 0x00660DF2 File Offset: 0x0065EFF2
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDiagnosticsEventLogProviderDescription", new object[0]);
			}
		}

		// Token: 0x06010A1B RID: 68123 RVA: 0x00660E04 File Offset: 0x0065F004
		public override void Sync()
		{
			ULS.SendTraceTag(862286899U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "SPDiagnosticsEventLogProvider.Sync");
			try
			{
				string text = ManagementDateTimeConverter.ToDmtfDateTime(base.GetLastSyncUtc(Environment.MachineName).ToLocalTime());
				ManagementScope managementScope = new ManagementScope("\\\\.\\root\\CIMV2");
				SelectQuery selectQuery = new SelectQuery("SELECT * FROM Win32_NTLogEvent WHERE TimeGenerated > '" + text + "' AND (Logfile = 'Application' OR Logfile = 'System')");
				this.LogEventSet(managementScope, selectQuery);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942963000U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "EventLogProvider:  Exception thrown while writing event to logging db: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06010A1C RID: 68124 RVA: 0x00660EAC File Offset: 0x0065F0AC
		private void LogEventSet(ManagementScope scope, SelectQuery query)
		{
			using (SPBulkUsageDBProcessor spbulkUsageDBProcessor = new SPBulkUsageDBProcessor(this.TableName, base.SqlSession))
			{
				using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(scope, query))
				{
					foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
					{
						ManagementObject managementObject = (ManagementObject)managementBaseObject;
						try
						{
							ushort num = (ushort)managementObject.Properties["EventCode"].Value;
							if (!this.ExcludedEvents.Contains(num))
							{
								byte b = (byte)managementObject.Properties["EventType"].Value;
								if (b <= 2 || this.IncludedEvents.Contains(num))
								{
									DateTime dateTime = ManagementDateTimeConverter.ToDateTime(managementObject.Properties["TimeGenerated"].Value as string);
									string text = managementObject.Properties["Message"].Value as string;
									if (text == null)
									{
										text = string.Empty;
									}
									string text2 = managementObject.Properties["CategoryString"].Value as string;
									if (string.IsNullOrEmpty(text2))
									{
										text2 = string.Empty;
									}
									DateTime dateTime2 = dateTime.ToUniversalTime();
									bool flag = !string.Equals(managementObject.Properties["Logfile"].Value as string, "Application", StringComparison.Ordinal);
									string text3 = managementObject.Properties["SourceName"].Value as string;
									spbulkUsageDBProcessor.WriteToCache(dateTime2, this.Columns, Environment.MachineName, new object[]
									{
										Convert.ToInt16(flag),
										b,
										text3,
										num,
										text2,
										text
									});
									NTEventLogEntry nteventLogEntry = new NTEventLogEntry(dateTime2, Environment.MachineName, flag, (int)b, text3, (long)((ulong)num), text2, (text.Length > 9000) ? text.Substring(0, 9000) : text);
									SPSimpleUsageEventLog.WriteLog(nteventLogEntry);
								}
							}
						}
						catch (Exception ex)
						{
							SqlException ex2 = ex as SqlException;
							if (ex2.Number == 1105)
							{
								throw;
							}
							ULS.SendTraceTag(942962999U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "EventLogProvider:  Exception thrown while writing event to logging db: {0}", new object[] { ex.ToString() });
						}
					}
				}
				spbulkUsageDBProcessor.SubmitCacheDataToDatabase();
			}
		}

		// Token: 0x06010A1D RID: 68125 RVA: 0x00661190 File Offset: 0x0065F390
		protected override void OnPreCreate()
		{
			SPFarm farm = base.Farm;
			if (farm != null && farm.InitializationSettings.IsEnabled)
			{
				SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
				bool value = initializationSettings.GetValue<bool>("Enableeventlogprovider");
				if (value)
				{
					base.IsDisabled = false;
				}
			}
		}

		// Token: 0x06010A1E RID: 68126 RVA: 0x006611D7 File Offset: 0x0065F3D7
		public override void OnProvisioning()
		{
			base.OnProvisioning();
			SPUsageUtility.CreateTableValuedFunction(this.TableName, "MachineName_LogTime", "@MachineName as nvarchar(128), @StartTime as DateTime, @EndTime as DateTime", "IX_MachineName", "MachineName = @MachineName AND LogTime >= @StartTime AND LogTime < @EndTime");
		}

		// Token: 0x0400AA5E RID: 43614
		[Persisted]
		private List<ushort> m_ExcludedEvents;

		// Token: 0x0400AA5F RID: 43615
		[Persisted]
		private List<ushort> m_IncludedEvents;
	}
}
