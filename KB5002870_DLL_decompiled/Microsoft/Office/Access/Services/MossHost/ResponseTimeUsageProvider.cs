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

[Guid("8A39DD7B-4097-498c-B8A4-C9D0B109F346")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ResponseTimeUsageProvider : SPUsageProvider, IResponseTimeUsageProvider
{
	internal const string DatabaseNameCaption = "DatabaseName";

	internal const string SubSytemCaption = "Subsystem";

	internal const string OperationCaption = "Operation";

	internal const string StartTimeCaption = "StartTime";

	internal const string EndTimeCaption = "EndTime";

	internal const string ErrorDescriptionCaption = "ErrorDescription";

	internal const string NotesCaption = "RelatedInfo";

	internal const string ErrorTypeCaption = "ErrorType";

	internal const string ErrorCodeCaption = "ErrorCode";

	private const string ResponseTimeUsageTableName = "AccessServicesResponseTimes";

	private IList<SPColumnDefinition> m_columns;

	public override string Description => StringManager.GetString(StringManager.StringId.Description_ResponseTimeUsageProvider);

	public override string TableName => "AccessServicesResponseTimes";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			if (m_columns == null)
			{
				m_columns = new List<SPColumnDefinition>();
				m_columns.Add(new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 100));
				m_columns.Add(new SPColumnDefinition("Subsystem", SqlDbType.NVarChar, 50));
				m_columns.Add(new SPColumnDefinition("Operation", SqlDbType.NVarChar, 100));
				m_columns.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime2));
				m_columns.Add(new SPColumnDefinition("EndTime", SqlDbType.DateTime2));
				m_columns.Add(new SPColumnDefinition("ErrorDescription", SqlDbType.NVarChar, 4000));
				m_columns.Add(new SPColumnDefinition("RelatedInfo", SqlDbType.NVarChar, 4000));
				m_columns.Add(new SPColumnDefinition("ErrorType", SqlDbType.NVarChar, 100));
				m_columns.Add(new SPColumnDefinition("ErrorCode", SqlDbType.NVarChar, 100));
			}
			return m_columns;
		}
	}

	public override Type UsageEntryType => typeof(ResponseTimeUsageEntry);

	public static ResponseTimeUsageProvider Local => SPUsageDefinition.GetLocal<ResponseTimeUsageProvider>();

	public ResponseTimeUsageProvider()
	{
	}

	public ResponseTimeUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public static bool Register()
	{
		ULS.SendTraceTag(2372551u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Enabling ResponseTimeUsageProvider");
		ResponseTimeUsageProvider local = Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(2372552u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ResponseTimeUsageProvider succesfully enabled");
			return true;
		}
		ULS.SendTraceTag(2372553u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Enabling ResponseTimeUsageProvider failed");
		return false;
	}

	public static bool Unregister()
	{
		ULS.SendTraceTag(2372554u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Disabling ResponseTimeUsageProvider");
		ResponseTimeUsageProvider local = Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = false;
			((SPPersistedObject)local).Update();
			((SPPersistedObject)local).Delete();
			ULS.SendTraceTag(2372555u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ResponseTimeUsageProvider succesfully disabled");
			return true;
		}
		ULS.SendTraceTag(2372556u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Disabling ResponseTimeUsageProvider failed");
		return false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] objArray)
	{
		try
		{
			return (SPUsageEntry)(object)new ResponseTimeUsageEntry(objArray);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2372557u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ResponseTimeUsageProvider: Unable to parse the Log file entry");
			throw;
		}
	}

	public void WriteUsageData(ResponseTimeUsageData usageData)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				if (!local.LogUsage((SPUsageEntry)(object)new ResponseTimeUsageEntry(usageData)))
				{
					ULS.SendTraceTag(2372558u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ResponseTimeUsageProvider: Writing log usage failed for Operation: {0}. System: {1}. DatabaseName: {2}. StartTime: {3}. EndTime: {4}. Notes: {5}", usageData.Operation, usageData.Location, usageData.DatabaseName, usageData.StartTime, usageData.EndTime, usageData.Notes);
				}
				else
				{
					ULS.SendTraceTag(2372559u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ResponseTimeUsageProvider: Writing log usage succeeded for Operation: {0}. System: {1}. DatabaseName: {2}. StartTime: {3}. EndTime: {4}. Notes: {5}", usageData.Operation, usageData.Location, usageData.DatabaseName, usageData.StartTime, usageData.EndTime, usageData.Notes);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2372560u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ResponseTimeUsageProvider: Unable to write usage data.");
		}
	}
}
