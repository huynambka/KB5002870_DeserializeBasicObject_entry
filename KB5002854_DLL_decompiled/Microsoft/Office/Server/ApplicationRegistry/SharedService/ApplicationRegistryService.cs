using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SharedService;

[Guid("8936CEB1-6B3C-4b18-B270-A8AAAB9B5AA7")]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal sealed class ApplicationRegistryService : SPService, IServiceAdministration, IBackupRestore
{
	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanRenameOnRestore => false;

	string IBackupRestore.Name
	{
		get
		{
			return StringResourceManager.GetString((LocStringId)9016);
		}
		set
		{
		}
	}

	public ApplicationRegistryService()
	{
	}

	public ApplicationRegistryService(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[0];
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		if (serviceApplicationType == null)
		{
			throw new ArgumentNullException("serviceApplicationType");
		}
		if (serviceApplicationType != typeof(ApplicationRegistryServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(StringResourceManager.GetString((LocStringId)9016), StringResourceManager.GetString((LocStringId)9017));
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		return CreateApplication(name, serviceApplicationType, provisioningContext.IisWebServiceApplicationPool);
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPIisWebServiceApplicationPool appPool)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (serviceApplicationType != typeof(ApplicationRegistryServiceApplication))
		{
			throw new NotSupportedException();
		}
		ApplicationRegistryServiceApplication applicationRegistryServiceApplication = ((SPPersistedObject)this).Farm.GetObject(name, ((SPPersistedObject)this).Id, serviceApplicationType) as ApplicationRegistryServiceApplication;
		if ((SPPersistedObject)(object)applicationRegistryServiceApplication == (SPPersistedObject)null)
		{
			SPDatabaseParameters parameters = SPDatabaseParameters.CreateParameters("Application_Registry_Service_DB", (SPDatabaseParameterOptions)1);
			applicationRegistryServiceApplication = ApplicationRegistryServiceApplication.Create(name, this, parameters);
			applicationRegistryServiceApplication.ServiceDatabase.SetGrantAccess(appPool.GetSecurityIdentifier());
		}
		return (SPServiceApplication)(object)applicationRegistryServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (((object)serviceApplication).GetType() != typeof(ApplicationRegistryServiceApplication))
		{
			throw new NotSupportedException();
		}
		ApplicationRegistryServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)((SPPersistedObject)this).Farm.ServiceProxies).GetValue<ApplicationRegistryServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)9018));
		}
		ApplicationRegistryServiceApplicationProxy applicationRegistryServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<ApplicationRegistryServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)applicationRegistryServiceApplicationProxy == (SPPersistedObject)null)
		{
			applicationRegistryServiceApplicationProxy = new ApplicationRegistryServiceApplicationProxy(name, value, ((ApplicationRegistryServiceApplication)(object)serviceApplication).ServiceDatabase);
			((SPPersistedObject)applicationRegistryServiceApplicationProxy).Update();
		}
		return (SPServiceApplicationProxy)(object)applicationRegistryServiceApplicationProxy;
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		((SPBackupRestoreInformation)info).SetParameter("SPName", (object)((SPPersistedObject)this).Name);
		return true;
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		((SPBackupRestoreInformation)info).CurrentProgress = 50;
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		((SPBackupRestoreInformation)info).CurrentProgress = 100;
		return true;
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString((LocStringId)9016));
		val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString((LocStringId)9017));
		foreach (ApplicationRegistryServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications)
		{
			if (!((SPPersistedObject)(object)item == (SPPersistedObject)null))
			{
				((IBackupRestore)item).AddBackupObjects(val);
			}
		}
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		((SPBackupRestoreInformation)info).CurrentProgress = 50;
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info != null)
		{
			((SPBackupRestoreInformation)info).CurrentProgress = 100;
		}
		return true;
	}
}
