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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C10 RID: 3088
	[Guid("f1db1dc8-01b7-4d73-a253-c679894640f4")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageDatabase : SPDatabase
	{
		// Token: 0x0600853B RID: 34107 RVA: 0x003B53AE File Offset: 0x003B35AE
		public SPUsageDatabase()
		{
		}

		// Token: 0x0600853C RID: 34108 RVA: 0x003B53B6 File Offset: 0x003B35B6
		public SPUsageDatabase(string name, SPDatabaseServiceInstance serviceInstance)
			: this(name, serviceInstance, null, null)
		{
		}

		// Token: 0x0600853D RID: 34109 RVA: 0x003B53C4 File Offset: 0x003B35C4
		public SPUsageDatabase(string name, SPDatabaseServiceInstance serviceInstance, string username, string password)
			: base(name, serviceInstance)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (null == serviceInstance)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			if (!string.IsNullOrEmpty(username))
			{
				base.Username = username;
				base.Password = password;
			}
			this.NeedsUpgrade = true;
			this.Status = SPObjectStatus.Offline;
		}

		// Token: 0x170027B1 RID: 10161
		// (get) Token: 0x0600853E RID: 34110 RVA: 0x003B5425 File Offset: 0x003B3625
		internal override SqlPartitionKey PartitionKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600853F RID: 34111 RVA: 0x003B5428 File Offset: 0x003B3628
		public override void Provision()
		{
			ULS.SendTraceTag(942963321U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage database provisioning.");
			if (this.Status == SPObjectStatus.Online)
			{
				ULS.SendTraceTag(963082800U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage database provisioning (database was online).");
				return;
			}
			this.Status = SPObjectStatus.Provisioning;
			this.Update();
			bool flag = false;
			bool exists = base.Exists;
			bool flag2 = false;
			if (exists)
			{
				flag2 = base.IsEmpty();
				flag = base.TableExists("Configuration");
			}
			if (!exists || (exists && flag2))
			{
				Dictionary<SPDatabase.DatabaseOptions, bool> dictionary = new Dictionary<SPDatabase.DatabaseOptions, bool>(1);
				dictionary.Add(SPDatabase.DatabaseOptions.AutoClose, false);
				SPDatabase.SqlAzureEditionStandard sqlAzureEditionStandard = null;
				try
				{
					SPDatabase.Provision(this, base.ConnectionString, SqlFile.UsageDatabase, dictionary, sqlAzureEditionStandard);
					this.NeedsUpgrade = false;
					goto IL_01C8;
				}
				catch (SqlException ex)
				{
					bool flag3 = false;
					foreach (object obj in ex.Errors)
					{
						SqlError sqlError = (SqlError)obj;
						if (sqlError.Number == 5170)
						{
							flag3 = true;
							break;
						}
					}
					if (flag3)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
						{
							base.ConnectionString.InitialCatalog,
							Guid.NewGuid()
						});
						base.ConnectionString.InitialCatalog = text;
						SPDatabase.Provision(this, base.ConnectionString, SqlFile.UsageDatabase, dictionary);
						this.NeedsUpgrade = false;
						this.Name = text;
						this.Update();
						goto IL_01C8;
					}
					throw;
				}
			}
			if (flag)
			{
				try
				{
					this.NeedsUpgrade = true;
					SPManager instance = SPManager.Instance;
					instance.RunUpgradeSession(this, true);
					goto IL_01C8;
				}
				catch (SPUpgradeException)
				{
					ULS.SendTraceTag(963605361U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Upgrade of Usage Service Database '{0}' failed during DB attach.", new object[] { this.Name });
					throw;
				}
			}
			throw new SPUncleanDatabaseException(this.Name, base.Server.Address);
			IL_01C8:
			ULS.SendTraceTag(942963322U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensure that timer service has access to usage database.");
			this.EnsureTimerServiceAccess();
			ULS.SendTraceTag(1802057528U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensure that application pool account has access to usage database.");
			this.EnsureApplicationPoolReadAccess();
			ULS.SendTraceTag(943009889U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Set usage database status to Online.");
			this.Status = SPObjectStatus.Online;
			this.Update();
			ULS.SendTraceTag(943009890U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage database provisioning.");
		}

		// Token: 0x06008540 RID: 34112 RVA: 0x003B5698 File Offset: 0x003B3898
		public new void GrantAccess(string account, string role)
		{
			base.GrantAccess(account, role);
		}

		// Token: 0x06008541 RID: 34113 RVA: 0x003B56A4 File Offset: 0x003B38A4
		internal static SPUsageDatabase Create(SPDatabaseParameters databaseParameters)
		{
			if (databaseParameters == null)
			{
				throw new ArgumentNullException("databaseParameters");
			}
			ULS.SendTraceTag(943009891U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensuring usage database service and service instance exist.");
			SPDatabaseServiceInstance spdatabaseServiceInstance = databaseParameters.EnsureServiceInstance();
			ULS.SendTraceTag(943009892U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Registering new usage database in configuration database.");
			SPUsageDatabase spusageDatabase = new SPUsageDatabase(databaseParameters.Database, spdatabaseServiceInstance, databaseParameters.Username, databaseParameters.Password);
			spusageDatabase.AddFailoverServiceInstance(databaseParameters.FailoverPartner);
			ULS.SendTraceTag(943009893U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "New usage database assigned id '{0}'.", new object[] { spusageDatabase.Id.ToString() });
			return spusageDatabase;
		}

		// Token: 0x06008542 RID: 34114 RVA: 0x003B5750 File Offset: 0x003B3950
		internal void PostProvision()
		{
			ULS.SendTraceTag(1630876023U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Starting post-provisioning usage database schema for database: {0}", new object[] { this.Name });
			base.SqlSession.ExecuteScript(Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Template\\sql\\diagnostics.sql"), 0);
			ULS.SendTraceTag(1630876024U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended post-provisioning usage database schema for database: {0}", new object[] { this.Name });
		}

		// Token: 0x06008543 RID: 34115 RVA: 0x003B57C4 File Offset: 0x003B39C4
		private void EnsureTimerServiceAccess()
		{
			SPTimerService timerService = base.Farm.TimerService;
			if (timerService == null || timerService.ProcessIdentity == null)
			{
				return;
			}
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			if (processIdentity.CurrentIdentityType == IdentityType.LocalService)
			{
				ULS.SendTraceTag(943009894U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Access for LocalService account will not be granted to Usage DB '{0}'.", new object[] { this.Name });
				return;
			}
			ULS.SendTraceTag(943009895U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Getting machine relative security identifier for account '{0}'.", new object[] { processIdentity.Username });
			bool flag;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.ServiceInstance.Server, out flag);
			try
			{
				ULS.SendTraceTag(943009896U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Granting access to Usage DB '{0}' to account '{1}'.", new object[] { this.Name, processIdentity.Username });
				base.GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
				ULS.SendTraceTag(943009897U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Granted access to Usage DB '{0}' to account '{1}'.", new object[] { this.Name, processIdentity.Username });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943009898U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "An error occured while trying to grant '{0}' SPDataAccessRole of the '{1}' database.  This may be expected if the caller does not have permisssion to add these users to the SPDataAccessRole group in the database or if the database is read-only.  To ensure that SharePoint functions correctly, manually add the accounts specified above to the SPDataAccessRole group of the database before performing this operation.  The following information was provided with this error: {2}", new object[]
				{
					processIdentity.Username,
					this.Name,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06008544 RID: 34116 RVA: 0x003B5938 File Offset: 0x003B3B38
		private void EnsureApplicationPoolReadAccess()
		{
			if (SPWebService.ContentService != null && SPWebService.ContentService.ApplicationPools != null)
			{
				foreach (SPApplicationPool spapplicationPool in SPWebService.ContentService.ApplicationPools)
				{
					try
					{
						if (spapplicationPool.CurrentIdentityType == IdentityType.SpecificUser && spapplicationPool.ManagedAccount != null)
						{
							base.GrantAccess(spapplicationPool.ManagedAccount.Sid, "SPReadOnly");
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1802057529U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "An error occured while trying to grant '{0}' SPReadOnlyRole of the '{1}' database.  The following information was provided with this error: {2}", new object[]
						{
							spapplicationPool.ManagedAccount.Name,
							this.Name,
							ex.ToString()
						});
						throw;
					}
				}
			}
		}

		// Token: 0x06008545 RID: 34117 RVA: 0x003B5A20 File Offset: 0x003B3C20
		public override void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPName", this.Name);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SPUsageDatabaseBackupRestoreTypeName", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SPUsageDatabaseBackupRestoreDescription", new object[0]));
		}

		// Token: 0x04004ABC RID: 19132
		internal const string UsageDatabaseNamePrefix = "WSS_Logging";
	}
}
