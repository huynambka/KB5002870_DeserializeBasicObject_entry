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

namespace Microsoft.SharePoint.Administration;

[Guid("f1db1dc8-01b7-4d73-a253-c679894640f4")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageDatabase : SPDatabase
{
	internal const string UsageDatabaseNamePrefix = "WSS_Logging";

	internal override SqlPartitionKey PartitionKey => null;

	public SPUsageDatabase()
	{
	}

	public SPUsageDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: this(name, serviceInstance, null, null)
	{
	}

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
		NeedsUpgrade = true;
		Status = SPObjectStatus.Offline;
	}

	public override void Provision()
	{
		ULS.SendTraceTag(942963321u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage database provisioning.");
		if (Status == SPObjectStatus.Online)
		{
			ULS.SendTraceTag(963082800u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage database provisioning (database was online).");
			return;
		}
		Status = SPObjectStatus.Provisioning;
		Update();
		bool flag = false;
		bool exists = base.Exists;
		bool flag2 = false;
		if (exists)
		{
			flag2 = IsEmpty();
			flag = TableExists("Configuration");
		}
		if (!exists || (exists && flag2))
		{
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add(DatabaseOptions.AutoClose, value: false);
			SqlAzureEditionStandard sqlAzureOptions = null;
			try
			{
				SPDatabase.Provision(this, base.ConnectionString, SqlFile.UsageDatabase, dictionary, sqlAzureOptions);
				NeedsUpgrade = false;
			}
			catch (SqlException ex)
			{
				bool flag3 = false;
				foreach (SqlError error in ex.Errors)
				{
					if (error.Number == 5170)
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					throw;
				}
				string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
				{
					base.ConnectionString.InitialCatalog,
					Guid.NewGuid()
				});
				base.ConnectionString.InitialCatalog = text;
				SPDatabase.Provision(this, base.ConnectionString, SqlFile.UsageDatabase, dictionary);
				NeedsUpgrade = false;
				Name = text;
				Update();
			}
		}
		else
		{
			if (!flag)
			{
				throw new SPUncleanDatabaseException(Name, base.Server.Address);
			}
			try
			{
				NeedsUpgrade = true;
				SPManager instance = SPManager.Instance;
				instance.RunUpgradeSession(this, bRecursive: true);
			}
			catch (SPUpgradeException)
			{
				ULS.SendTraceTag(963605361u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Upgrade of Usage Service Database '{0}' failed during DB attach.", Name);
				throw;
			}
		}
		ULS.SendTraceTag(942963322u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensure that timer service has access to usage database.");
		EnsureTimerServiceAccess();
		ULS.SendTraceTag(1802057528u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensure that application pool account has access to usage database.");
		EnsureApplicationPoolReadAccess();
		ULS.SendTraceTag(943009889u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Set usage database status to Online.");
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(943009890u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "End usage database provisioning.");
	}

	public new void GrantAccess(string account, string role)
	{
		base.GrantAccess(account, role);
	}

	internal static SPUsageDatabase Create(SPDatabaseParameters databaseParameters)
	{
		if (databaseParameters == null)
		{
			throw new ArgumentNullException("databaseParameters");
		}
		ULS.SendTraceTag(943009891u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensuring usage database service and service instance exist.");
		SPDatabaseServiceInstance serviceInstance = databaseParameters.EnsureServiceInstance();
		ULS.SendTraceTag(943009892u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Registering new usage database in configuration database.");
		SPUsageDatabase sPUsageDatabase = new SPUsageDatabase(databaseParameters.Database, serviceInstance, databaseParameters.Username, databaseParameters.Password);
		sPUsageDatabase.AddFailoverServiceInstance(databaseParameters.FailoverPartner);
		ULS.SendTraceTag(943009893u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "New usage database assigned id '{0}'.", sPUsageDatabase.Id.ToString());
		return sPUsageDatabase;
	}

	internal void PostProvision()
	{
		ULS.SendTraceTag(1630876023u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Starting post-provisioning usage database schema for database: {0}", Name);
		base.SqlSession.ExecuteScript(Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("Template\\sql\\diagnostics.sql"), 0);
		ULS.SendTraceTag(1630876024u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended post-provisioning usage database schema for database: {0}", Name);
	}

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
			ULS.SendTraceTag(943009894u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Access for LocalService account will not be granted to Usage DB '{0}'.", Name);
			return;
		}
		ULS.SendTraceTag(943009895u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Getting machine relative security identifier for account '{0}'.", processIdentity.Username);
		bool isMachineAccount;
		SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.ServiceInstance.Server, out isMachineAccount);
		try
		{
			ULS.SendTraceTag(943009896u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Granting access to Usage DB '{0}' to account '{1}'.", Name, processIdentity.Username);
			GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
			ULS.SendTraceTag(943009897u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Granted access to Usage DB '{0}' to account '{1}'.", Name, processIdentity.Username);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943009898u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "An error occured while trying to grant '{0}' SPDataAccessRole of the '{1}' database.  This may be expected if the caller does not have permisssion to add these users to the SPDataAccessRole group in the database or if the database is read-only.  To ensure that SharePoint functions correctly, manually add the accounts specified above to the SPDataAccessRole group of the database before performing this operation.  The following information was provided with this error: {2}", processIdentity.Username, Name, ex.ToString());
			throw;
		}
	}

	private void EnsureApplicationPoolReadAccess()
	{
		if (!(SPWebService.ContentService != null) || SPWebService.ContentService.ApplicationPools == null)
		{
			return;
		}
		foreach (SPApplicationPool applicationPool in SPWebService.ContentService.ApplicationPools)
		{
			try
			{
				if (applicationPool.CurrentIdentityType == IdentityType.SpecificUser && applicationPool.ManagedAccount != null)
				{
					GrantAccess(applicationPool.ManagedAccount.Sid, "SPReadOnly");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1802057529u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "An error occured while trying to grant '{0}' SPReadOnlyRole of the '{1}' database.  The following information was provided with this error: {2}", applicationPool.ManagedAccount.Name, Name, ex.ToString());
				throw;
			}
		}
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPName", Name);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SPUsageDatabaseBackupRestoreTypeName"));
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SPUsageDatabaseBackupRestoreDescription"));
	}
}
