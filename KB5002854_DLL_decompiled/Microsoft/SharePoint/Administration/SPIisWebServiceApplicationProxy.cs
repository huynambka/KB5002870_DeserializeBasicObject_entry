using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("791E8997-EF88-43E7-A54A-C8666961F966")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPIisWebServiceApplicationProxy : SPServiceApplicationProxy, IBackupRestore
{
	[Persisted]
	private Uri m_ServiceEndpointUri;

	private IisWebServiceApplicationProxyBackupBehaviorAttribute m_BackupBehaviorAttribute;

	public virtual Uri ServiceEndpointUri => m_ServiceEndpointUri;

	internal IisWebServiceApplicationProxyBackupBehaviorAttribute BackupBehavior
	{
		get
		{
			if (m_BackupBehaviorAttribute == null)
			{
				m_BackupBehaviorAttribute = Attribute.GetCustomAttribute(GetType(), typeof(IisWebServiceApplicationProxyBackupBehaviorAttribute)) as IisWebServiceApplicationProxyBackupBehaviorAttribute;
				if (m_BackupBehaviorAttribute == null)
				{
					m_BackupBehaviorAttribute = new IisWebServiceApplicationProxyBackupBehaviorAttribute(initialFlagValue: false);
				}
				m_BackupBehaviorAttribute.SetServiceApplicationProxy(this);
			}
			return m_BackupBehaviorAttribute;
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return BackupBehavior.CanSelectForBackup;
		}
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired => BackupBehavior.DiskSizeRequired;

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return BackupBehavior.CanSelectForRestore;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanRenameOnRestore => BackupBehavior.CanRenameOnRestore;

	protected SPIisWebServiceApplicationProxy()
	{
	}

	protected SPIisWebServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceEndpointUri)
		: base(name, serviceProxy)
	{
		if (null == serviceEndpointUri)
		{
			throw new ArgumentNullException("serviceEndpointUri");
		}
		m_ServiceEndpointUri = new Uri(serviceEndpointUri.ToString());
	}

	protected virtual bool TryGetApplicationId(out Guid applicationId)
	{
		bool result = false;
		applicationId = Guid.Empty;
		if (null == ServiceEndpointUri)
		{
			ULS.SendTraceTag(6046534u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Service endpoint uri is not configured.");
		}
		else
		{
			SPLoadBalancedUri serviceLoadBalancerUri = null;
			if (!SPLoadBalancedUri.TryCreate(ServiceEndpointUri, out serviceLoadBalancerUri))
			{
				ULS.SendTraceTag(6046535u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The specified service uri is not supported by default LoadBalancer. Uri: '{0}'", ServiceEndpointUri);
			}
			else
			{
				result = true;
				applicationId = serviceLoadBalancerUri.ApplicationId;
			}
		}
		return result;
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return BackupBehavior.OnAbort(sender, info);
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.SetParameter("SPName", Name);
		SPServiceBackupRestoreUtilities.StoreObjectParentInformation(info, base.Parent);
		info.SetParameter("Microsoft.SharePoint.Administration.ServiceEndpointUriKey", m_ServiceEndpointUri.ToString());
		SPServiceBackupRestoreUtilities.BackupRoundRobinLoadBalancers(info, this);
		return BackupBehavior.OnPrepareBackup(sender, info);
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return BackupBehavior.OnBackup(sender, info);
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return BackupBehavior.OnBackupComplete(sender, info);
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (BackupBehavior.SupportsBackupRestore)
		{
			SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
			string text = TypeName;
			if (string.IsNullOrEmpty(text))
			{
				text = GetType().Name;
			}
			sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SSVCBRApplicationAndProxyDescription", text));
			BackupBehavior.AddChildObjects(sPBackupRestoreObject);
		}
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return BackupBehavior.OnPreRestore(sender, info);
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPServiceProxy sPServiceProxy = SPServiceBackupRestoreUtilities.RetrieveApplicationProxyParent(info);
		if (null == sPServiceProxy)
		{
			throw new SPException(SPResource.GetString("SSVCBRObjectParentNotFound"));
		}
		if (SPRestoreMethodType.New == info.RestoreMethod)
		{
			SPServiceBackupRestoreUtilities.RenameApplicationProxy(info, sPServiceProxy);
			m_ServiceEndpointUri = SPServiceBackupRestoreUtilities.RetrieveServiceEndpointUri(info);
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRApplicationProxySuccessfullyRenamed", Name));
		}
		info.ChangePersistedObjectParentId(sPServiceProxy.Id);
		if (!BackupBehavior.OnRestore(sender, info))
		{
			return false;
		}
		Update(ensure: true);
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		m_ServiceEndpointUri = SPServiceBackupRestoreUtilities.RefreshServiceEndpointUri(info, this);
		SPServiceBackupRestoreUtilities.CreateRoundRobinLoadBalancers(info, this);
		if (!BackupBehavior.OnPostRestore(sender, info))
		{
			return false;
		}
		Update();
		Provision();
		return true;
	}
}
