using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("b80a6192-56bf-452b-b34b-11a2cf05662c")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class StateService : SPService, IServiceAdministration, IBackupRestore
{
	public override string TypeName => StringResourceManager.GetString("StateServiceInstanceTypeName");

	public override string Description => StringResourceManager.GetString("StateServiceDescription");

	public override bool Hidden => true;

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
			return true;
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
			return true;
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
			return StringResourceManager.GetString("StateServiceBackupRestoreName");
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	[Obsolete("This constructor is reserved for WSS Administration infrastructure.")]
	public StateService()
	{
	}

	public StateService(string serviceName, SPFarm farm)
		: base(serviceName, farm)
	{
		ULS.SendTraceTag(946562677u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateService: this({0}, {1}) called.", serviceName, ((SPPersistedObject)(object)farm == (SPPersistedObject)null) ? "<null>" : ((SPPersistedObject)farm).Id.ToString());
	}

	public override void Update()
	{
		((SPPersistedObject)this).Update();
		StateServiceExpiredSessionJobDefinition.EnsureJob(SPFarm.Local);
		SPHealthAnalyzer.RegisterRules(Assembly.GetExecutingAssembly());
	}

	public static StateService GetService(SPFarm farm)
	{
		StateService stateService = TryGetService(farm);
		if ((SPPersistedObject)(object)stateService == (SPPersistedObject)null)
		{
			throw new StateServiceLocalizedException("StateServiceNotFound");
		}
		return stateService;
	}

	public static StateService TryGetService(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			return null;
		}
		return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<StateService>(string.Empty);
	}

	internal bool ValidateNewServiceApplicationName(string name, ref string errorMessage)
	{
		if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<StateServiceApplication>(name) != (SPPersistedObject)null)
		{
			errorMessage = StringResourceManager.GetString("NameIsNotUnique");
			return false;
		}
		return true;
	}

	SPServiceApplication IServiceAdministration.CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (name == null)
		{
			ULS.SendTraceTag(1651323185u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateService.CreateApplication name is null.");
			throw new ArgumentNullException("name");
		}
		if (serviceApplicationType == null)
		{
			ULS.SendTraceTag(1651323186u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateService.CreateApplication service application type is null ({0}).", name);
			throw new ArgumentNullException("serviceApplicationType");
		}
		ULS.SendTraceTag(946562678u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateService.CreateApplication({0}, {1}, {2}) called.", name, serviceApplicationType.Name, (provisioningContext == null) ? "<null>" : ((object)provisioningContext).ToString());
		if (serviceApplicationType == typeof(StateServiceApplication))
		{
			StateServiceApplication stateServiceApplication = ((SPPersistedObject)this).GetChild<StateServiceApplication>(name);
			if ((SPPersistedObject)(object)stateServiceApplication == (SPPersistedObject)null)
			{
				stateServiceApplication = new StateServiceApplication(name, this);
				((SPPersistedObject)stateServiceApplication).Update();
				ULS.SendTraceTag(946562679u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplication.CreateApplication \"{0}\" ({1}) created on the farm.", ((SPPersistedObject)stateServiceApplication).Name, ((SPPersistedObject)stateServiceApplication).Id.ToString());
			}
			else
			{
				ULS.SendTraceTag(946562680u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplication.CreateApplication \"{0}\" ({1}) already exists on the farm.", ((SPPersistedObject)stateServiceApplication).Name, ((SPPersistedObject)stateServiceApplication).Id.ToString());
			}
			return (SPServiceApplication)(object)stateServiceApplication;
		}
		ULS.SendTraceTag(1651323187u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceApplication.CreateApplication Unrecognized service application type ({0}).", name);
		throw new NotSupportedException();
	}

	SPServiceApplicationProxy IServiceAdministration.CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if (name == null)
		{
			ULS.SendTraceTag(1651323188u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateService.CreateProxy name is null.");
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651323189u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateService.CreateProxy service application is null ({0}).", name);
			throw new ArgumentNullException("serviceApplication");
		}
		ULS.SendTraceTag(946562681u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateService.CreateProxy({0}, [{1}, {2}], {3}) called.", name, ((SPPersistedObject)serviceApplication).Name, ((SPPersistedObject)serviceApplication).Id.ToString(), (provisioningContext == null) ? "<null>" : ((object)provisioningContext).ToString());
		StateServiceProxy child = ((SPPersistedObject)((SPPersistedObject)this).Farm).GetChild<StateServiceProxy>(((SPPersistedObject)this).Name);
		if ((SPPersistedObject)(object)child == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651323190u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateService.CreateProxy service application proxy is null ({0}).", name);
			throw new StateServiceLocalizedException("StateServiceNoProxy");
		}
		StateServiceApplication stateServiceApplication = serviceApplication as StateServiceApplication;
		if ((SPPersistedObject)(object)stateServiceApplication != (SPPersistedObject)null)
		{
			StateServiceApplicationProxy stateServiceApplicationProxy = ((SPPersistedObject)child).GetChild<StateServiceApplicationProxy>(name);
			if ((SPPersistedObject)(object)stateServiceApplicationProxy == (SPPersistedObject)null)
			{
				stateServiceApplicationProxy = new StateServiceApplicationProxy(name, stateServiceApplication, child);
				((SPPersistedObject)stateServiceApplicationProxy).Update();
				ULS.SendTraceTag(946562864u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplicationProxy \"{0}\" ({1}) created on the farm.", ((SPPersistedObject)stateServiceApplicationProxy).Name, ((SPPersistedObject)stateServiceApplicationProxy).Id.ToString());
			}
			else
			{
				ULS.SendTraceTag(946562865u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplicationProxy \"{0}\" ({1}) already exists on the farm.", ((SPPersistedObject)stateServiceApplicationProxy).Name, ((SPPersistedObject)stateServiceApplicationProxy).Id.ToString());
			}
			return (SPServiceApplicationProxy)(object)stateServiceApplicationProxy;
		}
		ULS.SendTraceTag(1651323191u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceApplication.CreateProxy Unrecognized service application type ({0}).", name);
		throw new NotSupportedException();
	}

	SPPersistedTypeDescription IServiceAdministration.GetApplicationTypeDescription(Type serviceApplicationType)
	{
		if (serviceApplicationType == typeof(StateServiceApplication))
		{
			return StateServiceApplication.GetTypeDescription();
		}
		ULS.SendTraceTag(1651323192u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceApplication.GetApplicationTypeDescription Unrecognized service application type.");
		throw new NotSupportedException();
	}

	Type[] IServiceAdministration.GetApplicationTypes()
	{
		return new Type[1] { typeof(StateServiceApplication) };
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString("StateServiceBackupRestoreType"));
		val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString("StateServiceBackupRestoreDescription"));
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications)
		{
			IBackupRestore val2 = (IBackupRestore)(object)((item is IBackupRestore) ? item : null);
			if (val2 != null)
			{
				val2.AddBackupObjects(val);
			}
		}
		foreach (StateDatabase item2 in new SPPersistedTypeCollection<StateDatabase>(((SPPersistedObject)this).Farm))
		{
			if ((SPPersistedObject)(object)item2.ServiceApplication == (SPPersistedObject)null)
			{
				((SPDatabase)item2).AddBackupObjects(val);
			}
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
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
