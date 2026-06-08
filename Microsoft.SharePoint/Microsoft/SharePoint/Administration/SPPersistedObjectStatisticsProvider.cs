using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC3 RID: 3011
	[Guid("C45B9EC7-F204-4AF5-98C2-C80D6E618DCC")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPersistedObjectStatisticsProvider : SPUsageProvider
	{
		// Token: 0x06007F7C RID: 32636 RVA: 0x0039EEFC File Offset: 0x0039D0FC
		public SPPersistedObjectStatisticsProvider()
		{
		}

		// Token: 0x06007F7D RID: 32637 RVA: 0x0039F004 File Offset: 0x0039D204
		public SPPersistedObjectStatisticsProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002535 RID: 9525
		// (get) Token: 0x06007F7E RID: 32638 RVA: 0x0039F035 File Offset: 0x0039D235
		public override string TableName
		{
			get
			{
				return "SPPersistedObjectStatistics";
			}
		}

		// Token: 0x17002536 RID: 9526
		// (get) Token: 0x06007F7F RID: 32639 RVA: 0x0039F03C File Offset: 0x0039D23C
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x17002537 RID: 9527
		// (get) Token: 0x06007F80 RID: 32640 RVA: 0x0039F049 File Offset: 0x0039D249
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPPersistedObjectStatisticsEntry);
			}
		}

		// Token: 0x17002538 RID: 9528
		// (get) Token: 0x06007F81 RID: 32641 RVA: 0x0039F055 File Offset: 0x0039D255
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPPersistedObjectStatisticsJobDefinitionDisplayName", new object[0]);
			}
		}

		// Token: 0x06007F82 RID: 32642 RVA: 0x0039F067 File Offset: 0x0039D267
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPPersistedObjectStatisticsEntry(value);
		}

		// Token: 0x06007F83 RID: 32643 RVA: 0x0039F070 File Offset: 0x0039D270
		internal static void LogSPPersistedObjectStatistic(Guid objectId, string objectType, string objectName, SPPersistedObjectOperation operation, int countOfChildObjectsAffected, SPMonitoredScope scope)
		{
			try
			{
				SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
				SPCPUCycleCounter monitor2 = scope.GetMonitor<SPCPUCycleCounter>();
				int milliseconds = monitor.ElapsedTime.Milliseconds;
				if (milliseconds < 25 && operation != SPPersistedObjectOperation.DeleteObject && operation != SPPersistedObjectOperation.StoreObject)
				{
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856078U), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LogSPPersistedObjectStatistic - operation {0} duration too low to log. Duration {1}ms.", new object[] { operation, milliseconds }));
				}
				else
				{
					long num = 0L;
					if (monitor2 != null)
					{
						num = Convert.ToInt64(monitor2.ValueInMS, CultureInfo.InvariantCulture);
					}
					string text = "SPUsageManager.Local";
					SPUsageManager spusageManager = SPThreadContext.Items[text] as SPUsageManager;
					if (spusageManager == null)
					{
						ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856079U), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "UsageManager is null.");
					}
					else
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[] { objectId, operation });
						if (SPThreadContext.Get(text2) != null)
						{
							ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856080U), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Not collecting usage for ObjectType:{0}, ObjectName:{1}, Operation:{2}, to avoid recursive calls.", new object[] { objectType, objectName, operation }));
						}
						else
						{
							SPUsageManager local = SPUsageManager.Local;
							if (local != null)
							{
								SPThreadContext.Set(text2, new object());
								SPPersistedObjectStatisticsEntry sppersistedObjectStatisticsEntry = new SPPersistedObjectStatisticsEntry
								{
									ObjectId = objectId,
									ObjectType = objectType,
									ObjectName = objectName,
									Operation = operation.ToString(),
									CountOfChildObjectsAffected = countOfChildObjectsAffected,
									IsUserRequest = SPPersistedObjectStatisticsProvider.IsUserRequest(),
									TotalDurationMs = milliseconds,
									CPUDuration = num,
									ProcessName = SPSecurity.ProcessName,
									ProcessId = SPSecurity.ProcessId
								};
								local.LogUsage(sppersistedObjectStatisticsEntry);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856081U), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception logging into usage: {0}", new object[] { ex.ToString() }) });
			}
		}

		// Token: 0x06007F84 RID: 32644 RVA: 0x0039F2DC File Offset: 0x0039D4DC
		private static bool IsUserRequest()
		{
			bool flag = false;
			if (SPSecurity.CurrentProcessIsWebServer() && HttpContext.Current != null && !SPSecurity.AdministrationAllowedInCurrentProcess)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400480C RID: 18444
		private const string name = "SPPersistedObjectStatistics";

		// Token: 0x0400480D RID: 18445
		private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
		{
			new SPColumnDefinition("ObjectId", SqlDbType.UniqueIdentifier),
			new SPColumnDefinition("ObjectType", SqlDbType.NVarChar, 256),
			new SPColumnDefinition("ObjectName", SqlDbType.NVarChar, 256),
			new SPColumnDefinition("Operation", SqlDbType.NVarChar, 128),
			new SPColumnDefinition("CountOfChildObjectsAffected", SqlDbType.Int),
			new SPColumnDefinition("IsUserRequest", SqlDbType.Bit),
			new SPColumnDefinition("TotalDurationMs", SqlDbType.Int),
			new SPColumnDefinition("CPUDuration", SqlDbType.BigInt),
			new SPColumnDefinition("ProcessName", SqlDbType.NVarChar, 128),
			new SPColumnDefinition("ProcessId", SqlDbType.Int)
		});
	}
}
