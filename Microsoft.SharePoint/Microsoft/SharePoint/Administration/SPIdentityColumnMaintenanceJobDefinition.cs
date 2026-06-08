using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ABA RID: 2746
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("5085320F-E1D1-4AAC-9F92-B443B2AFF154")]
	internal class SPIdentityColumnMaintenanceJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007477 RID: 29815 RVA: 0x003598BB File Offset: 0x00357ABB
		public SPIdentityColumnMaintenanceJobDefinition()
		{
		}

		// Token: 0x06007478 RID: 29816 RVA: 0x003598C3 File Offset: 0x00357AC3
		public SPIdentityColumnMaintenanceJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021B8 RID: 8632
		// (get) Token: 0x06007479 RID: 29817 RVA: 0x003598CD File Offset: 0x00357ACD
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleIdentityColumnMaintenance", new object[0]);
			}
		}

		// Token: 0x170021B9 RID: 8633
		// (get) Token: 0x0600747A RID: 29818 RVA: 0x003598DF File Offset: 0x00357ADF
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionIdentityColumnMaintenance", new object[0]);
			}
		}

		// Token: 0x0600747B RID: 29819 RVA: 0x003598F4 File Offset: 0x00357AF4
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || jobState.ShouldStop)
			{
				return;
			}
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("\r\nDECLARE @CurrentSeed int = 0\r\nDECLARE @NewSeed int = 0\r\nSELECT @CurrentSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\n\r\nIF @CurrentSeed > 1000000000\r\nBEGIN\r\n    DBCC CHECKIDENT ('dbo.SiteQuota', RESEED, 1)\r\n    SELECT @NewSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\nEND\r\n\r\nSELECT @CurrentSeed, @NewSeed\r\n"))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sqlCommand))
					{
						if (sqlDataReader.Read())
						{
							int @int = sqlDataReader.GetInt32(0);
							int int2 = sqlDataReader.GetInt32(1);
							this.CheckSeedValues(db, @int, int2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17945089U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Exception caught while checking identity column value {0}. ", new object[] { ex });
				this.TriggerAlert(db);
			}
		}

		// Token: 0x0600747C RID: 29820 RVA: 0x003599C8 File Offset: 0x00357BC8
		private void CheckSeedValues(SPContentDatabase db, int oldSeed, int newSeed)
		{
			ULS.SendTraceTag(17945090U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Old seed value [{0}], new seed value [{1}]", new object[] { oldSeed, newSeed });
			if (oldSeed >= 1000000000 && newSeed >= 1000000000)
			{
				ULS.SendTraceTag(17945091U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Seed value was not updated.");
				if (newSeed >= 1500000000)
				{
					ULS.SendTraceTag(17945092U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Seed value is larger than alert threshold.");
					this.TriggerAlert(db);
				}
			}
		}

		// Token: 0x0600747D RID: 29821 RVA: 0x00359A50 File Offset: 0x00357C50
		private void TriggerAlert(SPContentDatabase db)
		{
			try
			{
				long num = SPOSmartMonitoring.CreateAlert("Microsoft.SharePoint.Administration.SPIdentityColumnMaintenanceJobDefinition", string.Format(CultureInfo.InvariantCulture, "Checking or reseeding SiteQuota identity failed on database {0}", new object[] { db.Name }), string.Format(CultureInfo.InvariantCulture, "\r\nChecking or reseeding SiteQuota identity failed on database {0}.\r\n", new object[] { db.Name }), db.Id.ToString(), null);
				ULS.SendTraceTag(17945094U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Create alert executed, alertId: {0}", new object[] { num });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17945095U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Exception caught while triggering alert {0}. ", new object[] { ex });
			}
		}

		// Token: 0x170021BA RID: 8634
		// (get) Token: 0x0600747E RID: 29822 RVA: 0x00359B24 File Offset: 0x00357D24
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04004344 RID: 17220
		internal const string DefaultName = "job-identity-column-maintenance";

		// Token: 0x04004345 RID: 17221
		private const int c_identityLimitForUpdate = 1000000000;

		// Token: 0x04004346 RID: 17222
		private const int c_identityLimitForAlert = 1500000000;

		// Token: 0x04004347 RID: 17223
		private const string c_query = "\r\nDECLARE @CurrentSeed int = 0\r\nDECLARE @NewSeed int = 0\r\nSELECT @CurrentSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\n\r\nIF @CurrentSeed > 1000000000\r\nBEGIN\r\n    DBCC CHECKIDENT ('dbo.SiteQuota', RESEED, 1)\r\n    SELECT @NewSeed = CAST(IDENT_CURRENT('dbo.SiteQuota') AS INT)\r\nEND\r\n\r\nSELECT @CurrentSeed, @NewSeed\r\n";

		// Token: 0x04004348 RID: 17224
		private const string c_alertTypeId = "Microsoft.SharePoint.Administration.SPIdentityColumnMaintenanceJobDefinition";

		// Token: 0x04004349 RID: 17225
		private const string c_alertTitle = "Checking or reseeding SiteQuota identity failed on database {0}";

		// Token: 0x0400434A RID: 17226
		private const string c_alertDescription = "\r\nChecking or reseeding SiteQuota identity failed on database {0}.\r\n";
	}
}
