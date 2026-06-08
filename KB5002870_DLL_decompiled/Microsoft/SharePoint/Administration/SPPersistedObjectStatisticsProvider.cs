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

namespace Microsoft.SharePoint.Administration;

[Guid("C45B9EC7-F204-4AF5-98C2-C80D6E618DCC")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPersistedObjectStatisticsProvider : SPUsageProvider
{
	private const string name = "SPPersistedObjectStatistics";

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

	public override string TableName => "SPPersistedObjectStatistics";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPPersistedObjectStatisticsEntry);

	public override string Description => SPResource.GetString("SPPersistedObjectStatisticsJobDefinitionDisplayName");

	public SPPersistedObjectStatisticsProvider()
	{
	}

	public SPPersistedObjectStatisticsProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPPersistedObjectStatisticsEntry(value);
	}

	internal static void LogSPPersistedObjectStatistic(Guid objectId, string objectType, string objectName, SPPersistedObjectOperation operation, int countOfChildObjectsAffected, SPMonitoredScope scope)
	{
		try
		{
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			SPCPUCycleCounter monitor2 = scope.GetMonitor<SPCPUCycleCounter>();
			int milliseconds = monitor.ElapsedTime.Milliseconds;
			if (milliseconds < 25 && operation != SPPersistedObjectOperation.DeleteObject && operation != SPPersistedObjectOperation.StoreObject)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856078u), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "LogSPPersistedObjectStatistic - operation {0} duration too low to log. Duration {1}ms.", new object[2] { operation, milliseconds }));
				return;
			}
			long cPUDuration = 0L;
			if (monitor2 != null)
			{
				cPUDuration = Convert.ToInt64(monitor2.ValueInMS, CultureInfo.InvariantCulture);
			}
			string key = "SPUsageManager.Local";
			SPUsageManager sPUsageManager = SPThreadContext.Items[key] as SPUsageManager;
			if (sPUsageManager == null)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856079u), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "UsageManager is null.");
				return;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { objectId, operation });
			if (SPThreadContext.Get(text) != null)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856080u), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Not collecting usage for ObjectType:{0}, ObjectName:{1}, Operation:{2}, to avoid recursive calls.", new object[3] { objectType, objectName, operation }));
				return;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				SPThreadContext.Set(text, new object());
				SPPersistedObjectStatisticsEntry sPPersistedObjectStatisticsEntry = new SPPersistedObjectStatisticsEntry();
				sPPersistedObjectStatisticsEntry.ObjectId = objectId;
				sPPersistedObjectStatisticsEntry.ObjectType = objectType;
				sPPersistedObjectStatisticsEntry.ObjectName = objectName;
				sPPersistedObjectStatisticsEntry.Operation = operation.ToString();
				sPPersistedObjectStatisticsEntry.CountOfChildObjectsAffected = countOfChildObjectsAffected;
				sPPersistedObjectStatisticsEntry.IsUserRequest = IsUserRequest();
				sPPersistedObjectStatisticsEntry.TotalDurationMs = milliseconds;
				sPPersistedObjectStatisticsEntry.CPUDuration = cPUDuration;
				sPPersistedObjectStatisticsEntry.ProcessName = SPSecurity.ProcessName;
				sPPersistedObjectStatisticsEntry.ProcessId = SPSecurity.ProcessId;
				SPPersistedObjectStatisticsEntry usageEntry = sPPersistedObjectStatisticsEntry;
				local.LogUsage(usageEntry);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(23856081u), ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception logging into usage: {0}", new object[1] { ex.ToString() }));
		}
	}

	private static bool IsUserRequest()
	{
		bool result = false;
		if (SPSecurity.CurrentProcessIsWebServer() && HttpContext.Current != null && !SPSecurity.AdministrationAllowedInCurrentProcess)
		{
			result = true;
		}
		return result;
	}
}
