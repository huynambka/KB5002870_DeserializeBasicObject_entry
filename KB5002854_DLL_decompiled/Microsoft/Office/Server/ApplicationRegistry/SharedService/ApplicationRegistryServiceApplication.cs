using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SharedService;

[Guid("EB318CFA-7907-4e17-BA95-08686B7ED49C")]
internal sealed class ApplicationRegistryServiceApplication : SPServiceApplication, IBackupRestore
{
	public const string DeprecatedMessage = "O12 Application Registry API is deprecated. Please use BusinessData.";

	[Persisted]
	private ApplicationRegistryServiceDatabase serviceDatabase;

	[Persisted]
	private bool provisioned;

	internal ApplicationRegistryServiceDatabase ServiceDatabase => serviceDatabase;

	public override string TypeName => StringResourceManager.GetString((LocStringId)9016);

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
			return ((SPPersistedObject)this).Name;
		}
		set
		{
			((SPPersistedObject)this).Name = value;
		}
	}

	Guid IBackupRestore.Id
	{
		get
		{
			return ((SPPersistedObject)this).Id;
		}
		set
		{
			((SPPersistedObject)this).Id = value;
		}
	}

	public ApplicationRegistryServiceApplication()
	{
	}

	public ApplicationRegistryServiceApplication(string name, ApplicationRegistryService service)
		: base(name, (SPService)(object)service)
	{
	}

	internal static ApplicationRegistryServiceApplication Create(string name, ApplicationRegistryService service, SPDatabaseParameters parameters)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		ApplicationRegistryServiceApplication applicationRegistryServiceApplication = null;
		applicationRegistryServiceApplication = new ApplicationRegistryServiceApplication(name, service);
		((SPPersistedObject)applicationRegistryServiceApplication).Update();
		try
		{
			parameters.Validate((SPDatabaseValidation)1);
			SPDatabaseServiceInstance serviceInstance = parameters.EnsureServiceInstance();
			((SPPersistedObject)(applicationRegistryServiceApplication.serviceDatabase = new ApplicationRegistryServiceDatabase(parameters.Database, serviceInstance))).Update();
			((SPPersistedObject)applicationRegistryServiceApplication).Update();
			return applicationRegistryServiceApplication;
		}
		catch
		{
			if ((SPPersistedObject)(object)applicationRegistryServiceApplication != (SPPersistedObject)null)
			{
				((SPPersistedObject)applicationRegistryServiceApplication).Delete();
			}
			throw;
		}
	}

	public override void Provision()
	{
		if (!((SPServiceApplication)this).Service.AutoProvision)
		{
			((SPServiceApplication)this).Service.AutoProvision = true;
			((SPPersistedObject)((SPServiceApplication)this).Service).Update();
		}
		if (!provisioned)
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)4;
			if ((SPPersistedObject)(object)serviceDatabase != (SPPersistedObject)null)
			{
				((SPPersistedObject)serviceDatabase).Provision();
			}
			((SPServiceApplication)this).Provision();
			provisioned = true;
			((SPPersistedObject)this).Status = (SPObjectStatus)0;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Unprovision(bool deleteData)
	{
		if (((SPServiceApplication)this).Service.AutoProvision && ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPServiceApplication)this).Service.Applications).Count == 1)
		{
			((SPServiceApplication)this).Service.AutoProvision = false;
			((SPPersistedObject)((SPServiceApplication)this).Service).Update();
		}
		((SPPersistedObject)this).Status = (SPObjectStatus)3;
		if (deleteData && (SPPersistedObject)(object)serviceDatabase != (SPPersistedObject)null)
		{
			((SPPersistedObject)serviceDatabase).Unprovision();
		}
		((SPServiceApplication)this).Unprovision(deleteData);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	public override void Delete()
	{
		ApplicationRegistryServiceProxy applicationRegistryServiceProxy = ((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(ApplicationRegistryServiceProxy)) as ApplicationRegistryServiceProxy;
		if ((SPPersistedObject)(object)applicationRegistryServiceProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)9018));
		}
		ApplicationRegistryServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)applicationRegistryServiceProxy).ApplicationProxies).GetValue<ApplicationRegistryServiceApplicationProxy>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9029), new object[1] { ((SPPersistedObject)this).Name }));
		}
		((SPServiceApplication)this).Delete();
		if ((SPPersistedObject)(object)serviceDatabase != (SPPersistedObject)null)
		{
			((SPPersistedObject)serviceDatabase).Delete();
			serviceDatabase = null;
		}
	}

	public override bool IsConnected(SPServiceApplicationProxy proxy)
	{
		bool result = false;
		ApplicationRegistryServiceApplicationProxy applicationRegistryServiceApplicationProxy = proxy as ApplicationRegistryServiceApplicationProxy;
		if ((SPPersistedObject)(object)applicationRegistryServiceApplicationProxy != (SPPersistedObject)null)
		{
			result = ((SPPersistedObject)this).Name == ((SPPersistedObject)applicationRegistryServiceApplicationProxy).Name;
		}
		return result;
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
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
		if (!(((object)parent.IBackupRestore).GetType() != typeof(ApplicationRegistryService)))
		{
			SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
			val.Information.SetParameter("SPTypeName", (object)string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9016), new object[1] { ((SPPersistedObject)this).Name }));
			val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString((LocStringId)9017));
			if ((SPPersistedObject)(object)serviceDatabase != (SPPersistedObject)null)
			{
				((SPDatabase)serviceDatabase).CanSelectForBackup = false;
				((SPDatabase)serviceDatabase).CanSelectForRestore = false;
				((SPDatabase)serviceDatabase).AddBackupObjects(val);
			}
			ApplicationRegistryServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<ApplicationRegistryServiceProxy>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)9018));
			}
			ApplicationRegistryServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<ApplicationRegistryServiceApplicationProxy>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
			{
				((IBackupRestore)value2).AddBackupObjects(val);
			}
		}
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		((SPBackupRestoreInformation)info).CurrentProgress = 50;
		ApplicationRegistryService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<ApplicationRegistryService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)9019));
		}
		if ((int)info.RestoreMethod == 2)
		{
			info.Rename();
			ApplicationRegistryServiceApplication value2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<ApplicationRegistryServiceApplication>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9020), new object[1] { ((SPPersistedObject)this).Name }));
			}
		}
		info.ChangePersistedObjectParentId(((SPPersistedObject)value).Id);
		((SPPersistedObject)this).Update();
		((SPBackupRestoreInformation)info).SetParameter("ApplicationId", (object)((SPPersistedObject)this).Id.ToString());
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		AttachDatabase(info, this);
		((SPPersistedObject)this).Update();
		((SPPersistedObject)this).Provision();
		((SPBackupRestoreInformation)info).CurrentProgress = 100;
		return true;
	}

	private static void AttachDatabase(SPRestoreInformation info, ApplicationRegistryServiceApplication application)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("application");
		}
		bool flag = false;
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)info).Children)
		{
			SPBackupRestoreObject val = child;
			ApplicationRegistryServiceDatabase applicationRegistryServiceDatabase = val.IBackupRestore as ApplicationRegistryServiceDatabase;
			if ((SPPersistedObject)(object)applicationRegistryServiceDatabase != (SPPersistedObject)null)
			{
				if (flag)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9022), new object[1] { ((SPPersistedObject)application).Name }));
				}
				application.serviceDatabase = applicationRegistryServiceDatabase;
				flag = true;
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9023), new object[1] { ((SPPersistedObject)application).Name }));
		}
	}
}
