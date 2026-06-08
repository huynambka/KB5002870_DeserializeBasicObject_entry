using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A35 RID: 2613
	[Guid("61514101-A86E-40EC-AAE3-70E6253A2864")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPTimerServiceDatabase : SPDatabase
	{
		// Token: 0x17001EE1 RID: 7905
		// (get) Token: 0x06006D12 RID: 27922 RVA: 0x003333DC File Offset: 0x003315DC
		internal override SqlPartitionKey PartitionKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001EE2 RID: 7906
		// (get) Token: 0x06006D13 RID: 27923 RVA: 0x003333E0 File Offset: 0x003315E0
		internal Version StoredProceduresSchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("3CB602E7-5019-4E0F-B4FE-A8BDC74F6860")];
			}
		}

		// Token: 0x17001EE3 RID: 7907
		// (get) Token: 0x06006D14 RID: 27924 RVA: 0x0033340B File Offset: 0x0033160B
		internal SPTimerServiceDBSqlSchema Schema
		{
			get
			{
				return SPTimerServiceDBSqlSchema.GetSchemaForVersion(this.SchemaVersion, null, null);
			}
		}

		// Token: 0x17001EE4 RID: 7908
		// (get) Token: 0x06006D15 RID: 27925 RVA: 0x0033341C File Offset: 0x0033161C
		internal Version SchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("9C13C017-E958-4EF4-AD63-96803B398D6C")];
			}
		}

		// Token: 0x17001EE5 RID: 7909
		// (get) Token: 0x06006D16 RID: 27926 RVA: 0x00333448 File Offset: 0x00331648
		internal static string[] DatabaseRoles
		{
			get
			{
				return new string[] { "TimerService" };
			}
		}

		// Token: 0x06006D17 RID: 27927 RVA: 0x00333467 File Offset: 0x00331667
		public SPTimerServiceDatabase()
		{
		}

		// Token: 0x06006D18 RID: 27928 RVA: 0x0033346F File Offset: 0x0033166F
		internal SPTimerServiceDatabase(SPDatabaseParameters databaseParameters)
			: base(databaseParameters)
		{
		}

		// Token: 0x06006D19 RID: 27929 RVA: 0x00333478 File Offset: 0x00331678
		internal static SPTimerServiceDatabase Create(SPDatabaseParameters databaseParameters)
		{
			databaseParameters.EnsureServiceInstance();
			SPTimerServiceDatabase sptimerServiceDatabase = new SPTimerServiceDatabase(databaseParameters);
			sptimerServiceDatabase.NeedsUpgrade = true;
			try
			{
				sptimerServiceDatabase.Update();
			}
			catch
			{
				ULS.SendTraceTag(25002882U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Database object already exist with name : {0}", new object[] { sptimerServiceDatabase.Name }));
				throw;
			}
			return sptimerServiceDatabase;
		}

		// Token: 0x06006D1A RID: 27930 RVA: 0x003334E8 File Offset: 0x003316E8
		public override void Provision()
		{
			ULS.SendTraceTag(25002883U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Entering SPTimerServiceDatabase::Provision()");
			this.Status = SPObjectStatus.Provisioning;
			ULS.SendTraceTag(25002884U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning Timer Service Database with Connection String '{0}'", new object[] { SqlSession.GetConnectionStringForLogging(base.DatabaseConnectionString) }));
			ULS.SendTraceTag(25002885U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning Timer Service Database with SQL script at '{0}'", new object[] { Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\TimerServicedb.sql", 15) }));
			bool flag = false;
			bool exists = base.Exists;
			bool flag2 = false;
			if (exists)
			{
				flag2 = base.IsEmpty();
				flag = base.TableExists("TimerJobHistory");
			}
			if (exists && (!exists || !flag2))
			{
				if (flag)
				{
					this.UpdateWithNoObjectCallbackCheck();
					if (!this.NeedsUpgrade || base.ShouldDeferUpgradeActions || this.IsBackwardsCompatible != TriState.False)
					{
						goto IL_0210;
					}
					try
					{
						ULS.SendTraceTag(25002888U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database contains valid schema, invalidating.");
						this.Invalidate();
						ULS.SendTraceTag(25002889U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Upgrading SPTimerService database to present schema.");
						SPManager instance = SPManager.Instance;
						instance.RunUpgradeSession(this, true);
						ULS.SendTraceTag(25002890U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database upgraded to present schema.");
						goto IL_0210;
					}
					catch (SPUpgradeException)
					{
						ULS.SendTraceTag(25002891U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Upgrade of SPTimerService Database '{0}' failed during DB attach.", new object[] { this.Name });
						throw;
					}
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Database {0} at Server {1} is at invalid state and cannot be used for SPTimerService database.", new object[]
				{
					this.Name,
					base.Server.Address
				}));
			}
			this.Update();
			Dictionary<SPDatabase.DatabaseOptions, bool> dictionary = new Dictionary<SPDatabase.DatabaseOptions, bool>(1);
			dictionary.Add(SPDatabase.DatabaseOptions.AutoClose, false);
			ULS.SendTraceTag(25002886U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database does not exist or exist but is empty, provisioning the database.");
			SPDatabase.Provision(base.AdminSqlSession.ConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\TimerServicedb.sql", 15), dictionary);
			ULS.SendTraceTag(25002887U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database has been provisioned.");
			this.NeedsUpgrade = false;
			IL_0210:
			base.GrantOwnerAccessToDatabaseAccount();
			try
			{
				ULS.SendTraceTag(25002892U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensure that timer service has access to SPTimerService database.");
				this.EnsureTimerServiceAccess();
				ULS.SendTraceTag(25002893U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensure that application pool account has access to SPTimerService database.");
				this.EnsureApplicationPoolAccess();
			}
			catch (SqlException ex)
			{
				if (ex.Number != 3906)
				{
					throw;
				}
				ULS.SendTraceTag(25002894U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Ensure SQL roles on objects of SPTimerService database '{0}' failed.", new object[] { this.Name });
			}
			ULS.SendTraceTag(25002895U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set SPTimerService database status to Online.");
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(25002896U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPTimerServiceDatabase::Provision()");
		}

		// Token: 0x06006D1B RID: 27931 RVA: 0x003337D8 File Offset: 0x003319D8
		public override void Unprovision()
		{
			ULS.SendTraceTag(25002897U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioned the TimerService Database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Unprovision();
			ULS.SendTraceTag(25002898U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "TimerService Database unprovisioned.");
		}

		// Token: 0x06006D1C RID: 27932 RVA: 0x0033382C File Offset: 0x00331A2C
		public override void Delete()
		{
			ULS.SendTraceTag(25002899U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting SPTimerService database.");
			if (base.SqlSession != null)
			{
				base.SqlSession.ClearPool();
			}
			base.Delete();
			ULS.SendTraceTag(25002900U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database deleted.");
		}

		// Token: 0x06006D1D RID: 27933 RVA: 0x00333880 File Offset: 0x00331A80
		internal void EnsureTimerServiceAccess()
		{
			SPTimerService timerService = base.Farm.TimerService;
			if (timerService == null || timerService.ProcessIdentity == null)
			{
				return;
			}
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			bool flag;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.ServiceInstance.Server, out flag);
			base.GrantAccess(machineRelativeSecurityIdentifier, SPConstants.ContentApplicationSqlRole);
		}

		// Token: 0x06006D1E RID: 27934 RVA: 0x003338D8 File Offset: 0x00331AD8
		internal void EnsureApplicationPoolAccess()
		{
			if (SPWebService.ContentService != null && SPWebService.ContentService.ApplicationPools != null)
			{
				foreach (SPApplicationPool spapplicationPool in SPWebService.ContentService.ApplicationPools)
				{
					if (spapplicationPool.CurrentIdentityType == IdentityType.SpecificUser && spapplicationPool.ManagedAccount != null)
					{
						base.GrantAccess(spapplicationPool.ManagedAccount.Sid, SPConstants.ContentApplicationSqlRole);
					}
				}
			}
		}

		// Token: 0x06006D1F RID: 27935 RVA: 0x00333968 File Offset: 0x00331B68
		internal void AddShellAccessRoleAdminDB(string user)
		{
			try
			{
				base.AddUserToShellAccessRole(user);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06006D20 RID: 27936 RVA: 0x00333994 File Offset: 0x00331B94
		public override void AddBackupObjects(SPBackupRestoreObject parent)
		{
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", "Timer Service Database");
			spbackupRestoreObject.Information.SetParameter("SPDescription", "Dedicated Timer Service Database");
		}

		// Token: 0x17001EE6 RID: 7910
		// (get) Token: 0x06006D21 RID: 27937 RVA: 0x003339D3 File Offset: 0x00331BD3
		// (set) Token: 0x06006D22 RID: 27938 RVA: 0x003339D6 File Offset: 0x00331BD6
		public override bool CanSelectForRestore
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17001EE7 RID: 7911
		// (get) Token: 0x06006D23 RID: 27939 RVA: 0x003339D8 File Offset: 0x00331BD8
		// (set) Token: 0x06006D24 RID: 27940 RVA: 0x003339DB File Offset: 0x00331BDB
		public override bool CanSelectForBackup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x04004017 RID: 16407
		private const string SPTimerServiceDatabaseSqlScript = "Template\\sql\\TimerServicedb.sql";
	}
}
