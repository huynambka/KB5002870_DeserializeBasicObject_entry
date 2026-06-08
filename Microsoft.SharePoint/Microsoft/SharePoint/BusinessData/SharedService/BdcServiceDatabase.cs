using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003873 RID: 14451
	[Guid("4E2F2EB2-47CB-4cfc-8AF2-35290498B0D2")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BdcServiceDatabase : SPDatabase
	{
		// Token: 0x060216CC RID: 136908 RVA: 0x00BA1444 File Offset: 0x00B9F644
		public BdcServiceDatabase()
		{
		}

		// Token: 0x060216CD RID: 136909 RVA: 0x00BA144C File Offset: 0x00B9F64C
		internal BdcServiceDatabase(SPDatabaseParameters databaseParameters)
			: base(databaseParameters)
		{
		}

		// Token: 0x060216CE RID: 136910 RVA: 0x00BA1458 File Offset: 0x00B9F658
		internal static BdcServiceDatabase Create(SPDatabaseParameters databaseParameters)
		{
			ULS.SendTraceTag(962999405U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Ensuring parent db service exists");
			databaseParameters.EnsureServiceInstance();
			ULS.SendTraceTag(962999406U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Registering new BDC service database");
			BdcServiceDatabase bdcServiceDatabase = new BdcServiceDatabase(databaseParameters);
			bdcServiceDatabase.NeedsUpgrade = true;
			try
			{
				bdcServiceDatabase.Update();
			}
			catch
			{
				ULS.SendTraceTag(962999407U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Database object already exist with name : {0}", new object[] { bdcServiceDatabase.Name }));
				throw;
			}
			return bdcServiceDatabase;
		}

		// Token: 0x1700A877 RID: 43127
		// (get) Token: 0x060216CF RID: 136911 RVA: 0x00BA14F4 File Offset: 0x00B9F6F4
		internal override SqlPartitionKey PartitionKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060216D0 RID: 136912 RVA: 0x00BA14F8 File Offset: 0x00B9F6F8
		public override void Provision()
		{
			ULS.SendTraceTag(962999408U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Entering BdcServiceDatabase::Provision()");
			this.Status = SPObjectStatus.Provisioning;
			this.Update();
			ULS.SendTraceTag(962999409U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning BDC Database with Connection String '{0}'", new object[] { SqlSession.GetConnectionStringForLogging(base.DatabaseConnectionString) }));
			ULS.SendTraceTag(962999410U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning BDC Database with SQL script at '{0}'", new object[] { Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\Bdc.sql", 15) }));
			bool flag = false;
			bool exists = base.Exists;
			bool flag2 = false;
			if (exists)
			{
				flag2 = base.IsEmpty();
				flag = base.TableExists("AR_MetadataObject");
			}
			if (exists && (!exists || !flag2))
			{
				if (flag)
				{
					if (!this.NeedsUpgrade || base.ShouldDeferUpgradeActions)
					{
						goto IL_0204;
					}
					try
					{
						ULS.SendTraceTag(962999413U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database contains valid schema, invalidating.");
						this.Invalidate();
						ULS.SendTraceTag(962999414U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Upgrading the BDC database to present schema.");
						SPManager instance = SPManager.Instance;
						instance.RunUpgradeSession(this, true);
						ULS.SendTraceTag(962999415U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database upgraded to present schema.");
						goto IL_0204;
					}
					catch (SPUpgradeException)
					{
						ULS.SendTraceTag(962999416U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Upgrade of Secure Store Database '{0}' failed during DB attach.", new object[] { this.Name });
						throw;
					}
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Provisioning_CannotUseDB"), new object[]
				{
					this.Name,
					base.Server.Address
				}));
			}
			Dictionary<SPDatabase.DatabaseOptions, bool> dictionary = new Dictionary<SPDatabase.DatabaseOptions, bool>(1);
			dictionary.Add(SPDatabase.DatabaseOptions.AutoClose, false);
			ULS.SendTraceTag(962999411U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database does not exist or exist but is empty, provisioning the database.");
			SPDatabase.Provision(base.DatabaseConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\Bdc.sql", 15), dictionary);
			ULS.SendTraceTag(962999412U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database has been provisioned.");
			this.NeedsUpgrade = false;
			try
			{
				IL_0204:
				BdcDatabaseRoleManager.AddBdcRolesToDatabase(base.SqlSession, false);
			}
			catch (SqlException ex)
			{
				string text = string.Empty;
				SqlErrorCollection errors = ex.Errors;
				if (errors.Count > 0)
				{
					text = errors[0].Number.ToString(CultureInfo.CurrentCulture);
				}
				if (ex.Number != 3906)
				{
					throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlException"), new object[] { text }));
				}
			}
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(962999417U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exiting BdcServiceDatabase::Provision()");
		}

		// Token: 0x060216D1 RID: 136913 RVA: 0x00BA17D0 File Offset: 0x00B9F9D0
		public override void Unprovision()
		{
			ULS.SendTraceTag(962999418U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unprovisioned the BDC database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Unprovision();
			ULS.SendTraceTag(962999600U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database unprovisioned.");
		}

		// Token: 0x060216D2 RID: 136914 RVA: 0x00BA1824 File Offset: 0x00B9FA24
		public override void Delete()
		{
			ULS.SendTraceTag(962999601U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleting BDC database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Delete();
			ULS.SendTraceTag(962999602U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "BDC Database deleted.");
		}

		// Token: 0x060216D3 RID: 136915 RVA: 0x00BA1878 File Offset: 0x00B9FA78
		public override void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", Resources.ResourceManager.GetString("ApplicationRegistry_BackupRestore_DatabaseTypeName"));
			spbackupRestoreObject.Information.SetParameter("SPDescription", Resources.ResourceManager.GetString("ApplicationRegistry_BackupRestore_DatabaseTypeDescription"));
		}

		// Token: 0x060216D4 RID: 136916 RVA: 0x00BA18DC File Offset: 0x00B9FADC
		internal bool IsMatch(SPDatabaseParameters databaseParameters)
		{
			bool flag = true;
			if (databaseParameters.Database != this.Name || databaseParameters.Server != base.NormalizedDataSource || databaseParameters.Username != base.Username || databaseParameters.Password != base.Password)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0401AFF8 RID: 110584
		private const string BdcServiceDatabaseSqlScript = "Template\\sql\\Bdc.sql";
	}
}
