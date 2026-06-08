using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

public sealed class SPSimpleUsageEventLog : SPUsageProvider
{
	private List<SPColumnDefinition> tableColumns;

	public override bool ProvisionSchema => UsageDatabaseEnabled;

	public override string Description => string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
	{
		SPResource.GetString("SPSimpleUsageEventLogDescription"),
		Name
	});

	public override string DisplayName => SPResource.GetString("SPSimpleUsageEventLogTitle");

	public override string TableName => Name;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (tableColumns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				SPPersistedColumnDefinitionCollection source = new SPPersistedColumnDefinitionCollection(this);
				List<SPPersistedColumnDefinition> list2 = source.OrderBy((SPPersistedColumnDefinition c) => c.Order).ToList();
				foreach (SPPersistedColumnDefinition item in list2)
				{
					list.Add(new SPColumnDefinition(item.Name, item.Type, item.Size));
				}
				tableColumns = list;
			}
			return tableColumns;
		}
	}

	public override Type UsageEntryType => typeof(SPLogEventUsageEntry);

	public SPSimpleUsageEventLog()
	{
	}

	public SPSimpleUsageEventLog(SPFarm farm)
		: base(farm, string.Empty)
	{
	}

	public SPSimpleUsageEventLog(SPFarm farm, string eventName)
		: base(farm, eventName)
	{
		if (SPSimpleUsageEventLogConfiguration.Instance.EventsSettings.ContainsKey(eventName))
		{
			UsageDatabaseEnabled = SPSimpleUsageEventLogConfiguration.Instance.EventsSettings[eventName].ToUsageDB;
			ULS.SendTraceTag(17847951u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "SLAPI Event: {0} logging to CIL: {1}", eventName, base.CILLoggingEnabled);
		}
		else
		{
			UsageDatabaseEnabled = false;
		}
	}

	public static void WriteLog(string eventName, Dictionary<string, object> customProperties)
	{
		SPLogEventUsageEntry eventUsageEntry = new SPLogEventUsageEntry(eventName, customProperties);
		LogUsageEvent(eventUsageEntry);
	}

	public static void WriteLog(string eventName)
	{
		SPLogEventUsageEntry eventUsageEntry = new SPLogEventUsageEntry(eventName, null);
		LogUsageEvent(eventUsageEntry);
	}

	internal static void WriteLog(string eventName, Dictionary<string, object> customProperties, Guid correlationId)
	{
		SPLogEventUsageEntry eventUsageEntry = new SPLogEventUsageEntry(eventName, customProperties, correlationId);
		LogUsageEvent(eventUsageEntry);
	}

	public static void WriteLog(SPSimpleUsageEvent usageEvent)
	{
		GenerateSlapiLogForEvent generateSlapiLogForEvent = new GenerateSlapiLogForEvent();
		generateSlapiLogForEvent.WriteLog(usageEvent);
	}

	public static void LogUsageEvent(SPLogEventUsageEntry eventUsageEntry, bool invokedFromNativeCode = false)
	{
		try
		{
			if (!SPGlobal.IsSPO && !SPSimpleUsageEvent.OnPremEvents.Contains(eventUsageEntry.ParentInstanceName))
			{
				return;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(3539542u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSimpleUsageEventLog: Usage manager is null.");
				return;
			}
			bool flag = false;
			if (!((!invokedFromNativeCode) ? local.LogUsage(eventUsageEntry) : local.LogUsageNative(eventUsageEntry)))
			{
				ULS.SendTraceTag(3539543u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSimpleUsageEventLog: Writing usage log failed.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3539544u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSimpleUsageEventLog: Writing usage log failed with exception: " + ex.ToString());
		}
	}

	public override SPUsageEntry ParseLogFileEntry(object[] values)
	{
		return new SPLogEventUsageEntry(Name, validateData: false, values, Columns);
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
		if (UsageDatabaseEnabled)
		{
			base.ImportEntries(usageEntries);
		}
	}
}
