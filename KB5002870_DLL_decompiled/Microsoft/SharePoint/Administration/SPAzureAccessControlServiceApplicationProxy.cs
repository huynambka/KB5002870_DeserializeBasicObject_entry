using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("6F193ADC-433E-4d89-B4A9-CA98479C2740")]
internal sealed class SPAzureAccessControlServiceApplicationProxy : SPServiceApplicationProxy, ISecurityTokenServiceDiscoveryProvider, IBackupRestore
{
	[Persisted]
	private Uri m_MetadataEndpointUri;

	[Persisted]
	private SPAzureAccessControlServiceDiscoveryConfiguration m_DiscoveryConfiguration;

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "AzureAccessControlServiceApplicationProxyTypeName");

	public SPAzureAccessControlServiceDiscoveryConfiguration DiscoveryConfiguration => m_DiscoveryConfiguration;

	public Uri MetadataEndpointUri => m_MetadataEndpointUri;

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

	bool IBackupRestore.CanRenameOnRestore => true;

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	public SPAzureAccessControlServiceApplicationProxy()
	{
	}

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
		m_DiscoveryConfiguration = new SPAzureAccessControlServiceDiscoveryConfiguration();
		m_MetadataEndpointUri = metadataEndpointUri;
		SetDiscoveryConfiguration(metadataDocument);
	}

	private void SetDiscoveryConfiguration(SPSecurityTokenServiceMetadataDocument metadataDocument)
	{
		if (metadataDocument == null)
		{
			throw new ArgumentNullException("metadataDocument");
		}
		if (string.IsNullOrWhiteSpace(metadataDocument.ServiceName))
		{
			m_DiscoveryConfiguration.SecurityTokenServiceName = ParseServiceNameFromIssuer(metadataDocument.Issuer);
		}
		else
		{
			m_DiscoveryConfiguration.SecurityTokenServiceName = metadataDocument.ServiceName;
		}
		foreach (SPSecurityTokenServiceMetadataEndpoint endpoint in metadataDocument.Endpoints)
		{
			switch (endpoint.Protocol)
			{
			case "OAuth2-18-S2S":
				m_DiscoveryConfiguration.OAuthS2SEndpointUri = new Uri(endpoint.Location);
				break;
			case "DelegationService1.0":
			{
				Uri uri = new Uri(endpoint.Location);
				m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri = uri;
				m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri = uri;
				break;
			}
			case "OAuth2":
				m_DiscoveryConfiguration.OAuthS2SEndpointUri = new Uri(endpoint.Location);
				break;
			case "DelegationManagement1.0":
				m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri = new Uri(endpoint.Location);
				break;
			case "DelegationIssuance1.0":
				m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri = new Uri(endpoint.Location);
				break;
			}
		}
	}

	private string ParseServiceNameFromIssuer(string issuer)
	{
		if (string.IsNullOrWhiteSpace(issuer))
		{
			ULS.SendTraceTag(2482816u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "Metadata document issuer is null or empty");
			throw new ArgumentException(null, "issuer");
		}
		try
		{
			SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, issuer);
			if (string.IsNullOrWhiteSpace(sPApplicationPrincipalName.ApplicationIdentifier))
			{
				ULS.SendTraceTag(2482817u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "Metadata document issuer is not in the correct format. '{0}'", issuer);
				throw new ArgumentException(null, "issuer");
			}
			ULS.SendTraceTag(2482818u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "ServiceName parsed from metadata document: '{0}'", sPApplicationPrincipalName.ApplicationIdentifier);
			return sPApplicationPrincipalName.ApplicationIdentifier;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2482819u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "Metadata document issuer is not in the correct format. '{0}'. Exception: {1}", issuer, ex);
			throw;
		}
	}

	SPSecurityTokenServiceConnectionInformation ISecurityTokenServiceDiscoveryProvider.DiscoverSecurityTokenService(string homeRealm)
	{
		if (string.IsNullOrEmpty(homeRealm))
		{
			ULS.SendTraceTag(21516362u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "The homeRealm is null or empty.");
			throw new ArgumentNullException("homeRealm");
		}
		ULS.SendTraceTag(840152u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Getting security token service endpoint. HomeRealm: '{0}'.", homeRealm);
		return new SPSecurityTokenServiceConnectionInformation(homeRealm, DiscoveryConfiguration);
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
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		return true;
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parentObject)
	{
		if (parentObject == null)
		{
			throw new ArgumentNullException("parentObject");
		}
		SPBackupRestoreObject sPBackupRestoreObject = parentObject.AddChild(this);
		sPBackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString(CultureInfo.CurrentCulture, "SSVCBRApplicationAndProxyDescription", TypeName));
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		SPAzureAccessControlServiceProxy value = SPFarm.LocalOrThrow.ServiceProxies.GetValue<SPAzureAccessControlServiceProxy>();
		if (null == value)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "SSVCBRObjectParentNotFound"));
		}
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		SPAzureAccessControlServiceProxy value = SPFarm.LocalOrThrow.ServiceProxies.GetValue<SPAzureAccessControlServiceProxy>();
		if (null == value)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "SSVCBRObjectParentNotFound"));
		}
		if (SPRestoreMethodType.New == info.RestoreMethod)
		{
			info.Rename();
			string name = info.Self.IBackupRestore.Name;
			foreach (SPServiceApplicationProxy applicationProxy in value.ApplicationProxies)
			{
				if (string.Equals(applicationProxy.Name, name, StringComparison.Ordinal))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "NewRestoreCannotOverwrite"));
				}
			}
		}
		info.ChangePersistedObjectParentId(value.Id);
		Update(ensure: true);
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		Provision();
		return true;
	}

	internal static SPAzureAccessControlServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			ULS.SendTraceTag(21516363u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "The serviceContext is null.");
			throw new ArgumentNullException("serviceContext");
		}
		ULS.SendTraceTag(21516364u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Getting ACS application proxy.");
		return serviceContext.GetDefaultProxy(typeof(SPAzureAccessControlServiceApplicationProxy)) as SPAzureAccessControlServiceApplicationProxy;
	}

	internal static ISecurityTokenServiceDiscoveryProvider GetDiscoveryProvider(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			ULS.SendTraceTag(21516365u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Unexpected, "The serviceContext is null.");
			throw new ArgumentNullException("serviceContext");
		}
		ULS.SendTraceTag(21516366u, ULSCat.msoulscat_WSS_AzureAccessControl, ULSTraceLevel.Verbose, "Getting ACS discovery proxy.");
		return GetServiceApplicationProxy(serviceContext);
	}
}
