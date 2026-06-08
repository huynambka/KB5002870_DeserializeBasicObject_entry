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

namespace Microsoft.SharePoint.Administration;

[Guid("61514101-A86E-40EC-AAE3-70E6253A2864")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTimerServiceDatabase : SPDatabase
{
	private const string SPTimerServiceDatabaseSqlScript = "Template\\sql\\TimerServicedb.sql";

	internal override SqlPartitionKey PartitionKey => null;

	internal Version StoredProceduresSchemaVersion
	{
		get
		{
			Version buildVersion = base.BuildVersion;
			return base.VersionsCache[new Guid("3CB602E7-5019-4E0F-B4FE-A8BDC74F6860")];
		}
	}

	internal SPTimerServiceDBSqlSchema Schema => SPTimerServiceDBSqlSchema.GetSchemaForVersion(SchemaVersion);

	internal Version SchemaVersion
	{
		get
		{
			Version buildVersion = base.BuildVersion;
			return base.VersionsCache[new Guid("9C13C017-E958-4EF4-AD63-96803B398D6C")];
		}
	}

	internal static string[] DatabaseRoles => new string[1] { "TimerService" };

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

	public SPTimerServiceDatabase()
	{
	}

	internal SPTimerServiceDatabase(SPDatabaseParameters databaseParameters)
		: base(databaseParameters)
	{
	}

	internal static SPTimerServiceDatabase Create(SPDatabaseParameters databaseParameters)
	{
		databaseParameters.EnsureServiceInstance();
		SPTimerServiceDatabase sPTimerServiceDatabase = new SPTimerServiceDatabase(databaseParameters);
		sPTimerServiceDatabase.NeedsUpgrade = true;
		try
		{
			sPTimerServiceDatabase.Update();
			return sPTimerServiceDatabase;
		}
		catch
		{
			ULS.SendTraceTag(25002882u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Database object already exist with name : {0}", new object[1] { sPTimerServiceDatabase.Name }));
			throw;
		}
	}

	public override void Provision()
	{
		ULS.SendTraceTag(25002883u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Entering SPTimerServiceDatabase::Provision()");
		Status = SPObjectStatus.Provisioning;
		ULS.SendTraceTag(25002884u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning Timer Service Database with Connection String '{0}'", new object[1] { SqlSession.GetConnectionStringForLogging(base.DatabaseConnectionString) }));
		ULS.SendTraceTag(25002885u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Provisioning Timer Service Database with SQL script at '{0}'", new object[1] { Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\TimerServicedb.sql", 15) }));
		bool flag = false;
		bool exists = base.Exists;
		bool flag2 = false;
		if (exists)
		{
			flag2 = IsEmpty();
			flag = TableExists("TimerJobHistory");
		}
		if (!exists || (exists && flag2))
		{
			Update();
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add(DatabaseOptions.AutoClose, value: false);
			ULS.SendTraceTag(25002886u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database does not exist or exist but is empty, provisioning the database.");
			SPDatabase.Provision(base.AdminSqlSession.ConnectionString, Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("Template\\sql\\TimerServicedb.sql", 15), dictionary);
			ULS.SendTraceTag(25002887u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database has been provisioned.");
			NeedsUpgrade = false;
		}
		else
		{
			if (!flag)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Database {0} at Server {1} is at invalid state and cannot be used for SPTimerService database.", new object[2]
				{
					Name,
					base.Server.Address
				}));
			}
			UpdateWithNoObjectCallbackCheck();
			if (NeedsUpgrade && !base.ShouldDeferUpgradeActions && IsBackwardsCompatible == TriState.False)
			{
				try
				{
					ULS.SendTraceTag(25002888u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database contains valid schema, invalidating.");
					Invalidate();
					ULS.SendTraceTag(25002889u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Upgrading SPTimerService database to present schema.");
					SPManager instance = SPManager.Instance;
					instance.RunUpgradeSession(this, bRecursive: true);
					ULS.SendTraceTag(25002890u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database upgraded to present schema.");
				}
				catch (SPUpgradeException)
				{
					ULS.SendTraceTag(25002891u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Upgrade of SPTimerService Database '{0}' failed during DB attach.", Name);
					throw;
				}
			}
		}
		GrantOwnerAccessToDatabaseAccount();
		try
		{
			ULS.SendTraceTag(25002892u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensure that timer service has access to SPTimerService database.");
			EnsureTimerServiceAccess();
			ULS.SendTraceTag(25002893u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ensure that application pool account has access to SPTimerService database.");
			EnsureApplicationPoolAccess();
		}
		catch (SqlException ex2)
		{
			if (ex2.Number != 3906)
			{
				throw;
			}
			ULS.SendTraceTag(25002894u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Ensure SQL roles on objects of SPTimerService database '{0}' failed.", Name);
		}
		ULS.SendTraceTag(25002895u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Set SPTimerService database status to Online.");
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(25002896u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPTimerServiceDatabase::Provision()");
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(25002897u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioned the TimerService Database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Unprovision();
		ULS.SendTraceTag(25002898u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "TimerService Database unprovisioned.");
	}

	public override void Delete()
	{
		ULS.SendTraceTag(25002899u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Deleting SPTimerService database.");
		if (base.SqlSession != null)
		{
			base.SqlSession.ClearPool();
		}
		base.Delete();
		ULS.SendTraceTag(25002900u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPTimerService Database deleted.");
	}

	internal void EnsureTimerServiceAccess()
	{
		SPTimerService timerService = base.Farm.TimerService;
		if (!(timerService == null) && !(timerService.ProcessIdentity == null))
		{
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			bool isMachineAccount;
			SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.ServiceInstance.Server, out isMachineAccount);
			GrantAccess(machineRelativeSecurityIdentifier, SPConstants.ContentApplicationSqlRole);
		}
	}

	internal void EnsureApplicationPoolAccess()
	{
		if (!(SPWebService.ContentService != null) || SPWebService.ContentService.ApplicationPools == null)
		{
			return;
		}
		foreach (SPApplicationPool applicationPool in SPWebService.ContentService.ApplicationPools)
		{
			if (applicationPool.CurrentIdentityType == IdentityType.SpecificUser && applicationPool.ManagedAccount != null)
			{
				GrantAccess(applicationPool.ManagedAccount.Sid, SPConstants.ContentApplicationSqlRole);
			}
		}
	}

	internal void AddShellAccessRoleAdminDB(string user)
	{
		try
		{
			AddUserToShellAccessRole(user);
		}
		catch (Exception)
		{
		}
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPTypeName", "Timer Service Database");
		sPBackupRestoreObject.Information.SetParameter("SPDescription", "Dedicated Timer Service Database");
	}
}
