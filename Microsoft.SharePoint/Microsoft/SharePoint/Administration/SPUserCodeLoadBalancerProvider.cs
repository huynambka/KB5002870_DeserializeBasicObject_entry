using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F93 RID: 8083
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPUserCodeLoadBalancerProvider : SPUserCodeProvider, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x06013EFC RID: 81660 RVA: 0x007B7A1D File Offset: 0x007B5C1D
		public SPUserCodeLoadBalancerProvider()
		{
		}

		// Token: 0x06013EFD RID: 81661 RVA: 0x007B7A25 File Offset: 0x007B5C25
		public SPUserCodeLoadBalancerProvider(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x06013EFE RID: 81662 RVA: 0x007B7A2F File Offset: 0x007B5C2F
		public virtual SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06013EFF RID: 81663 RVA: 0x007B7A36 File Offset: 0x007B5C36
		public virtual SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06013F00 RID: 81664 RVA: 0x007B7A40 File Offset: 0x007B5C40
		public override bool OnRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908845U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			base.OnRestore(sender, info);
			SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
			if (service != null)
			{
				SPUserCodeLoadBalancerProvider loadBalancer = service.LoadBalancer;
				if (null == loadBalancer)
				{
					info.ChangePersistedObjectParentId(service.Id);
					this.Update();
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

		// Token: 0x06013F01 RID: 81665 RVA: 0x007B7AC9 File Offset: 0x007B5CC9
		protected override void OnAddBackupObjects(SPBackupRestoreObject self)
		{
			Verify.ArgumentNotNullTag(1717908846U, ULSCat.msoulscat_WSS_UserCode, self, "self");
			self.AddSPPersistedChildren();
		}

		// Token: 0x1700603B RID: 24635
		// (get) Token: 0x06013F02 RID: 81666 RVA: 0x007B7AE6 File Offset: 0x007B5CE6
		protected override bool CanSelectForBackupRestore
		{
			get
			{
				return false;
			}
		}
	}
}
