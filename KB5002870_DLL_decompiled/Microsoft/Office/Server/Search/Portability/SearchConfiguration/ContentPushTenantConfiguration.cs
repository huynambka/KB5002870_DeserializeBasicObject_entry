using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Portability.SearchConfiguration;

[DataContract]
internal sealed class ContentPushTenantConfiguration : ISearchConfiguration
{
	private static Guid TWSImportHybridSettingsIgnoreEmptyPropertiesKillSwitch = new Guid("9D3246A0-C03B-413A-8009-0ECE50870CB8");

	[DataMember]
	internal Guid PushTenantId { get; set; }

	[DataMember]
	internal Guid IndexPartitionId { get; set; }

	[DataMember]
	internal string CurrentCertificateThumbprint { get; set; }

	[DataMember]
	internal string Urn { get; set; }

	[DataMember]
	internal string AdOU { get; set; }

	[DataMember]
	internal string PortalUrl { get; set; }

	[DataMember]
	internal HybridFeaturesFlags HybridFeatures { get; set; }

	public ContentPushTenantConfiguration(Guid pushTenantId, Guid indexPartitionId, string currentCertificateThumbprint, string urn, string adou, string portalUrl, HybridFeaturesFlags hybridFeatures)
	{
		PushTenantId = pushTenantId;
		IndexPartitionId = indexPartitionId;
		CurrentCertificateThumbprint = currentCertificateThumbprint;
		Urn = urn;
		AdOU = adou;
		PortalUrl = portalUrl;
		HybridFeatures = HybridFeatures;
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		return PushTenantId.GetHashCode();
	}

	public void Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		bool flag = SPKillSwitch.IsActivated(TWSImportHybridSettingsIgnoreEmptyPropertiesKillSwitch, "2018-01-26", "TWSImportHybridSettingsIgnoreEmptyPropertiesKillSwitch");
		if (PushTenantId != Guid.Empty && IndexPartitionId != Guid.Empty && ((!string.IsNullOrEmpty(CurrentCertificateThumbprint) && !string.IsNullOrEmpty(Urn)) || !flag) && !string.IsNullOrEmpty(AdOU) && !string.IsNullOrEmpty(PortalUrl))
		{
			try
			{
				HybridOnboardingInformation hybridOnboardingInformation = new HybridOnboardingInformation();
				hybridOnboardingInformation.Realm = PushTenantId.ToString();
				hybridOnboardingInformation.SpSiteSubscription = IndexPartitionId;
				hybridOnboardingInformation.CertificateThumbprint = CurrentCertificateThumbprint;
				hybridOnboardingInformation.Urn = Urn;
				hybridOnboardingInformation.AdOu = AdOU;
				hybridOnboardingInformation.PortalUrl = PortalUrl;
				hybridOnboardingInformation.HybridFeatures = HybridFeatures;
				searchConfigurationPortabilityContext.SearchAdminServiceApplication.OnboardCloudHybridSearchTenant(hybridOnboardingInformation);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24381583u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ContentPushTenantConfiguration: Import tenant {0}: {1}", PushTenantId, Logs.ExceptionInfo(ex));
				return;
			}
		}
		ULS.SendTraceTag(35201432u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ContentPushTenantConfiguration: Import tenant {0}: Null/empty mandatory properties:{1}{2}{3}{4}", PushTenantId, (PushTenantId == Guid.Empty) ? " PushTenantId" : string.Empty, (IndexPartitionId == Guid.Empty) ? " IndexPartitionId" : string.Empty, string.IsNullOrEmpty(AdOU) ? " AdOU" : string.Empty, string.IsNullOrEmpty(PortalUrl) ? " PortalUrl" : string.Empty);
	}

	public bool IsEquivalentConfiguration(ISearchConfiguration other)
	{
		return PushTenantId == ((ContentPushTenantConfiguration)other).PushTenantId;
	}
}
