using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5085320F-E1D1-4AAC-9F92-B443B2AFF154")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPIdentityColumnMaintenanceJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-identity-column-maintenance";

	private const int c_identityLimitForUpdate = 1000000000;

	private const int c_identityLimitForAlert = 1500000000;

	private const string c_query = "\r\nDECLARE @CurrentSeed int = 0\r\nDECLARE @NewSeed int = 0\r\nSELECT @CurrentSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\n\r\nIF @CurrentSeed > 1000000000\r\nBEGIN\r\n    DBCC CHECKIDENT ('dbo.SiteQuota', RESEED, 1)\r\n    SELECT @NewSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\nEND\r\n\r\nSELECT @CurrentSeed, @NewSeed\r\n";

	private const string c_alertTypeId = "Microsoft.SharePoint.Administration.SPIdentityColumnMaintenanceJobDefinition";

	private const string c_alertTitle = "Checking or reseeding SiteQuota identity failed on database {0}";

	private const string c_alertDescription = "\r\nChecking or reseeding SiteQuota identity failed on database {0}.\r\n";

	public override string DisplayName => SPResource.GetString("TimerJobTitleIdentityColumnMaintenance");

	public override string Description => SPResource.GetString("TimerJobDescriptionIdentityColumnMaintenance");

	public override bool EnableBackup => true;

	public SPIdentityColumnMaintenanceJobDefinition()
	{
	}

	public SPIdentityColumnMaintenanceJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
		{
			return;
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("\r\nDECLARE @CurrentSeed int = 0\r\nDECLARE @NewSeed int = 0\r\nSELECT @CurrentSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\n\r\nIF @CurrentSeed > 1000000000\r\nBEGIN\r\n    DBCC CHECKIDENT ('dbo.SiteQuota', RESEED, 1)\r\n    SELECT @NewSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\nEND\r\n\r\nSELECT @CurrentSeed, @NewSeed\r\n");
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				int int2 = sqlDataReader.GetInt32(1);
				CheckSeedValues(db, @int, int2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17945089u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Exception caught while checking identity column value {0}. ", ex);
			TriggerAlert(db);
		}
	}

	private void CheckSeedValues(SPContentDatabase db, int oldSeed, int newSeed)
	{
		ULS.SendTraceTag(17945090u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Old seed value [{0}], new seed value [{1}]", oldSeed, newSeed);
		if (oldSeed >= 1000000000 && newSeed >= 1000000000)
		{
			ULS.SendTraceTag(17945091u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Seed value was not updated.");
			if (newSeed >= 1500000000)
			{
				ULS.SendTraceTag(17945092u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Seed value is larger than alert threshold.");
				TriggerAlert(db);
			}
		}
	}

	private void TriggerAlert(SPContentDatabase db)
	{
		try
		{
			long num = SPOSmartMonitoring.CreateAlert("Microsoft.SharePoint.Administration.SPIdentityColumnMaintenanceJobDefinition", string.Format(CultureInfo.InvariantCulture, "Checking or reseeding SiteQuota identity failed on database {0}", new object[1] { db.Name }), string.Format(CultureInfo.InvariantCulture, "\r\nChecking or reseeding SiteQuota identity failed on database {0}.\r\n", new object[1] { db.Name }), db.Id.ToString(), null);
			ULS.SendTraceTag(17945094u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create alert executed, alertId: {0}", num);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17945095u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Exception caught while triggering alert {0}. ", ex);
		}
	}
}
