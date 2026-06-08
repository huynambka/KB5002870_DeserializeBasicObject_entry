using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F15 RID: 7957
	[Guid("1A9AE81B-CEF8-4a60-BF93-44DCFBBDEF1E")]
	internal sealed class SPSubscriptionSettingsDatabase : SPDatabase
	{
		// Token: 0x06013BA7 RID: 80807 RVA: 0x007A71A0 File Offset: 0x007A53A0
		public SPSubscriptionSettingsDatabase()
		{
		}

		// Token: 0x06013BA8 RID: 80808 RVA: 0x007A71A8 File Offset: 0x007A53A8
		internal SPSubscriptionSettingsDatabase(string name, SPDatabaseServiceInstance serviceInstance)
			: base(name, serviceInstance)
		{
			this.NeedsUpgrade = true;
			this.Status = SPObjectStatus.Offline;
		}

		// Token: 0x17005F48 RID: 24392
		// (get) Token: 0x06013BA9 RID: 80809 RVA: 0x007A71C0 File Offset: 0x007A53C0
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SubscriptionSettingsDatabaseTypeName", new object[0]);
			}
		}

		// Token: 0x17005F49 RID: 24393
		// (get) Token: 0x06013BAA RID: 80810 RVA: 0x007A71D2 File Offset: 0x007A53D2
		internal override SqlPartitionKey PartitionKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06013BAB RID: 80811 RVA: 0x007A71D8 File Offset: 0x007A53D8
		public override void Provision()
		{
			this.Status = SPObjectStatus.Provisioning;
			bool flag = false;
			bool exists = base.Exists;
			bool flag2 = false;
			if (exists)
			{
				flag2 = base.IsEmpty();
				flag = base.TableExists("PropertySet");
			}
			if (exists && (!exists || !flag2))
			{
				if (flag)
				{
					if (!this.NeedsUpgrade || base.ShouldDeferUpgradeActions)
					{
						goto IL_00DA;
					}
					try
					{
						this.Invalidate();
						SPManager instance = SPManager.Instance;
						instance.RunUpgradeSession(this, true);
						goto IL_00DA;
					}
					catch (SPUpgradeException ex)
					{
						ULS.SendTraceTag(913782324U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Upgrade of Subscription Settings Database '{0}' failed during DB attach.  Exception Details: {1}", new object[]
						{
							this.Name,
							ex.ToString()
						});
						throw;
					}
				}
				throw new SPUncleanDatabaseException(this.Name, base.Server.Address);
			}
			Dictionary<SPDatabase.DatabaseOptions, bool> dictionary = new Dictionary<SPDatabase.DatabaseOptions, bool>(1);
			dictionary.Add(SPDatabase.DatabaseOptions.AutoClose, false);
			SPDatabase.Provision(base.DatabaseConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("TEMPLATE\\SQL\\SubscriptionSettings.sql"), dictionary);
			this.NeedsUpgrade = false;
			IL_00DA:
			this.EnsureTimerServiceAccess();
			this.EnsureApplicationPoolRole();
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x06013BAC RID: 80812 RVA: 0x007A72E8 File Offset: 0x007A54E8
		internal void EnsureTimerServiceAccess()
		{
			SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
			bool flag;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(SPServer.Local, out flag);
			base.GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
		}

		// Token: 0x06013BAD RID: 80813 RVA: 0x007A7320 File Offset: 0x007A5520
		internal void EnsureApplicationPoolRole()
		{
			if (!base.ExistsRole("SubscriptionSettingsService_Application_Pool"))
			{
				base.AddRole("SubscriptionSettingsService_Application_Pool");
			}
			foreach (string text in SPSubscriptionSettingsDatabase.SprocsUsedByApplicationPool)
			{
				try
				{
					base.GrantStoredProcedureAccess("SubscriptionSettingsService_Application_Pool", text);
				}
				catch (SqlException ex)
				{
					if (ex.Number != 3906)
					{
						throw;
					}
					ULS.SendTraceTag(5841356U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "GrantStoredProcedureAccess failed with Exception {0}.", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x06013BAE RID: 80814 RVA: 0x007A73BC File Offset: 0x007A55BC
		internal void EnsureApplicationPoolAccess(SecurityIdentifier sid)
		{
			base.GrantAccess(sid, "SubscriptionSettingsService_Application_Pool");
		}

		// Token: 0x06013BAF RID: 80815 RVA: 0x007A73CC File Offset: 0x007A55CC
		internal static SPSubscriptionSettingsDatabase Create(SPDatabaseParameters databaseParameters, string failoverInstance)
		{
			if (databaseParameters == null)
			{
				throw new ArgumentNullException("databaseParameters");
			}
			databaseParameters.Validate(SPDatabaseValidation.None);
			SPDatabaseServiceInstance spdatabaseServiceInstance = databaseParameters.EnsureServiceInstance();
			SPSubscriptionSettingsDatabase spsubscriptionSettingsDatabase = new SPSubscriptionSettingsDatabase(databaseParameters.Database, spdatabaseServiceInstance);
			if (!string.IsNullOrEmpty(databaseParameters.Username) && !string.IsNullOrEmpty(databaseParameters.Password))
			{
				spsubscriptionSettingsDatabase.Username = databaseParameters.Username;
				spsubscriptionSettingsDatabase.Password = databaseParameters.Password;
			}
			if (!string.IsNullOrEmpty(failoverInstance))
			{
				spsubscriptionSettingsDatabase.AddFailoverServiceInstance(failoverInstance);
			}
			return spsubscriptionSettingsDatabase;
		}

		// Token: 0x0400CED9 RID: 52953
		private const string ApplicationPoolRoleName = "SubscriptionSettingsService_Application_Pool";

		// Token: 0x0400CEDA RID: 52954
		private static readonly string[] SprocsUsedByApplicationPool = new string[]
		{
			"proc_DropPropertySet", "proc_DropSubscriptionMapping", "proc_GetPropertySet", "proc_GetPropertySetIdsByType", "proc_GetSubscriptionPropertySet", "proc_GetSubscriptionPropertySetId", "proc_PutPropertySet", "proc_SetSubscriptionMapping", "proc_SetSubscriptionPropertySet", "proc_GetSubscriptionMetadata",
			"proc_PutSubscriptionMetadata", "proc_DeleteSubscriptionMetadata"
		};
	}
}
