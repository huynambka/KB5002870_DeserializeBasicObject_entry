using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BA8 RID: 2984
	public sealed class SPSimpleUsageEventLog : SPUsageProvider
	{
		// Token: 0x170024CE RID: 9422
		// (get) Token: 0x06007E57 RID: 32343 RVA: 0x0039A73F File Offset: 0x0039893F
		public override bool ProvisionSchema
		{
			get
			{
				return this.UsageDatabaseEnabled;
			}
		}

		// Token: 0x170024CF RID: 9423
		// (get) Token: 0x06007E58 RID: 32344 RVA: 0x0039A748 File Offset: 0x00398948
		public override string Description
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					SPResource.GetString("SPSimpleUsageEventLogDescription", new object[0]),
					this.Name
				});
			}
		}

		// Token: 0x170024D0 RID: 9424
		// (get) Token: 0x06007E59 RID: 32345 RVA: 0x0039A788 File Offset: 0x00398988
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPSimpleUsageEventLogTitle", new object[0]);
			}
		}

		// Token: 0x170024D1 RID: 9425
		// (get) Token: 0x06007E5A RID: 32346 RVA: 0x0039A79A File Offset: 0x0039899A
		public override string TableName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170024D2 RID: 9426
		// (get) Token: 0x06007E5B RID: 32347 RVA: 0x0039A7AC File Offset: 0x003989AC
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.tableColumns == null)
				{
					List<SPColumnDefinition> list = new List<SPColumnDefinition>();
					SPPersistedColumnDefinitionCollection sppersistedColumnDefinitionCollection = new SPPersistedColumnDefinitionCollection(this);
					List<SPPersistedColumnDefinition> list2 = sppersistedColumnDefinitionCollection.OrderBy<SPPersistedColumnDefinition, int>((SPPersistedColumnDefinition c) => c.Order).ToList<SPPersistedColumnDefinition>();
					foreach (SPPersistedColumnDefinition sppersistedColumnDefinition in list2)
					{
						list.Add(new SPColumnDefinition(sppersistedColumnDefinition.Name, sppersistedColumnDefinition.Type, sppersistedColumnDefinition.Size));
					}
					this.tableColumns = list;
				}
				return this.tableColumns;
			}
		}

		// Token: 0x170024D3 RID: 9427
		// (get) Token: 0x06007E5C RID: 32348 RVA: 0x0039A860 File Offset: 0x00398A60
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPLogEventUsageEntry);
			}
		}

		// Token: 0x06007E5D RID: 32349 RVA: 0x0039A86C File Offset: 0x00398A6C
		public SPSimpleUsageEventLog()
		{
		}

		// Token: 0x06007E5E RID: 32350 RVA: 0x0039A874 File Offset: 0x00398A74
		public SPSimpleUsageEventLog(SPFarm farm)
			: base(farm, string.Empty)
		{
		}

		// Token: 0x06007E5F RID: 32351 RVA: 0x0039A884 File Offset: 0x00398A84
		public SPSimpleUsageEventLog(SPFarm farm, string eventName)
			: base(farm, eventName)
		{
			if (SPSimpleUsageEventLogConfiguration.Instance.EventsSettings.ContainsKey(eventName))
			{
				this.UsageDatabaseEnabled = SPSimpleUsageEventLogConfiguration.Instance.EventsSettings[eventName].ToUsageDB;
				ULS.SendTraceTag(17847951U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SLAPI Event: {0} logging to CIL: {1}", new object[] { eventName, base.CILLoggingEnabled });
				return;
			}
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x06007E60 RID: 32352 RVA: 0x0039A904 File Offset: 0x00398B04
		public static void WriteLog(string eventName, Dictionary<string, object> customProperties)
		{
			SPLogEventUsageEntry splogEventUsageEntry = new SPLogEventUsageEntry(eventName, customProperties);
			SPSimpleUsageEventLog.LogUsageEvent(splogEventUsageEntry, false);
		}

		// Token: 0x06007E61 RID: 32353 RVA: 0x0039A920 File Offset: 0x00398B20
		public static void WriteLog(string eventName)
		{
			SPLogEventUsageEntry splogEventUsageEntry = new SPLogEventUsageEntry(eventName, null);
			SPSimpleUsageEventLog.LogUsageEvent(splogEventUsageEntry, false);
		}

		// Token: 0x06007E62 RID: 32354 RVA: 0x0039A93C File Offset: 0x00398B3C
		internal static void WriteLog(string eventName, Dictionary<string, object> customProperties, Guid correlationId)
		{
			SPLogEventUsageEntry splogEventUsageEntry = new SPLogEventUsageEntry(eventName, customProperties, correlationId);
			SPSimpleUsageEventLog.LogUsageEvent(splogEventUsageEntry, false);
		}

		// Token: 0x06007E63 RID: 32355 RVA: 0x0039A95C File Offset: 0x00398B5C
		public static void WriteLog(SPSimpleUsageEvent usageEvent)
		{
			GenerateSlapiLogForEvent generateSlapiLogForEvent = new GenerateSlapiLogForEvent();
			generateSlapiLogForEvent.WriteLog(usageEvent);
		}

		// Token: 0x06007E64 RID: 32356 RVA: 0x0039A978 File Offset: 0x00398B78
		public static void LogUsageEvent(SPLogEventUsageEntry eventUsageEntry, bool invokedFromNativeCode = false)
		{
			try
			{
				if (SPGlobal.IsSPO || SPSimpleUsageEvent.OnPremEvents.Contains(eventUsageEntry.ParentInstanceName))
				{
					SPUsageManager local = SPUsageManager.Local;
					if (local == null)
					{
						ULS.SendTraceTag(3539542U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSimpleUsageEventLog: Usage manager is null.");
					}
					else
					{
						bool flag;
						if (invokedFromNativeCode)
						{
							flag = local.LogUsageNative(eventUsageEntry);
						}
						else
						{
							flag = local.LogUsage(eventUsageEntry);
						}
						if (!flag)
						{
							ULS.SendTraceTag(3539543U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSimpleUsageEventLog: Writing usage log failed.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3539544U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSimpleUsageEventLog: Writing usage log failed with exception: " + ex.ToString());
			}
		}

		// Token: 0x06007E65 RID: 32357 RVA: 0x0039AA30 File Offset: 0x00398C30
		public override SPUsageEntry ParseLogFileEntry(object[] values)
		{
			return new SPLogEventUsageEntry(this.Name, false, values, this.Columns);
		}

		// Token: 0x06007E66 RID: 32358 RVA: 0x0039AA45 File Offset: 0x00398C45
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
			if (this.UsageDatabaseEnabled)
			{
				base.ImportEntries(usageEntries);
			}
		}

		// Token: 0x04004780 RID: 18304
		private List<SPColumnDefinition> tableColumns;
	}
}
