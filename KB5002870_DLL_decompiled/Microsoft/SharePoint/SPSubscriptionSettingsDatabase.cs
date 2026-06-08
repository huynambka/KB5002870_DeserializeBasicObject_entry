using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Guid("1A9AE81B-CEF8-4a60-BF93-44DCFBBDEF1E")]
internal sealed class SPSubscriptionSettingsDatabase : SPDatabase
{
	private const string ApplicationPoolRoleName = "SubscriptionSettingsService_Application_Pool";

	private static readonly string[] SprocsUsedByApplicationPool = new string[12]
	{
		"proc_DropPropertySet", "proc_DropSubscriptionMapping", "proc_GetPropertySet", "proc_GetPropertySetIdsByType", "proc_GetSubscriptionPropertySet", "proc_GetSubscriptionPropertySetId", "proc_PutPropertySet", "proc_SetSubscriptionMapping", "proc_SetSubscriptionPropertySet", "proc_GetSubscriptionMetadata",
		"proc_PutSubscriptionMetadata", "proc_DeleteSubscriptionMetadata"
	};

	public override string TypeName => SPResource.GetString("SubscriptionSettingsDatabaseTypeName");

	internal override SqlPartitionKey PartitionKey => null;

	public SPSubscriptionSettingsDatabase()
	{
	}

	internal SPSubscriptionSettingsDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: base(name, serviceInstance)
	{
		NeedsUpgrade = true;
		Status = SPObjectStatus.Offline;
	}

	public override void Provision()
	{
		Status = SPObjectStatus.Provisioning;
		bool flag = false;
		bool exists = base.Exists;
		bool flag2 = false;
		if (exists)
		{
			flag2 = IsEmpty();
			flag = TableExists("PropertySet");
		}
		if (!exists || (exists && flag2))
		{
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add(DatabaseOptions.AutoClose, value: false);
			SPDatabase.Provision(base.DatabaseConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("TEMPLATE\\SQL\\SubscriptionSettings.sql"), dictionary);
			NeedsUpgrade = false;
		}
		else
		{
			if (!flag)
			{
				throw new SPUncleanDatabaseException(Name, base.Server.Address);
			}
			if (NeedsUpgrade && !base.ShouldDeferUpgradeActions)
			{
				try
				{
					Invalidate();
					SPManager instance = SPManager.Instance;
					instance.RunUpgradeSession(this, bRecursive: true);
				}
				catch (SPUpgradeException ex)
				{
					ULS.SendTraceTag(913782324u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Upgrade of Subscription Settings Database '{0}' failed during DB attach.  Exception Details: {1}", Name, ex.ToString());
					throw;
				}
			}
		}
		EnsureTimerServiceAccess();
		EnsureApplicationPoolRole();
		Status = SPObjectStatus.Online;
		Update();
	}

	internal void EnsureTimerServiceAccess()
	{
		SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
		bool isMachineAccount;
		SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(SPServer.Local, out isMachineAccount);
		GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
	}

	internal void EnsureApplicationPoolRole()
	{
		if (!ExistsRole("SubscriptionSettingsService_Application_Pool"))
		{
			AddRole("SubscriptionSettingsService_Application_Pool");
		}
		string[] sprocsUsedByApplicationPool = SprocsUsedByApplicationPool;
		foreach (string storedProcedure in sprocsUsedByApplicationPool)
		{
			try
			{
				GrantStoredProcedureAccess("SubscriptionSettingsService_Application_Pool", storedProcedure);
			}
			catch (SqlException ex)
			{
				if (ex.Number == 3906)
				{
					ULS.SendTraceTag(5841356u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "GrantStoredProcedureAccess failed with Exception {0}.", ex.ToString());
					continue;
				}
				throw;
			}
		}
	}

	internal void EnsureApplicationPoolAccess(SecurityIdentifier sid)
	{
		GrantAccess(sid, "SubscriptionSettingsService_Application_Pool");
	}

	internal static SPSubscriptionSettingsDatabase Create(SPDatabaseParameters databaseParameters, string failoverInstance)
	{
		if (databaseParameters == null)
		{
			throw new ArgumentNullException("databaseParameters");
		}
		databaseParameters.Validate(SPDatabaseValidation.None);
		SPDatabaseServiceInstance serviceInstance = databaseParameters.EnsureServiceInstance();
		SPSubscriptionSettingsDatabase sPSubscriptionSettingsDatabase = new SPSubscriptionSettingsDatabase(databaseParameters.Database, serviceInstance);
		if (!string.IsNullOrEmpty(databaseParameters.Username) && !string.IsNullOrEmpty(databaseParameters.Password))
		{
			sPSubscriptionSettingsDatabase.Username = databaseParameters.Username;
			sPSubscriptionSettingsDatabase.Password = databaseParameters.Password;
		}
		if (!string.IsNullOrEmpty(failoverInstance))
		{
			sPSubscriptionSettingsDatabase.AddFailoverServiceInstance(failoverInstance);
		}
		return sPSubscriptionSettingsDatabase;
	}
}
