using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
[Guid("84456630-DA01-4572-B610-68BF855B1912")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessServicesResourceConsumptionProvider : SPUsageProvider, IAccessServicesResourceConsumptionProvider
{
	private const string AccessServicesResourceConsumptionProviderTableName = "AccessServicesResourceConsumption";

	private IList<SPColumnDefinition> m_columns;

	public override string Description => StringManager.GetString(StringManager.StringId.Description_AccessServicesResourceConsumptionProvider);

	public override string TableName => "AccessServicesResourceConsumption";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			if (m_columns == null)
			{
				m_columns = new List<SPColumnDefinition>();
				m_columns.Add(new SPColumnDefinition(AccessServicesResourceConsumptionEntry.SessionIDColName, SqlDbType.NVarChar, 2048));
				m_columns.Add(new SPColumnDefinition(AccessServicesResourceConsumptionEntry.AppIDColName, SqlDbType.NVarChar, 2048));
				m_columns.Add(new SPColumnDefinition(AccessServicesResourceConsumptionEntry.CurrentUserColName, SqlDbType.NVarChar, 2048));
				m_columns.Add(new SPColumnDefinition(AccessServicesResourceConsumptionEntry.SessionDurationColName, SqlDbType.Float));
				m_columns.Add(new SPColumnDefinition(AccessServicesResourceConsumptionEntry.CpuTimeColName, SqlDbType.Float));
				m_columns.Add(new SPColumnDefinition(AccessServicesResourceConsumptionEntry.CurrMemoryColName, SqlDbType.BigInt));
				m_columns.Add(new SPColumnDefinition(AccessServicesResourceConsumptionEntry.CurrCpuUseColName, SqlDbType.Int));
			}
			return m_columns;
		}
	}

	public override Type UsageEntryType => typeof(AccessServicesResourceConsumptionEntry);

	public static AccessServicesResourceConsumptionProvider Local => SPUsageDefinition.GetLocal<AccessServicesResourceConsumptionProvider>();

	public AccessServicesResourceConsumptionProvider()
	{
	}

	[CLSCompliant(false)]
	public AccessServicesResourceConsumptionProvider(SPFarm farm)
		: base(farm)
	{
	}

	public static bool Register()
	{
		ULS.SendTraceTag(2406428u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Enabling AccessServicesResourceConsumptionProvider");
		AccessServicesResourceConsumptionProvider local = Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(2406429u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesResourceConsumptionProvider succesfully enabled");
			return true;
		}
		ULS.SendTraceTag(2406430u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Enabling AccessServicesResourceConsumptionProvider failed");
		return false;
	}

	public static bool Unregister()
	{
		ULS.SendTraceTag(2406431u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Disabling AccessServicesResourceConsumptionProvider");
		AccessServicesResourceConsumptionProvider local = Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = false;
			((SPPersistedObject)local).Update();
			((SPPersistedObject)local).Delete();
			ULS.SendTraceTag(2406432u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesResourceConsumptionProvider succesfully disabled");
			return true;
		}
		ULS.SendTraceTag(2406433u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Disabling AccessServicesResourceConsumptionProvider failed");
		return false;
	}

	[CLSCompliant(false)]
	public override SPUsageEntry ParseLogFileEntry(object[] objArray)
	{
		try
		{
			return (SPUsageEntry)(object)new AccessServicesResourceConsumptionEntry(objArray);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2406434u, ULSCat.msoulscat_ACCSRV_Administration, ex, "AccessServicesResourceConsumptionProvider: Unable to parse the Log file entry");
			throw;
		}
	}

	public void WriteUsageData(string sessionId, string appId, string currentUser, double sessionDuration, double cpuTime, long currMemory, int currCpuUse)
	{
		SPUsageManager local = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			AccessServicesResourceConsumptionEntry accessServicesResourceConsumptionEntry = new AccessServicesResourceConsumptionEntry();
			accessServicesResourceConsumptionEntry.SessionId = sessionId;
			accessServicesResourceConsumptionEntry.AppId = appId;
			accessServicesResourceConsumptionEntry.CurrentUser = currentUser;
			accessServicesResourceConsumptionEntry.SessionDuration = sessionDuration;
			accessServicesResourceConsumptionEntry.CpuTime = cpuTime;
			accessServicesResourceConsumptionEntry.CurrMemory = currMemory;
			accessServicesResourceConsumptionEntry.CurrCpuUse = currCpuUse;
			if (!local.LogUsage((SPUsageEntry)(object)accessServicesResourceConsumptionEntry))
			{
				ULS.SendTraceTag(2406435u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesResourceConsumptionProvider:Writing log usage failed for Session ID : {0} App ID: {1} Current User: {2} Session Duration (ms): {3} Cpu time (ms): {4} Current Memory (bytes): {5} Cpu usage (%): {6}", accessServicesResourceConsumptionEntry.SessionId, accessServicesResourceConsumptionEntry.AppId, accessServicesResourceConsumptionEntry.CurrentUser, accessServicesResourceConsumptionEntry.SessionDuration, accessServicesResourceConsumptionEntry.CpuTime, accessServicesResourceConsumptionEntry.CurrMemory, accessServicesResourceConsumptionEntry.CurrCpuUse);
			}
			else
			{
				ULS.SendTraceTag(2406464u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesResourceConsumptionProvider: Usage Log written successfully for Session ID : {0} App ID: {1} Current User: {2} Session Duration (ms): {3} Cpu time (ms): {4} Current Memory (bytes): {5} Cpu usage (%): {6}", accessServicesResourceConsumptionEntry.SessionId, accessServicesResourceConsumptionEntry.AppId, accessServicesResourceConsumptionEntry.CurrentUser, accessServicesResourceConsumptionEntry.SessionDuration, accessServicesResourceConsumptionEntry.CpuTime, accessServicesResourceConsumptionEntry.CurrMemory, accessServicesResourceConsumptionEntry.CurrCpuUse);
			}
		}
	}
}
