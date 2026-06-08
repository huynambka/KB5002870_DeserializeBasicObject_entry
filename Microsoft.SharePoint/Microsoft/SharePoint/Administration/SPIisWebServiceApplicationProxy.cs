using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B40 RID: 2880
	[Guid("791E8997-EF88-43E7-A54A-C8666961F966")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPIisWebServiceApplicationProxy : SPServiceApplicationProxy, IBackupRestore
	{
		// Token: 0x06007B43 RID: 31555 RVA: 0x0038B198 File Offset: 0x00389398
		protected SPIisWebServiceApplicationProxy()
		{
		}

		// Token: 0x06007B44 RID: 31556 RVA: 0x0038B1A0 File Offset: 0x003893A0
		protected SPIisWebServiceApplicationProxy(string name, SPIisWebServiceProxy serviceProxy, Uri serviceEndpointUri)
			: base(name, serviceProxy)
		{
			if (null == serviceEndpointUri)
			{
				throw new ArgumentNullException("serviceEndpointUri");
			}
			this.m_ServiceEndpointUri = new Uri(serviceEndpointUri.ToString());
		}

		// Token: 0x170023DA RID: 9178
		// (get) Token: 0x06007B45 RID: 31557 RVA: 0x0038B1CF File Offset: 0x003893CF
		public virtual Uri ServiceEndpointUri
		{
			get
			{
				return this.m_ServiceEndpointUri;
			}
		}

		// Token: 0x06007B46 RID: 31558 RVA: 0x0038B1D8 File Offset: 0x003893D8
		protected virtual bool TryGetApplicationId(out Guid applicationId)
		{
			bool flag = false;
			applicationId = Guid.Empty;
			if (null == this.ServiceEndpointUri)
			{
				ULS.SendTraceTag(6046534U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Service endpoint uri is not configured.");
			}
			else
			{
				SPLoadBalancedUri sploadBalancedUri = null;
				if (!SPLoadBalancedUri.TryCreate(this.ServiceEndpointUri, out sploadBalancedUri))
				{
					ULS.SendTraceTag(6046535U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The specified service uri is not supported by default LoadBalancer. Uri: '{0}'", new object[] { this.ServiceEndpointUri });
				}
				else
				{
					flag = true;
					applicationId = sploadBalancedUri.ApplicationId;
				}
			}
			return flag;
		}

		// Token: 0x170023DB RID: 9179
		// (get) Token: 0x06007B47 RID: 31559 RVA: 0x0038B264 File Offset: 0x00389464
		internal IisWebServiceApplicationProxyBackupBehaviorAttribute BackupBehavior
		{
			get
			{
				if (this.m_BackupBehaviorAttribute == null)
				{
					this.m_BackupBehaviorAttribute = Attribute.GetCustomAttribute(base.GetType(), typeof(IisWebServiceApplicationProxyBackupBehaviorAttribute)) as IisWebServiceApplicationProxyBackupBehaviorAttribute;
					if (this.m_BackupBehaviorAttribute == null)
					{
						this.m_BackupBehaviorAttribute = new IisWebServiceApplicationProxyBackupBehaviorAttribute(false);
					}
					this.m_BackupBehaviorAttribute.SetServiceApplicationProxy(this);
				}
				return this.m_BackupBehaviorAttribute;
			}
		}

		// Token: 0x170023DC RID: 9180
		// (get) Token: 0x06007B48 RID: 31560 RVA: 0x0038B2BF File Offset: 0x003894BF
		// (set) Token: 0x06007B49 RID: 31561 RVA: 0x0038B2CC File Offset: 0x003894CC
		bool IBackupRestore.CanSelectForBackup
		{
			get
			{
				return this.BackupBehavior.CanSelectForBackup;
			}
			set
			{
			}
		}

		// Token: 0x170023DD RID: 9181
		// (get) Token: 0x06007B4A RID: 31562 RVA: 0x0038B2CE File Offset: 0x003894CE
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				return this.BackupBehavior.DiskSizeRequired;
			}
		}

		// Token: 0x170023DE RID: 9182
		// (get) Token: 0x06007B4B RID: 31563 RVA: 0x0038B2DB File Offset: 0x003894DB
		// (set) Token: 0x06007B4C RID: 31564 RVA: 0x0038B2E8 File Offset: 0x003894E8
		bool IBackupRestore.CanSelectForRestore
		{
			get
			{
				return this.BackupBehavior.CanSelectForRestore;
			}
			set
			{
			}
		}

		// Token: 0x170023DF RID: 9183
		// (get) Token: 0x06007B4D RID: 31565 RVA: 0x0038B2EA File Offset: 0x003894EA
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return this.BackupBehavior.CanRenameOnRestore;
			}
		}

		// Token: 0x06007B4E RID: 31566 RVA: 0x0038B2F7 File Offset: 0x003894F7
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnAbort(sender, info);
		}

		// Token: 0x06007B4F RID: 31567 RVA: 0x0038B314 File Offset: 0x00389514
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.SetParameter("SPName", this.Name);
			SPServiceBackupRestoreUtilities.StoreObjectParentInformation(info, base.Parent);
			info.SetParameter("Microsoft.SharePoint.Administration.ServiceEndpointUriKey", this.m_ServiceEndpointUri.ToString());
			SPServiceBackupRestoreUtilities.BackupRoundRobinLoadBalancers(info, this);
			return this.BackupBehavior.OnPrepareBackup(sender, info);
		}

		// Token: 0x06007B50 RID: 31568 RVA: 0x0038B376 File Offset: 0x00389576
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnBackup(sender, info);
		}

		// Token: 0x06007B51 RID: 31569 RVA: 0x0038B393 File Offset: 0x00389593
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnBackupComplete(sender, info);
		}

		// Token: 0x06007B52 RID: 31570 RVA: 0x0038B3B0 File Offset: 0x003895B0
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (!this.BackupBehavior.SupportsBackupRestore)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			string text = this.TypeName;
			if (string.IsNullOrEmpty(text))
			{
				text = base.GetType().Name;
			}
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SSVCBRApplicationAndProxyDescription", new object[] { text }));
			this.BackupBehavior.AddChildObjects(spbackupRestoreObject);
		}

		// Token: 0x06007B53 RID: 31571 RVA: 0x0038B42E File Offset: 0x0038962E
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return this.BackupBehavior.OnPreRestore(sender, info);
		}

		// Token: 0x06007B54 RID: 31572 RVA: 0x0038B44C File Offset: 0x0038964C
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPServiceProxy spserviceProxy = SPServiceBackupRestoreUtilities.RetrieveApplicationProxyParent(info);
			if (null == spserviceProxy)
			{
				throw new SPException(SPResource.GetString("SSVCBRObjectParentNotFound", new object[0]));
			}
			if (SPRestoreMethodType.New == info.RestoreMethod)
			{
				SPServiceBackupRestoreUtilities.RenameApplicationProxy(info, spserviceProxy);
				this.m_ServiceEndpointUri = SPServiceBackupRestoreUtilities.RetrieveServiceEndpointUri(info);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRApplicationProxySuccessfullyRenamed", new object[] { this.Name }));
			}
			info.ChangePersistedObjectParentId(spserviceProxy.Id);
			if (!this.BackupBehavior.OnRestore(sender, info))
			{
				return false;
			}
			this.Update(true);
			return true;
		}

		// Token: 0x06007B55 RID: 31573 RVA: 0x0038B4F0 File Offset: 0x003896F0
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_ServiceEndpointUri = SPServiceBackupRestoreUtilities.RefreshServiceEndpointUri(info, this);
			SPServiceBackupRestoreUtilities.CreateRoundRobinLoadBalancers(info, this);
			if (!this.BackupBehavior.OnPostRestore(sender, info))
			{
				return false;
			}
			this.Update();
			this.Provision();
			return true;
		}

		// Token: 0x04004593 RID: 17811
		[Persisted]
		private Uri m_ServiceEndpointUri;

		// Token: 0x04004594 RID: 17812
		private IisWebServiceApplicationProxyBackupBehaviorAttribute m_BackupBehaviorAttribute;
	}
}
