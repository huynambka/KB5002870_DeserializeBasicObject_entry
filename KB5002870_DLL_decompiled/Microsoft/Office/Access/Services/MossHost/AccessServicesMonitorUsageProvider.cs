using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
[Guid("FAAB5958-249B-4E03-B7B5-E67238FAF80E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessServicesMonitorUsageProvider : SPUsageProvider
{
	internal const string ServerColumn = "Server";

	internal const string WorkloadColumn = "Workload";

	internal const string ConnectivityColumn = "Connectivity";

	internal const string DatabasesOnlineColumn = "Databases_Online";

	internal const string DatabasesTotalColumn = "Databases_Total";

	private const string MonitorTableName = "AccessServicesMonitoring";

	private IList<SPColumnDefinition> m_columns;

	public override string Description => StringManager.GetString(StringManager.StringId.Description_AccessServicesMonitorUsageProvider);

	public override string TableName => "AccessServicesMonitoring";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			if (m_columns == null)
			{
				m_columns = new List<SPColumnDefinition>();
				m_columns.Add(new SPColumnDefinition("Server", SqlDbType.VarChar, 64));
				m_columns.Add(new SPColumnDefinition("Workload", SqlDbType.VarChar, 64));
				m_columns.Add(new SPColumnDefinition("Connectivity", SqlDbType.VarChar, 256));
				m_columns.Add(new SPColumnDefinition("Databases_Online", SqlDbType.Int));
				m_columns.Add(new SPColumnDefinition("Databases_Total", SqlDbType.Int));
			}
			return m_columns;
		}
	}

	public override Type UsageEntryType => typeof(AccessServicesMonitorUsageEntry);

	public AccessServicesMonitorUsageProvider()
	{
	}

	[CLSCompliant(false)]
	public AccessServicesMonitorUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public static bool Register()
	{
		ULS.SendTraceTag(2402529u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Enabling AccessServicesMonitorUsageProvider");
		AccessServicesMonitorUsageProvider local = SPUsageDefinition.GetLocal<AccessServicesMonitorUsageProvider>();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(2402530u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorUsageProvider succesfully enabled");
			return true;
		}
		ULS.SendTraceTag(2402531u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Enabling AccessServicesMonitorUsageProvider failed");
		return false;
	}

	public static bool Unregister()
	{
		ULS.SendTraceTag(2404352u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Disabling AccessServicesMonitorUsageProvider");
		AccessServicesMonitorUsageProvider local = SPUsageDefinition.GetLocal<AccessServicesMonitorUsageProvider>();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = false;
			((SPPersistedObject)local).Update();
			((SPPersistedObject)local).Delete();
			ULS.SendTraceTag(2404353u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorUsageProvider succesfully disabled");
			return true;
		}
		ULS.SendTraceTag(2404354u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Disabling AccessServicesMonitorUsageProvider failed");
		return false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] objArray)
	{
		try
		{
			return (SPUsageEntry)(object)new AccessServicesMonitorUsageEntry(objArray);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2404355u, ULSCat.msoulscat_ACCSRV_Administration, ex, "AccessServicesMonitorUsageProvider: Unable to parse the Log file entry");
			throw;
		}
	}

	public static void WriteUsageData(string serverName, string workload, string connectivity, int databasesOnline, int databasesTotal)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				AccessServicesMonitorUsageEntry accessServicesMonitorUsageEntry = new AccessServicesMonitorUsageEntry(serverName, workload, connectivity, databasesOnline, databasesTotal);
				if (!local.LogUsage((SPUsageEntry)(object)accessServicesMonitorUsageEntry))
				{
					ULS.SendTraceTag(2404356u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "AccessServicesMonitorUsageProvider: Writing usage log failed for server name : {0}, workload: {1}", accessServicesMonitorUsageEntry.ServerName, accessServicesMonitorUsageEntry.Workload);
				}
				else
				{
					ULS.SendTraceTag(2404357u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesMonitorUsageProvider: Usage Log written successfully for server name : {0}, workload: {1}", accessServicesMonitorUsageEntry.ServerName, accessServicesMonitorUsageEntry.Workload);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2404358u, ULSCat.msoulscat_ACCSRV_Administration, ex, "AccessServicesMonitorUsageProvider: Unable to write usage data.");
		}
	}
}
