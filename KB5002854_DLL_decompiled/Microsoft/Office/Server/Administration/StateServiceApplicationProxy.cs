using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("CB4E7119-E780-4747-B2DA-4F99CAB4C884")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class StateServiceApplicationProxy : SPServiceApplicationProxy, IBackupRestore
{
	[Persisted]
	private Guid _applicationId;

	public override string TypeName => StringResourceManager.GetString("StateServiceApplicationProxyName");

	public string ApplicationName
	{
		get
		{
			StateServiceApplication serviceApplication = GetServiceApplication();
			if (!((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null))
			{
				return ((SPPersistedObject)serviceApplication).Name;
			}
			return string.Empty;
		}
	}

	public string ApplicationId
	{
		get
		{
			StateServiceApplication serviceApplication = GetServiceApplication();
			if (!((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null))
			{
				return ((SPPersistedObject)serviceApplication).Id.ToString();
			}
			return string.Empty;
		}
	}

	public bool CanIssueNewSession
	{
		get
		{
			StateServiceApplication serviceApplication = GetServiceApplication();
			if (!((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null))
			{
				return serviceApplication.CanIssueNewSession;
			}
			return false;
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

	[Obsolete("This constructor is reserved for WSS Administration infrastructure.")]
	public StateServiceApplicationProxy()
	{
	}

	public StateServiceApplicationProxy(string serviceProxyName, StateServiceApplication application, StateServiceProxy proxy)
		: base(serviceProxyName, (SPServiceProxy)(object)proxy)
	{
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1664446840u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceApplicationProxy.StateServiceApplicationProxy() application not specified.");
			throw new ArgumentNullException("application");
		}
		_applicationId = ((SPPersistedObject)application).Id;
		ULS.SendTraceTag(1651323238u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplicationProxy.StateServiceApplicationProxy() ({0})", ((SPPersistedObject)(object)application == (SPPersistedObject)null || ((SPPersistedObject)application).Name == null) ? "<null>" : ((SPPersistedObject)application).Name);
	}

	internal static SPPersistedTypeDescription GetTypeDescription()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new SPPersistedTypeDescription(StringResourceManager.GetString("StateServiceApplicationProxyName"), StringResourceManager.GetString("StateServiceApplicationProxyDescription"));
	}

	internal static StateServiceApplicationProxy GetDefaultProxy()
	{
		SPServiceContext current = SPServiceContext.Current;
		StateServiceApplicationProxy stateServiceApplicationProxy = null;
		if (current != (SPServiceContext)null)
		{
			stateServiceApplicationProxy = current.GetDefaultProxy(typeof(StateServiceApplicationProxy)) as StateServiceApplicationProxy;
		}
		if ((SPPersistedObject)(object)stateServiceApplicationProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(946562873u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "StateServiceApplicationProxy.GetDefaultProxy() called but could not find a proxy to return.");
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(946562931u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, new StackTrace().ToString());
			}
		}
		return stateServiceApplicationProxy;
	}

	internal static IEnumerable<StateServiceApplicationProxy> GetAllProxies()
	{
		SPServiceContext context = SPServiceContext.Current;
		if (context != (SPServiceContext)null)
		{
			foreach (SPServiceApplicationProxy proxy in context.GetProxies(typeof(StateServiceApplicationProxy)))
			{
				yield return (StateServiceApplicationProxy)(object)proxy;
			}
			yield break;
		}
		ULS.SendTraceTag(1651323239u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceApplicationProxy.GetAllProxies() called but no context exists.");
	}

	internal StateServiceProxy GetServiceProxy()
	{
		return (StateServiceProxy)(object)((SPPersistedObject)this).Parent;
	}

	internal StateServiceApplication GetServiceApplication()
	{
		SPPersistedObject val = ((SPPersistedObject)this).Farm.GetObject(_applicationId);
		return val as StateServiceApplication;
	}

	internal StateDatabase GetLoadBalancedDB(string key)
	{
		StateServiceApplication serviceApplication = GetServiceApplication();
		if (!((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null))
		{
			return serviceApplication.GetLoadBalancedDB(key);
		}
		return null;
	}

	internal StateDatabase GetDatabaseForId(Guid dbGuid)
	{
		StateServiceApplication serviceApplication = GetServiceApplication();
		if (!((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null))
		{
			return serviceApplication.GetDatabaseForId(dbGuid);
		}
		return null;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (!(((object)parent.IBackupRestore).GetType() != typeof(StateServiceProxy)))
		{
			SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
			val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString("StateServiceBackupRestoreApplicationProxyType"));
			val.Information.SetParameter("SPDescription", (object)string.Empty);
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
		Guid id = ((SPPersistedObject)StateServiceProxy.GetServiceProxy(SPFarm.Local)).Id;
		StateServiceApplicationProxy stateServiceApplicationProxy = ((SPBackupRestoreInformation)args).Self.IBackupRestore as StateServiceApplicationProxy;
		StateServiceApplicationProxy stateServiceApplicationProxy2 = SPFarm.Local.GetObject(((SPPersistedObject)stateServiceApplicationProxy).Id) as StateServiceApplicationProxy;
		if ((SPPersistedObject)(object)stateServiceApplicationProxy2 == (SPPersistedObject)null)
		{
			stateServiceApplicationProxy2 = SPFarm.Local.GetObject(((SPPersistedObject)stateServiceApplicationProxy).Name, id, typeof(StateServiceApplicationProxy)) as StateServiceApplicationProxy;
		}
		if ((SPPersistedObject)(object)stateServiceApplicationProxy2 == (SPPersistedObject)null)
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString("StateServiceBackupRestoreObjectCreated"));
			args.ChangePersistedObjectParentId(id);
			((SPPersistedObject)stateServiceApplicationProxy).Update();
		}
		else if ((int)args.RestoreMethod == 2)
		{
			((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString("StateServiceBackupRestoreObjectExists");
		}
		else
		{
			((SPBackupRestoreInformation)args).Log((SPBackupRestoreLogSeverity)7, StringResourceManager.GetString("StateServiceBackupRestoreObjectOverwrite"));
			args.MergeSPPersistedObjectState((SPPersistedObject)(object)stateServiceApplicationProxy2);
			((SPPersistedObject)stateServiceApplicationProxy2).Update();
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
