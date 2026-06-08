using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("58809b69-f856-44a7-88fb-780d53c07a77")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class StateServiceApplication : SPServiceApplication, IBackupRestore
{
	public override string TypeName => StringResourceManager.GetString("StateServiceApplicationName");

	public StateDatabaseCollection Databases => new StateDatabaseCollection(this);

	public bool CanIssueNewSession
	{
		get
		{
			StateDatabaseCollection databases = Databases;
			StateDatabase[] weightedDatabases = databases.WeightedDatabases;
			return weightedDatabases.Length > 0;
		}
	}

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	Guid IBackupRestore.Id
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Id;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Id = value;
		}
	}

	string IBackupRestore.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((SPPersistedObject)this).Name;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
			((SPPersistedObject)this).Name = value;
		}
	}

	[Obsolete("This method is reserved for SharePoint adminstration only.")]
	public StateServiceApplication()
	{
	}

	public StateServiceApplication(string name, StateService service)
		: base(name, (SPService)(object)service)
	{
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651323193u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceApplication.StateServiceApplication() No service specified ({0})", name);
			throw new ArgumentNullException("service");
		}
		StateService stateService = StateService.TryGetService(((SPPersistedObject)this).Farm);
		ULS.SendTraceTag(946562866u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplication: Created with name \"{0}\" (service is local:{1}).", name, (SPPersistedObject)(object)stateService == (SPPersistedObject)(object)service);
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPService)service).AutoProvision = true;
		((SPPersistedObject)service).Update();
	}

	internal static SPPersistedTypeDescription GetTypeDescription()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new SPPersistedTypeDescription(StringResourceManager.GetString("StateServiceApplicationName"), StringResourceManager.GetString("StateServiceApplicationDescription"));
	}

	internal void ReGrantDefaultServiceAccess()
	{
		((SPServiceApplication)this).OnDependentProcessIdentityChanged();
	}

	public override bool IsConnected(SPServiceApplicationProxy proxy)
	{
		StateServiceApplicationProxy stateServiceApplicationProxy = proxy as StateServiceApplicationProxy;
		if ((SPPersistedObject)(object)stateServiceApplicationProxy != (SPPersistedObject)null)
		{
			return (SPPersistedObject)(object)stateServiceApplicationProxy.GetServiceApplication() == (SPPersistedObject)(object)this;
		}
		return false;
	}

	internal IEnumerable<SecurityIdentifier> GetAdminProcessIdentities()
	{
		HashSet<SecurityIdentifier> adminProcessIdentities = new HashSet<SecurityIdentifier>();
		SPWebService adminWebService = SPWebService.AdministrationService;
		if ((SPPersistedObject)(object)adminWebService != (SPPersistedObject)null)
		{
			foreach (SPApplicationPool item in (SPPersistedObjectCollection<SPApplicationPool>)(object)adminWebService.ApplicationPools)
			{
				SecurityIdentifier currentSecurityIdentifier = ((SPProcessIdentity)item).CurrentSecurityIdentifier;
				if (currentSecurityIdentifier != null && !adminProcessIdentities.Contains(currentSecurityIdentifier))
				{
					adminProcessIdentities.Add(currentSecurityIdentifier);
				}
			}
		}
		foreach (SecurityIdentifier item2 in adminProcessIdentities)
		{
			yield return item2;
		}
	}

	protected override void OnDependentProcessIdentityChanged()
	{
		ULS.SendTraceTag(946562867u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceApplication.OnDependentProcessIdentityChanged(): {0} ({1}) [{2} databases]", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id, ((SPPersistedObjectCollection<StateDatabase>)(object)Databases).Count);
		((SPServiceApplication)this).OnDependentProcessIdentityChanged();
		GrantAccessInternal(((SPServiceApplication)this).GetDependentProcessIdentities(), StateDatabase.PermissionsType.WSS_Content_Application_Pools);
		GrantAccessInternal(GetAdminProcessIdentities(), StateDatabase.PermissionsType.SPDataAccess);
	}

	private void GrantAccessInternal(IEnumerable<SecurityIdentifier> securityIdentifiers, StateDatabase.PermissionsType permissionType)
	{
		if (securityIdentifiers != null)
		{
			foreach (StateDatabase item in (SPPersistedObjectCollection<StateDatabase>)(object)Databases)
			{
				item.GrantAccessInternal(securityIdentifiers, permissionType);
			}
			return;
		}
		ULS.SendTraceTag(1651323233u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateServiceApplication.GrantAccessInternal(): No security identifiers available.");
	}

	private void ThrowIfNonFarmAdministrator()
	{
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(1651323234u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateServiceApplication.ThrowIfNonFarmAdministrator ({0}): Attempting to access farm admin restricted mode.", ((SPPersistedObject)this).Name);
			throw new SecurityException();
		}
	}

	public override void Provision()
	{
		ThrowIfNonFarmAdministrator();
		ULS.SendTraceTag(946562868u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplication.Provision() called ({0} [{1}]).", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id.ToString());
		if (((SPPersistedObjectCollection<StateDatabase>)(object)Databases).Count == 0)
		{
			SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters("StateService", (SPDatabaseParameterOptions)1);
			Databases.CreateAndAdd(databaseParameters);
		}
		else
		{
			ULS.SendTraceTag(946562869u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplication.Provision() is not creating a new database since it already has at least one.");
		}
		if (!((SPServiceApplication)this).Service.AutoProvision)
		{
			((SPServiceApplication)this).Service.AutoProvision = true;
			((SPPersistedObject)((SPServiceApplication)this).Service).Update();
		}
		((SPServiceApplication)this).Provision();
	}

	public override void Unprovision(bool delete)
	{
		ThrowIfNonFarmAdministrator();
		ULS.SendTraceTag(1651323235u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplication.Unprovision() called ({0} [{1}]).", ((SPPersistedObject)this).Name, ((SPPersistedObject)this).Id.ToString());
		((SPServiceApplication)this).Unprovision(delete);
		StateDatabase[] array = Databases.ToArray();
		StateDatabase[] array2 = array;
		foreach (StateDatabase stateDatabase in array2)
		{
			stateDatabase.ServiceApplication = null;
			if (delete)
			{
				((SPPersistedObject)stateDatabase).Unprovision();
			}
			((SPPersistedObject)stateDatabase).Delete();
		}
		if (((SPServiceApplication)this).Service.AutoProvision && ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPServiceApplication)this).Service.Applications).Count == 1)
		{
			((SPServiceApplication)this).Service.AutoProvision = false;
			((SPPersistedObject)((SPServiceApplication)this).Service).Update();
		}
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
	}

	internal StateDatabase GetLoadBalancedDB(string key)
	{
		StateDatabase[] weightedDatabases = Databases.WeightedDatabases;
		if (weightedDatabases == null || weightedDatabases.Length < 1)
		{
			ULS.SendTraceTag(946562871u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplication: GetLoadBalancedDB() failed due to no weighted databases.");
			return null;
		}
		return weightedDatabases[Math.Abs(key.GetHashCode()) % weightedDatabases.Length];
	}

	internal StateDatabase GetDatabaseForId(Guid dbGuid)
	{
		foreach (StateDatabase item in (SPPersistedObjectCollection<StateDatabase>)(object)Databases)
		{
			if (((SPPersistedObject)item).Id == dbGuid)
			{
				return item;
			}
		}
		ULS.SendTraceTag(1651323237u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateServiceApplication.GetDatabaseForId() Guid not found ({0})", dbGuid.ToString("D", CultureInfo.InvariantCulture));
		return null;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (((object)parent.IBackupRestore).GetType() != typeof(StateService))
		{
			return;
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString("StateServiceBackupRestoreApplicationType"));
		val.Information.SetParameter("SPDescription", (object)string.Empty);
		foreach (StateDatabase item in (SPPersistedObjectCollection<StateDatabase>)(object)Databases)
		{
			((SPDatabase)item).AddBackupObjects(val);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		Guid id = ((SPPersistedObject)StateService.GetService(SPFarm.Local)).Id;
		StateServiceApplication stateServiceApplication = ((SPBackupRestoreInformation)args).Self.IBackupRestore as StateServiceApplication;
		StateServiceApplication stateServiceApplication2 = SPFarm.Local.GetObject(((SPPersistedObject)stateServiceApplication).Id) as StateServiceApplication;
		if ((SPPersistedObject)(object)stateServiceApplication2 == (SPPersistedObject)null)
		{
			stateServiceApplication2 = SPFarm.Local.GetObject(((SPPersistedObject)stateServiceApplication).Name, id, typeof(StateServiceApplication)) as StateServiceApplication;
		}
		if ((SPPersistedObject)(object)stateServiceApplication2 == (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString("StateServiceBackupRestoreObjectCreated"));
			args.ChangePersistedObjectParentId(id);
			((SPPersistedObject)stateServiceApplication).Update();
		}
		else if ((int)args.RestoreMethod == 2)
		{
			((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString("StateServiceBackupRestoreObjectExists");
		}
		else
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString("StateServiceBackupRestoreObjectOverwrite"));
			args.MergeSPPersistedObjectState((SPPersistedObject)(object)stateServiceApplication2);
			((SPPersistedObject)stateServiceApplication2).Update();
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
