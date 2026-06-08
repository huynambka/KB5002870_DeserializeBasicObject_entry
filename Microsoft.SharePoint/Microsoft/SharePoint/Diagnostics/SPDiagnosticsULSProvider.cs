using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D2 RID: 6610
	[Guid("AA4331A5-C5D3-44ae-9E19-257052D8BAA1")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsULSProvider : SPDiagnosticsProvider
	{
		// Token: 0x06010A81 RID: 68225 RVA: 0x00663C87 File Offset: 0x00661E87
		public SPDiagnosticsULSProvider()
		{
		}

		// Token: 0x06010A82 RID: 68226 RVA: 0x00663C8F File Offset: 0x00661E8F
		public SPDiagnosticsULSProvider(SPService service)
			: base(SPResource.GetString("SPDiagnosticsULSProviderTitle", new object[0]), "job-diagnostics-uls-provider", "every 10 minutes", service, SPJobLockType.None)
		{
			this.m_Level = ULSLogFileProcessor.TraceLevel.Monitorable;
		}

		// Token: 0x1700529E RID: 21150
		// (get) Token: 0x06010A83 RID: 68227 RVA: 0x00663CBB File Offset: 0x00661EBB
		// (set) Token: 0x06010A84 RID: 68228 RVA: 0x00663CC3 File Offset: 0x00661EC3
		public TraceSeverity Level
		{
			get
			{
				return (TraceSeverity)this.m_Level;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ULSLogFileProcessor.TraceLevel), (int)value))
				{
					throw new ArgumentException("Level");
				}
				this.m_Level = (ULSLogFileProcessor.TraceLevel)value;
			}
		}

		// Token: 0x1700529F RID: 21151
		// (get) Token: 0x06010A85 RID: 68229 RVA: 0x00663CEE File Offset: 0x00661EEE
		public IList<string> IncludedEventIDs
		{
			get
			{
				if (this.m_EventIDsIncluded == null)
				{
					this.m_EventIDsIncluded = new List<string>();
				}
				return this.m_EventIDsIncluded;
			}
		}

		// Token: 0x170052A0 RID: 21152
		// (get) Token: 0x06010A86 RID: 68230 RVA: 0x00663D09 File Offset: 0x00661F09
		public IList<string> ExcludedEventIDs
		{
			get
			{
				if (this.m_EventIDsExcluded == null)
				{
					this.m_EventIDsExcluded = new List<string>();
				}
				return this.m_EventIDsExcluded;
			}
		}

		// Token: 0x170052A1 RID: 21153
		// (get) Token: 0x06010A87 RID: 68231 RVA: 0x00663D24 File Offset: 0x00661F24
		public override string TableName
		{
			get
			{
				return "ULSTraceLog";
			}
		}

		// Token: 0x170052A2 RID: 21154
		// (get) Token: 0x06010A88 RID: 68232 RVA: 0x00663D2C File Offset: 0x00661F2C
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("ProcessID", SqlDbType.Int),
					new SPColumnDefinition("ProcessName", SqlDbType.NVarChar, 32),
					new SPColumnDefinition("ThreadID", SqlDbType.Int),
					new SPColumnDefinition("Area", SqlDbType.NVarChar, 32),
					new SPColumnDefinition("Category", SqlDbType.NVarChar, 32),
					new SPColumnDefinition("Level", SqlDbType.NVarChar, 16),
					new SPColumnDefinition("EventID", SqlDbType.NVarChar, 15),
					new SPColumnDefinition("Message", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier)
				};
			}
		}

		// Token: 0x170052A3 RID: 21155
		// (get) Token: 0x06010A89 RID: 68233 RVA: 0x00663DEB File Offset: 0x00661FEB
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDiagnosticsULSProviderDescription", new object[0]);
			}
		}

		// Token: 0x06010A8A RID: 68234 RVA: 0x00663E00 File Offset: 0x00662000
		public override void Sync()
		{
			ULS.SendTraceTag(1634560312U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "SPDiagnosticsULSProvider.Sync");
			try
			{
				string machineName = Environment.MachineName;
				DateTime dateTime = base.GetLastSyncUtc(machineName).ToLocalTime();
				if ((DateTime.Now - dateTime).TotalDays > 1.0)
				{
					dateTime = DateTime.Now.AddDays(-1.0);
				}
				ULSLogFileProcessor.TraceLevel level = this.m_Level;
				ULSLogFileProcessor.Configuration configuration;
				configuration.File = null;
				configuration.Directory = ULSLogFileProcessor.GetTraceDirectory();
				configuration.ContextKey = null;
				configuration.AssembleMessages = true;
				configuration.ForwardScan = true;
				configuration.Filter = new ULSLogFileProcessor.FilterDefinition
				{
					StartTime = dateTime.AddMilliseconds(1.0),
					EndTime = DateTime.Now,
					ExcludeNestedCorrelation = false,
					Level = level,
					EventIDIncluded = ((this.m_EventIDsIncluded == null) ? null : this.m_EventIDsIncluded.ToArray()),
					EventIDExcluded = ((this.m_EventIDsExcluded == null) ? null : this.m_EventIDsExcluded.ToArray())
				};
				ULSLogFileProcessor ulslogFileProcessor = new ULSLogFileProcessor(configuration);
				int num = 0;
				using (SPBulkUsageDBProcessor spbulkUsageDBProcessor = new SPBulkUsageDBProcessor(this.TableName, base.SqlSession))
				{
					foreach (LogFileEntry logFileEntry in ulslogFileProcessor.GetRecords())
					{
						int num2 = 0;
						string text = string.Empty;
						int num3 = logFileEntry.Process.IndexOf("(0x", StringComparison.OrdinalIgnoreCase);
						int num4 = logFileEntry.Process.LastIndexOf(")", StringComparison.OrdinalIgnoreCase);
						if (num3 > 0 && num4 > 0 && num4 - num3 > 3)
						{
							if (int.TryParse(logFileEntry.Process.Substring(num3 + 3, num4 - num3 - 3), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num2))
							{
								text = logFileEntry.Process.Substring(0, num3 - 1);
							}
							else
							{
								text = "0x0";
							}
						}
						spbulkUsageDBProcessor.WriteToCache(logFileEntry.Timestamp.ToUniversalTime(), this.Columns, machineName, new object[]
						{
							num2,
							text,
							logFileEntry.ThreadID,
							logFileEntry.Area,
							logFileEntry.Category,
							ULSLogFileProcessor.ParseLevel(logFileEntry.Level).ToString(),
							logFileEntry.EventID,
							logFileEntry.Message,
							logFileEntry.Correlation
						});
						if (num++ > 10000)
						{
							spbulkUsageDBProcessor.SubmitCacheDataToDatabase();
							num = 0;
						}
					}
					spbulkUsageDBProcessor.SubmitCacheDataToDatabase();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1634560313U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "SPDiagnosticsULSProvider:  Exception thrown while writing event to logging db: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0400AA79 RID: 43641
		[Persisted]
		private ULSLogFileProcessor.TraceLevel m_Level;

		// Token: 0x0400AA7A RID: 43642
		[Persisted]
		private List<string> m_EventIDsIncluded;

		// Token: 0x0400AA7B RID: 43643
		[Persisted]
		private List<string> m_EventIDsExcluded;
	}
}
