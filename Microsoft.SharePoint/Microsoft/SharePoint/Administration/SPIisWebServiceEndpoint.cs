using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B42 RID: 2882
	[Guid("B32BD402-DDF1-4332-861E-89E1B9005B06")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPIisWebServiceEndpoint : SPPersistedObject, IServiceEndpoint, IBackupRestore
	{
		// Token: 0x06007B58 RID: 31576 RVA: 0x0038B53D File Offset: 0x0038973D
		public SPIisWebServiceEndpoint()
		{
		}

		// Token: 0x06007B59 RID: 31577 RVA: 0x0038B548 File Offset: 0x00389748
		internal SPIisWebServiceEndpoint(string name, SPIisWebServiceApplication serviceApplication, string bindingName, string relativeAddress)
			: base(name, serviceApplication)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (null == serviceApplication)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			if (string.IsNullOrEmpty(bindingName))
			{
				throw new ArgumentNullException("bindingName");
			}
			if (!string.IsNullOrEmpty(relativeAddress) && ('/' == relativeAddress[0] || relativeAddress.Contains(Uri.SchemeDelimiter)))
			{
				throw new ArgumentOutOfRangeException("relativeAddress");
			}
			this.m_BindingName = bindingName;
			this.m_RelativeAddress = relativeAddress;
		}

		// Token: 0x170023E2 RID: 9186
		// (get) Token: 0x06007B5A RID: 31578 RVA: 0x0038B5CF File Offset: 0x003897CF
		public Uri Uri
		{
			get
			{
				return new SPLoadBalancedUri(this.IisWebServiceApplication, this.Name);
			}
		}

		// Token: 0x170023E3 RID: 9187
		// (get) Token: 0x06007B5B RID: 31579 RVA: 0x0038B5E7 File Offset: 0x003897E7
		private SPIisWebServiceApplication IisWebServiceApplication
		{
			get
			{
				return base.Parent as SPIisWebServiceApplication;
			}
		}

		// Token: 0x170023E4 RID: 9188
		// (get) Token: 0x06007B5C RID: 31580 RVA: 0x0038B5F4 File Offset: 0x003897F4
		internal SPIisBinding Binding
		{
			get
			{
				return this.ServiceSettings.Bindings[this.m_BindingName];
			}
		}

		// Token: 0x170023E5 RID: 9189
		// (get) Token: 0x06007B5D RID: 31581 RVA: 0x0038B60C File Offset: 0x0038980C
		private string Path
		{
			get
			{
				if (this.m_FullPath == null)
				{
					this.m_FullPath = this.MakeEndpointPath();
				}
				return this.m_FullPath;
			}
		}

		// Token: 0x170023E6 RID: 9190
		// (get) Token: 0x06007B5E RID: 31582 RVA: 0x0038B628 File Offset: 0x00389828
		private SPIisWebServiceSettings ServiceSettings
		{
			get
			{
				return this.IisWebServiceApplication.ServiceSettings;
			}
		}

		// Token: 0x170023E7 RID: 9191
		// (get) Token: 0x06007B5F RID: 31583 RVA: 0x0038B86C File Offset: 0x00389A6C
		public IEnumerable<Uri> ListenUris
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_HostName))
				{
					yield return this.GetEndpointUri(this.m_HostName);
				}
				else
				{
					foreach (SPServiceInstance spserviceInstance in this.IisWebServiceApplication.ServiceInstances)
					{
						SPIisWebServiceInstance iisWebServiceInstance = (SPIisWebServiceInstance)spserviceInstance;
						if (null != iisWebServiceInstance && iisWebServiceInstance.Status == SPObjectStatus.Online && null != iisWebServiceInstance.Server)
						{
							yield return this.GetEndpointUri(iisWebServiceInstance.Server.Address);
						}
					}
				}
				yield break;
			}
		}

		// Token: 0x170023E8 RID: 9192
		// (get) Token: 0x06007B60 RID: 31584 RVA: 0x0038B889 File Offset: 0x00389A89
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SSVCBRServiceEndpointTitle", new object[0]);
			}
		}

		// Token: 0x06007B61 RID: 31585 RVA: 0x0038B89B File Offset: 0x00389A9B
		public void SetHostName(string hostName)
		{
			this.m_HostName = hostName;
		}

		// Token: 0x06007B62 RID: 31586 RVA: 0x0038B8A4 File Offset: 0x00389AA4
		public void ResetHostName()
		{
			this.m_HostName = null;
		}

		// Token: 0x06007B63 RID: 31587 RVA: 0x0038B8B0 File Offset: 0x00389AB0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This method is obsolete.")]
		public Uri GetEndpointUri(SPIisWebServiceInstance serviceInstance)
		{
			if (null == serviceInstance)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			SPServer server = serviceInstance.Server;
			if (null == server)
			{
				return null;
			}
			return this.GetEndpointUri(server.Address);
		}

		// Token: 0x06007B64 RID: 31588 RVA: 0x0038B8F0 File Offset: 0x00389AF0
		private Uri GetEndpointUri(string hostname)
		{
			if (string.IsNullOrEmpty(hostname))
			{
				throw new ArgumentNullException("hostname");
			}
			SPIisBinding binding = this.Binding;
			if (binding == null)
			{
				throw new SPException("Invalid endpoint binding.");
			}
			return binding.GetEndpointUri(hostname, this.Path);
		}

		// Token: 0x06007B65 RID: 31589 RVA: 0x0038B934 File Offset: 0x00389B34
		private string MakeEndpointPath()
		{
			string iisApplicationName = this.IisWebServiceApplication.IisApplicationName;
			string internalServicePath = this.IisWebServiceApplication.InternalServicePath;
			string relativeAddress = this.m_RelativeAddress;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('/');
			stringBuilder.Append(iisApplicationName);
			if (string.IsNullOrEmpty(internalServicePath))
			{
				if (!string.IsNullOrEmpty(relativeAddress))
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidEndpointAddress", new object[0]));
				}
				stringBuilder.Append('/');
			}
			else
			{
				if ('/' != internalServicePath[0])
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(internalServicePath);
				if (!string.IsNullOrEmpty(relativeAddress))
				{
					if ("/" == internalServicePath)
					{
						throw new InvalidOperationException(SPResource.GetString("InvalidEndpointAddress", new object[0]));
					}
					if (!internalServicePath.EndsWith("/", StringComparison.Ordinal))
					{
						stringBuilder.Append('/');
					}
					stringBuilder.Append(relativeAddress);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170023E9 RID: 9193
		// (get) Token: 0x06007B66 RID: 31590 RVA: 0x0038BA14 File Offset: 0x00389C14
		// (set) Token: 0x06007B67 RID: 31591 RVA: 0x0038BA17 File Offset: 0x00389C17
		bool IBackupRestore.CanSelectForBackup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170023EA RID: 9194
		// (get) Token: 0x06007B68 RID: 31592 RVA: 0x0038BA19 File Offset: 0x00389C19
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x170023EB RID: 9195
		// (get) Token: 0x06007B69 RID: 31593 RVA: 0x0038BA1D File Offset: 0x00389C1D
		// (set) Token: 0x06007B6A RID: 31594 RVA: 0x0038BA20 File Offset: 0x00389C20
		bool IBackupRestore.CanSelectForRestore
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170023EC RID: 9196
		// (get) Token: 0x06007B6B RID: 31595 RVA: 0x0038BA22 File Offset: 0x00389C22
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007B6C RID: 31596 RVA: 0x0038BA25 File Offset: 0x00389C25
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06007B6D RID: 31597 RVA: 0x0038BA36 File Offset: 0x00389C36
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06007B6E RID: 31598 RVA: 0x0038BA47 File Offset: 0x00389C47
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06007B6F RID: 31599 RVA: 0x0038BA58 File Offset: 0x00389C58
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06007B70 RID: 31600 RVA: 0x0038BA6C File Offset: 0x00389C6C
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("SSVCBRServiceEndpointTitle", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("SSVCBRServiceEndpointDescription", new object[0]));
			spbackupRestoreObject.Information.ObjectGroup = SPResource.GetString("SSVCBREndpointObjectGroupName", new object[0]);
		}

		// Token: 0x06007B71 RID: 31601 RVA: 0x0038BAEA File Offset: 0x00389CEA
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x06007B72 RID: 31602 RVA: 0x0038BAFC File Offset: 0x00389CFC
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			string text = SPServiceBackupRestoreUtilities.RetrieveDefaultEndpointName(info.Parent.Information);
			if (string.Equals(text, this.Name, StringComparison.Ordinal))
			{
				info.Parent.Information.SetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceEndpoint.DefaultEndPointIdKey", base.Id);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDefaultServiceEndpoint", new object[0]));
			}
			else
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRNonDefaultServiceEndpoint", new object[0]));
			}
			return true;
		}

		// Token: 0x06007B73 RID: 31603 RVA: 0x0038BB88 File Offset: 0x00389D88
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x04004595 RID: 17813
		[Persisted]
		private string m_BindingName;

		// Token: 0x04004596 RID: 17814
		[Persisted]
		private string m_RelativeAddress;

		// Token: 0x04004597 RID: 17815
		[Persisted]
		private string m_HostName;

		// Token: 0x04004598 RID: 17816
		private string m_FullPath;
	}
}
