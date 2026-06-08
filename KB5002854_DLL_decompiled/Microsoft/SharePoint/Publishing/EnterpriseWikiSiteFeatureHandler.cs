using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class EnterpriseWikiSiteFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		CommonUtilities.ConfirmNotNull(val, "site");
		if (val.Features[FeatureIds.EnterpriseWikiSecondPhase] != null)
		{
			return;
		}
		try
		{
			val.Features.Add(FeatureIds.EnterpriseWikiSecondPhase);
			ULS.SendTraceTag(4310102u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site Second Phase feature is activated for {0}.", val.Url);
		}
		catch (Exception ex)
		{
			if (ex is InvalidOperationException)
			{
				ULS.SendTraceTag(4310103u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site Second Phase feature was not installed in the farm for {0}. Exception: {1}", val.Url, ex);
			}
			else
			{
				ULS.SendTraceTag(4310104u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site feature could not activate the Second Phase feature for site {0}. Exception: {1}", val.Url, ex);
			}
			if (val.IsSiteMaster)
			{
				throw;
			}
			EnterpriseWikiSecondPhaseSiteFeatureHandler.ProvisionEnterpriseWikiFieldAndTermSet(properties);
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1680894828u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site feature is deactivated.");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1680894829u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site feature is installed.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1680894830u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Site feature is uninstalled.");
	}
}
