using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUserCodeLoadBalancerProvider : SPUserCodeProvider, IBackupRestoreConfiguration, IBackupRestore
{
	protected override bool CanSelectForBackupRestore => false;

	public SPUserCodeLoadBalancerProvider()
	{
	}

	public SPUserCodeLoadBalancerProvider(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public virtual SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
	{
		throw new NotImplementedException();
	}

	public virtual SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
	{
		throw new NotImplementedException();
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908845u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		base.OnRestore(sender, info);
		SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
		if (service != null)
		{
			SPUserCodeLoadBalancerProvider loadBalancer = service.LoadBalancer;
			if (null == loadBalancer)
			{
				info.ChangePersistedObjectParentId(service.Id);
				Update();
				service.LoadBalancer = this;
				service.Update();
			}
			else
			{
				info.MergeSPPersistedObjectState(service.LoadBalancer);
				service.LoadBalancer.Update();
			}
		}
		return true;
	}

	protected override void OnAddBackupObjects(SPBackupRestoreObject self)
	{
		Verify.ArgumentNotNullTag(1717908846u, ULSCat.msoulscat_WSS_UserCode, self, "self");
		self.AddSPPersistedChildren();
	}
}
