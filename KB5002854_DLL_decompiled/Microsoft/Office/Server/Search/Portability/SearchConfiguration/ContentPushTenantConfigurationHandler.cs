using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

internal sealed class ContentPushTenantConfigurationHandler : ISearchConfigurationHandler
{
	private ISearchConfigurationPortabilityContext SearchConfigurationPortabilityContext { get; set; }

	public ContentPushTenantConfigurationHandler(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		SearchConfigurationPortabilityContext = searchConfigurationPortabilityContext;
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		HybridOnboardingInformation hybridOnboardingInformation = null;
		try
		{
			hybridOnboardingInformation = SearchConfigurationPortabilityContext.SearchAdminServiceApplication.GetHybridOnboardingInformation(configurationOwner.SPSiteSubscriptionId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24381584u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ContentPushTenantConfigurationHandler: Export tenant {0}: {1}", configurationOwner.SPSiteSubscriptionId, ex.Message);
		}
		if (hybridOnboardingInformation == null)
		{
			return new ContentPushTenantConfiguration(Guid.Empty, Guid.Empty, string.Empty, string.Empty, string.Empty, string.Empty, (HybridFeaturesFlags)0);
		}
		return new ContentPushTenantConfiguration(new Guid(hybridOnboardingInformation.Realm), hybridOnboardingInformation.SpSiteSubscription, hybridOnboardingInformation.CertificateThumbprint, hybridOnboardingInformation.Urn, hybridOnboardingInformation.AdOu, hybridOnboardingInformation.PortalUrl, hybridOnboardingInformation.HybridFeatures);
	}

	public Type GetConfigurationType()
	{
		return typeof(ContentPushTenantConfiguration);
	}
}
