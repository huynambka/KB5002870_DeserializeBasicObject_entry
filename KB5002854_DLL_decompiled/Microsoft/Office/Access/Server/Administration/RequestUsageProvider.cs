using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Server.Administration;

internal sealed class RequestUsageProvider : SPUsageProvider
{
	internal const string SubsytemCaption = "Subsystem";

	internal const string OperationCaption = "Operation";

	internal const string WebUrlCaption = "WebUrl";

	internal const string StartTimeCaption = "StartTime";

	internal const string EndTimeCaption = "EndTime";

	internal const string ErrorCaption = "Error";

	internal const string ErrorTypeCaption = "ErrorType";

	internal const string ErrorCodeCaption = "ErrorCode";

	private const string RequestUsageTableName = "AccessServices2010Requests";

	private IList<SPColumnDefinition> m_columns;

	public override string TableName => "AccessServices2010Requests";

	public override string Description => StringManager.GetString(StringManager.StringId.Description_RequestUsageProvider);

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			if (m_columns == null)
			{
				m_columns = new List<SPColumnDefinition>();
				m_columns.Add(new SPColumnDefinition("Subsystem", SqlDbType.NVarChar, 50));
				m_columns.Add(new SPColumnDefinition("Operation", SqlDbType.NVarChar, 100));
				m_columns.Add(new SPColumnDefinition("WebUrl", SqlDbType.NVarChar, 500));
				m_columns.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime2));
				m_columns.Add(new SPColumnDefinition("EndTime", SqlDbType.DateTime2));
				m_columns.Add(new SPColumnDefinition("Error", SqlDbType.NVarChar, 4000));
				m_columns.Add(new SPColumnDefinition("ErrorType", SqlDbType.NVarChar, 100));
				m_columns.Add(new SPColumnDefinition("ErrorCode", SqlDbType.NVarChar, 100));
			}
			return m_columns;
		}
	}

	public override Type UsageEntryType => typeof(RequestUsageEntry);

	public RequestUsageProvider()
	{
	}

	public RequestUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public static bool Register()
	{
		if (!ServerApplication.IsSPO)
		{
			ULS.SendTraceTag(8942470u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "No action to enable RequestUsageProvider for on-prem");
			return false;
		}
		ULS.SendTraceTag(5276483u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "Enabling RequestUsageProvider");
		RequestUsageProvider local = SPUsageDefinition.GetLocal<RequestUsageProvider>();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(5276484u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Monitorable, "RequestUsageProvider succesfully enabled");
			return true;
		}
		ULS.SendTraceTag(5276485u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Enabling RequestUsageProvider failed");
		return false;
	}

	public static bool Unregister()
	{
		if (!ServerApplication.IsSPO)
		{
			ULS.SendTraceTag(8942471u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Monitorable, "No action to disable RequestUsageProvider for on-prem");
			return false;
		}
		ULS.SendTraceTag(5276486u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Monitorable, "Disabling RequestUsageProvider");
		RequestUsageProvider local = SPUsageDefinition.GetLocal<RequestUsageProvider>();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = false;
			((SPPersistedObject)local).Update();
			((SPPersistedObject)local).Delete();
			ULS.SendTraceTag(5276487u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "RequestUsageProvider succesfully disabled");
			return true;
		}
		ULS.SendTraceTag(5276488u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Disabling RequestUsageProvider failed");
		return false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] objArray)
	{
		try
		{
			return (SPUsageEntry)(object)new RequestUsageEntry(objArray);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(5276489u, ULSCat.msoulscat_ACCSRV14_Administration, ex, "RequestUsageProvider: Unable to parse the Log file entry");
			throw;
		}
	}

	public static void WriteUsageData(RequestUsageData usageData)
	{
		SPUsageManager local = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(5276490u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "RequestUsageProvider: Logging usage for Operation: '{0}'. Subsystem: '{1}'. StartTime: '{2}'. EndTime: '{3}' . WebUrl: '{4}'", usageData.Operation, usageData.Subsystem, usageData.StartTime, usageData.EndTime, usageData.WebUrl);
			if (!local.LogUsage((SPUsageEntry)(object)new RequestUsageEntry(usageData)))
			{
				ULS.SendTraceTag(5276491u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "RequestUsageProvider: Writing log usage failed");
			}
		}
	}
}
