using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.DatabaseProvider;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("680EBB1D-AFE0-4AFF-8830-500B77561E89")]
internal class DatabaseOperationUsageProvider : SPUsageProvider
{
	internal const string DatabaseNameCaption = "DatabaseName";

	internal const string OperationCaption = "Operation";

	internal const string PackageTypeCaption = "PackageType";

	internal const string PackageSourceCaption = "PackageSource";

	internal const string AppInstanceIdCaption = "AppInstanceId";

	internal const string CollationCaption = "Collation";

	internal const string TimeZoneCaption = "TimeZone";

	private const string UsageTableName = "AccessServicesDatabaseOperations";

	private Lazy<IList<SPColumnDefinition>> m_columns = new Lazy<IList<SPColumnDefinition>>(GetColumns);

	public override string TableName => "AccessServicesDatabaseOperations";

	public override IList<SPColumnDefinition> Columns => m_columns.Value;

	public override string Description => StringManager.GetString(StringManager.StringId.Description_DatabaseOperationUsageProvider);

	public override string DisplayName => StringManager.GetString(StringManager.StringId.Title_DatabaseOperationUsageProvider);

	public override Type UsageEntryType => typeof(DatabaseOperationUsageEntry);

	public static DatabaseOperationUsageProvider Local => SPUsageDefinition.GetLocal<DatabaseOperationUsageProvider>();

	public DatabaseOperationUsageProvider()
	{
	}

	public DatabaseOperationUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public static bool Register()
	{
		if (!ServerApplication.IsSPO)
		{
			ULS.SendTraceTag(8942472u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseOperationUsageProvider.Register: No action to enable DatabaseOperationUsageProvider for on-prem");
			return false;
		}
		ULS.SendTraceTag(3724693u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseOperationUsageProvider.Register: Enabling DatabaseOperationUsageProvider");
		DatabaseOperationUsageProvider local = Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(3724694u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseOperationUsageProvider.Register: DatabaseOperationUsageProvider succesfully enabled");
			return true;
		}
		ULS.SendTraceTag(3724695u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "DatabaseOperationUsageProvider.Register: Enabling DatabaseOperationUsageProvider failed");
		return false;
	}

	public static bool Unregister()
	{
		if (!ServerApplication.IsSPO)
		{
			ULS.SendTraceTag(8942473u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseOperationUsageProvider.Unregister: No action to disable DatabaseOperationUsageProvider for on-prem.");
			return false;
		}
		ULS.SendTraceTag(3724696u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseOperationUsageProvider.Unregister: Disabling DatabaseOperationUsageProvider.");
		DatabaseOperationUsageProvider local = Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && ((SPUsageDefinition)local).Enabled)
		{
			((SPUsageDefinition)local).Enabled = false;
			((SPPersistedObject)local).Update();
			((SPPersistedObject)local).Delete();
			ULS.SendTraceTag(3724697u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DatabaseOperationUsageProvider.Unregister: Disabled successfully.");
			return true;
		}
		ULS.SendTraceTag(3724698u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "DatabaseOperationUsageProvider.Unregister: Operation failed.");
		return false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] array)
	{
		try
		{
			return (SPUsageEntry)(object)new DatabaseOperationUsageEntry(array);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(3724699u, ULSCat.msoulscat_ACCSRV_Administration, ex, "DatabaseOperationUsageProvider.ParseLogFileEntry: Unable to parse the log file entry");
			throw;
		}
	}

	public static void WriteUsageData(string operation, DatabaseContext context)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		DatabaseOperationUsageData databaseOperationUsageData = new DatabaseOperationUsageData();
		databaseOperationUsageData.Operation = operation;
		databaseOperationUsageData.Collation = context.Collation;
		databaseOperationUsageData.DatabaseName = context.DatabaseName;
		databaseOperationUsageData.PackageSource = ((object)context.PackageSource).ToString();
		databaseOperationUsageData.PackageType = context.PackageType;
		databaseOperationUsageData.TimeZone = context.TimeZone;
		databaseOperationUsageData.AppInstanceId = context.AppInstanceId;
		DatabaseOperationUsageData usageData = databaseOperationUsageData;
		WriteUsageData(usageData);
	}

	public static void WriteUsageData(DatabaseOperationUsageData usageData)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				if (!local.LogUsage((SPUsageEntry)(object)new DatabaseOperationUsageEntry(usageData)))
				{
					ULS.SendTraceTag(3724701u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "DatabaseOperationUsageProvider.WriteUsageDataCore: Writing log usage failed for Operation: {0}", usageData.Operation);
				}
			}
			else
			{
				ULS.SendTraceTag(3724702u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "DatabaseOperationUsageProvider.WriteUsageDataCore: Null SPUsageManager.Local.  Logging failed.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(3724703u, ULSCat.msoulscat_ACCSRV_Administration, ex, "DatabaseOperationUsageProvider.WriteUsageDataCore: Unable to write usage data.");
		}
	}

	private static IList<SPColumnDefinition> GetColumns()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		IList<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 100));
		list.Add(new SPColumnDefinition("Operation", SqlDbType.NVarChar, 100));
		list.Add(new SPColumnDefinition("PackageType", SqlDbType.NVarChar, 100));
		list.Add(new SPColumnDefinition("PackageSource", SqlDbType.NVarChar, 100));
		list.Add(new SPColumnDefinition("AppInstanceId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("Collation", SqlDbType.NVarChar, 100));
		list.Add(new SPColumnDefinition("TimeZone", SqlDbType.NVarChar, 100));
		return list;
	}
}
