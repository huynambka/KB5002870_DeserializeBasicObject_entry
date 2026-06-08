using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Util;

public class RequestUsageProvider : SPUsageProvider
{
	internal const string LocationCaption = "Location";

	internal const string OperationCaption = "Operation";

	internal const string RequestUrlCaption = "RequestUrl";

	internal const string StartTimeCaption = "StartTime";

	internal const string EndTimeCaption = "EndTime";

	internal const string ErrorCaption = "Error";

	internal const string ErrorTypeCaption = "ErrorType";

	internal const string ErrorCodeCaption = "ErrorCode";

	private const string RequestUsageTableName = "InfoPathRequests";

	private IList<SPColumnDefinition> m_columns;

	public override string TableName => "InfoPathRequests";

	public override string Description => InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.RequestUsageProviderDescription);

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
				m_columns.Add(new SPColumnDefinition("Location", SqlDbType.NVarChar, 32));
				m_columns.Add(new SPColumnDefinition("Operation", SqlDbType.NVarChar, 64));
				m_columns.Add(new SPColumnDefinition("RequestUrl", SqlDbType.NVarChar, 1024));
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
		try
		{
			if (!ServerApplication.IsSPO)
			{
				ULS.SendTraceTag(8942474u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, "RequestUsageProvider.Register: No action for on-prem");
				return false;
			}
			RequestUsageProvider local = SPUsageDefinition.GetLocal<RequestUsageProvider>();
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(3761744u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, "RequestUsageProvider.Register: Successful");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3761745u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "RequestUsageProvider.Register: Failed with Exception: '{0}'", ex);
		}
		return false;
	}

	public static bool Unregister()
	{
		try
		{
			if (!ServerApplication.IsSPO)
			{
				ULS.SendTraceTag(8942475u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, "RequestUsageProvider.Unregister: No action for on-prem");
				return false;
			}
			RequestUsageProvider local = SPUsageDefinition.GetLocal<RequestUsageProvider>();
			((SPUsageDefinition)local).Enabled = false;
			((SPPersistedObject)local).Update();
			((SPPersistedObject)local).Delete();
			ULS.SendTraceTag(3761746u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, "RequestUsageProvider.Unregister: Successful");
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3761747u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "RequestUsageProvider.Unregister: Failed with Exception: '{0}'", ex);
		}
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
			ULS.SendExceptionTag(3761748u, ULSCat.msoulscat_formservices_runtime, ex, "RequestUsageProvider: Unable to parse the Log file entry");
			throw;
		}
	}

	public static void WriteUsageData(RequestUsageEntry usageEntry)
	{
		SPUsageManager local = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(3761749u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "RequestUsageProvider.WriteUsageData: Logging usage for Location: '{0}'. Operation: '{1}'. StartTime: '{2}'. EndTime: '{3}' . RequestUrl: '{4}'", usageEntry.Location, usageEntry.Operation, usageEntry.StartTime, usageEntry.EndTime, usageEntry.RequestUrl);
			if (!local.LogUsage((SPUsageEntry)(object)usageEntry))
			{
				ULS.SendTraceTag(3761750u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "RequestUsageProvider.WriteUsageData: Writing log usage failed");
			}
		}
	}
}
