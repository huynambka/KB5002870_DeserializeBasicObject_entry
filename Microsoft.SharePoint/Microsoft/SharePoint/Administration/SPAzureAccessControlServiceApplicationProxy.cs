using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A0 RID: 928
	[Guid("6F193ADC-433E-4d89-B4A9-CA98479C2740")]
	internal sealed class SPAzureAccessControlServiceApplicationProxy : SPServiceApplicationProxy, ISecurityTokenServiceDiscoveryProvider, IBackupRestore
	{
		// Token: 0x06002CB1 RID: 11441 RVA: 0x001F0AA2 File Offset: 0x001EECA2
		public SPAzureAccessControlServiceApplicationProxy()
		{
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x001F0AAC File Offset: 0x001EECAC
		internal SPAzureAccessControlServiceApplicationProxy(string name, SPAzureAccessControlServiceProxy serviceProxy, Uri metadataEndpointUri, SPSecurityTokenServiceMetadataDocument metadataDocument)
			: base(name, serviceProxy)
		{
			if (null == metadataEndpointUri)
			{
				throw new ArgumentNullException("metadataEndpointUri");
			}
			if (metadataDocument == null)
			{
				throw new ArgumentNullException("metadataDocument");
			}
			this.m_DiscoveryConfiguration = new SPAzureAccessControlServiceDiscoveryConfiguration();
			this.m_MetadataEndpointUri = metadataEndpointUri;
			this.SetDiscoveryConfiguration(metadataDocument);
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x001F0AFE File Offset: 0x001EECFE
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "AzureAccessControlServiceApplicationProxyTypeName", new object[0]);
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x001F0B15 File Offset: 0x001EED15
		public SPAzureAccessControlServiceDiscoveryConfiguration DiscoveryConfiguration
		{
			get
			{
				return this.m_DiscoveryConfiguration;
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x001F0B1D File Offset: 0x001EED1D
		public Uri MetadataEndpointUri
		{
			get
			{
				return this.m_MetadataEndpointUri;
			}
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x001F0B28 File Offset: 0x001EED28
		private void SetDiscoveryConfiguration(SPSecurityTokenServiceMetadataDocument metadataDocument)
		{
			if (metadataDocument == null)
			{
				throw new ArgumentNullException("metadataDocument");
			}
			if (string.IsNullOrWhiteSpace(metadataDocument.ServiceName))
			{
				this.m_DiscoveryConfiguration.SecurityTokenServiceName = this.ParseServiceNameFromIssuer(metadataDocument.Issuer);
			}
			else
			{
				this.m_DiscoveryConfiguration.SecurityTokenServiceName = metadataDocument.ServiceName;
			}
			foreach (SPSecurityTokenServiceMetadataEndpoint spsecurityTokenServiceMetadataEndpoint in metadataDocument.Endpoints)
			{
				string protocol;
				if ((protocol = spsecurityTokenServiceMetadataEndpoint.Protocol) != null)
				{
					if (!(protocol == "OAuth2-18-S2S"))
					{
						if (!(protocol == "DelegationService1.0"))
						{
							if (!(protocol == "OAuth2"))
							{
								if (!(protocol == "DelegationManagement1.0"))
								{
									if (protocol == "DelegationIssuance1.0")
									{
										this.m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri = new Uri(spsecurityTokenServiceMetadataEndpoint.Location);
									}
								}
								else
								{
									this.m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri = new Uri(spsecurityTokenServiceMetadataEndpoint.Location);
								}
							}
							else
							{
								this.m_DiscoveryConfiguration.OAuthS2SEndpointUri = new Uri(spsecurityTokenServiceMetadataEndpoint.Location);
							}
						}
						else
						{
							Uri uri = new Uri(spsecurityTokenServiceMetadataEndpoint.Location);
							this.m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri = uri;
							this.m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri = uri;
						}
					}
					else
					{
						this.m_DiscoveryConfiguration.OAuthS2SEndpointUri = new Uri(spsecurityTokenServiceMetadataEndpoint.Location);
					}
				}
			}
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x001F0C98 File Offset: 0x001EEE98
		private string ParseServiceNameFromIssuer(string issuer)
		{
			if (string.IsNullOrWhiteSpace(issuer))
			{
				ULS.SendTraceTag(2482816U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "Metadata document issuer is null or empty");
				throw new ArgumentException(null, "issuer");
			}
			string applicationIdentifier;
			try
			{
				SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, issuer);
				if (string.IsNullOrWhiteSpace(spapplicationPrincipalName.ApplicationIdentifier))
				{
					ULS.SendTraceTag(2482817U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "Metadata document issuer is not in the correct format. '{0}'", new object[] { issuer });
					throw new ArgumentException(null, "issuer");
				}
				ULS.SendTraceTag(2482818U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "ServiceName parsed from metadata document: '{0}'", new object[] { spapplicationPrincipalName.ApplicationIdentifier });
				applicationIdentifier = spapplicationPrincipalName.ApplicationIdentifier;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2482819U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "Metadata document issuer is not in the correct format. '{0}'. Exception: {1}", new object[] { issuer, ex });
				throw;
			}
			return applicationIdentifier;
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x001F0D84 File Offset: 0x001EEF84
		SPSecurityTokenServiceConnectionInformation ISecurityTokenServiceDiscoveryProvider.DiscoverSecurityTokenService(string homeRealm)
		{
			if (string.IsNullOrEmpty(homeRealm))
			{
				ULS.SendTraceTag(21516362U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "The homeRealm is null or empty.");
				throw new ArgumentNullException("homeRealm");
			}
			ULS.SendTraceTag(840152U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Getting security token service endpoint. HomeRealm: '{0}'.", new object[] { homeRealm });
			return new SPSecurityTokenServiceConnectionInformation(homeRealm, this.DiscoveryConfiguration);
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x001F0DE8 File Offset: 0x001EEFE8
		// (set) Token: 0x06002CBA RID: 11450 RVA: 0x001F0DEB File Offset: 0x001EEFEB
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

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x001F0DED File Offset: 0x001EEFED
		// (set) Token: 0x06002CBC RID: 11452 RVA: 0x001F0DF0 File Offset: 0x001EEFF0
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

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x001F0DF2 File Offset: 0x001EEFF2
		bool IBackupRestore.CanRenameOnRestore
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06002CBE RID: 11454 RVA: 0x001F0DF5 File Offset: 0x001EEFF5
		ulong IBackupRestore.DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x001F0DF9 File Offset: 0x001EEFF9
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x001F0DFC File Offset: 0x001EEFFC
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
		{
			return true;
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x001F0DFF File Offset: 0x001EEFFF
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
		{
			return true;
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x001F0E02 File Offset: 0x001EF002
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
		{
			return true;
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x001F0E08 File Offset: 0x001EF008
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parentObject)
		{
			if (parentObject == null)
			{
				throw new ArgumentNullException("parentObject");
			}
			SPBackupRestoreObject spbackupRestoreObject = parentObject.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString(CultureInfo.CurrentCulture, "SSVCBRApplicationAndProxyDescription", new object[] { this.TypeName }));
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x001F0E5C File Offset: 0x001EF05C
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
		{
			SPAzureAccessControlServiceProxy value = SPFarm.LocalOrThrow.ServiceProxies.GetValue<SPAzureAccessControlServiceProxy>();
			if (null == value)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "SSVCBRObjectParentNotFound", new object[0]));
			}
			return true;
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x001F0EA0 File Offset: 0x001EF0A0
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
		{
			SPAzureAccessControlServiceProxy value = SPFarm.LocalOrThrow.ServiceProxies.GetValue<SPAzureAccessControlServiceProxy>();
			if (null == value)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "SSVCBRObjectParentNotFound", new object[0]));
			}
			if (SPRestoreMethodType.New == info.RestoreMethod)
			{
				info.Rename();
				string name = info.Self.IBackupRestore.Name;
				foreach (SPServiceApplicationProxy spserviceApplicationProxy in value.ApplicationProxies)
				{
					if (string.Equals(spserviceApplicationProxy.Name, name, StringComparison.Ordinal))
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "NewRestoreCannotOverwrite", new object[0]));
					}
				}
			}
			info.ChangePersistedObjectParentId(value.Id);
			this.Update(true);
			return true;
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x001F0F78 File Offset: 0x001EF178
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
		{
			this.Provision();
			return true;
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x001F0F84 File Offset: 0x001EF184
		internal static SPAzureAccessControlServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				ULS.SendTraceTag(21516363U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "The serviceContext is null.");
				throw new ArgumentNullException("serviceContext");
			}
			ULS.SendTraceTag(21516364U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Getting ACS application proxy.");
			return serviceContext.GetDefaultProxy(typeof(SPAzureAccessControlServiceApplicationProxy)) as SPAzureAccessControlServiceApplicationProxy;
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x001F0FE8 File Offset: 0x001EF1E8
		internal static ISecurityTokenServiceDiscoveryProvider GetDiscoveryProvider(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				ULS.SendTraceTag(21516365U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "The serviceContext is null.");
				throw new ArgumentNullException("serviceContext");
			}
			ULS.SendTraceTag(21516366U, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Getting ACS discovery proxy.");
			return SPAzureAccessControlServiceApplicationProxy.GetServiceApplicationProxy(serviceContext);
		}

		// Token: 0x04002090 RID: 8336
		[Persisted]
		private Uri m_MetadataEndpointUri;

		// Token: 0x04002091 RID: 8337
		[Persisted]
		private SPAzureAccessControlServiceDiscoveryConfiguration m_DiscoveryConfiguration;
	}
}
