using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "TenantAppInstance", ServerTypeId = "{729F09B7-A266-4D40-8689-0A1490156244}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
internal sealed class SPTenantAppInstance
{
	private delegate void FetchTenantAppInstanceCallback(SPWeb web, SPAppInstance instance);

	private SPAppMetadataDetail m_appDetails;

	private bool m_fetechAppDetails;

	private SPAppManifest m_appManifest;

	private SPAppInstance m_appInstance;

	[ClientCallableProperty(SetProperty = false)]
	internal Guid Id { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Guid WebId { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Guid SiteId { get; private set; }

	internal string CanonicalId => SPObjectFactory.GetTenantAppInstanceCanonicalId(Id, WebId, SiteId);

	internal SPTenantAppInstance(Guid id, Guid webId, Guid siteId)
	{
		Id = id;
		WebId = webId;
		SiteId = siteId;
	}

	internal SPAppManifest GetAppManifest(SPWeb web)
	{
		EnsureUserHasPermissions(web);
		if (m_appManifest != null)
		{
			return m_appManifest;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			FetchTenantAppInstance(web, delegate(SPWeb corpCatalogWeb, SPAppInstance appInstance)
			{
				if (appInstance.App != null)
				{
					m_appManifest = appInstance.App.GetAppManifest(corpCatalogWeb);
				}
			});
		});
		return m_appManifest;
	}

	internal SPAppMetadataDetail GetAppDetails(SPWeb web)
	{
		EnsureUserHasPermissions(web);
		if (m_fetechAppDetails)
		{
			return m_appDetails;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			FetchTenantAppInstance(web, delegate(SPWeb corpCatalogWeb, SPAppInstance appInstance)
			{
				m_appDetails = appInstance.GetAppDetails(corpCatalogWeb);
				m_fetechAppDetails = true;
			});
		});
		return m_appDetails;
	}

	private void FetchTenantAppInstance(SPWeb web, FetchTenantAppInstanceCallback callback)
	{
		SPCorporateCatalogUtils sPCorporateCatalogUtils = new SPCorporateCatalogUtils();
		using SPSite sPSite = sPCorporateCatalogUtils.GetTenantCorporateCatalogSite(web);
		if (sPSite == null)
		{
			ULS.SendTraceTag(6411595u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No corporate catalog for web id: {0}.", web.ID);
			return;
		}
		SPWeb rootWeb = sPSite.RootWeb;
		if (m_appInstance == null)
		{
			m_appInstance = SPAppCatalog.GetAppInstance(rootWeb, Id);
		}
		if (m_appInstance == null)
		{
			ULS.SendTraceTag(6411596u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No appInstance {0} installed on web id: {1}.", Id, web.ID);
		}
		else
		{
			callback(rootWeb, m_appInstance);
		}
	}

	private void EnsureUserHasPermissions(SPWeb web)
	{
		if (!SPAppAdministrationSecurityContext.UserHasTenantAppAccess(web))
		{
			ULS.SendTraceTag(6411594u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "User has no permission to access tenant apps of the site with id: {0}.", web.ID);
			throw new UnauthorizedAccessException();
		}
	}
}
