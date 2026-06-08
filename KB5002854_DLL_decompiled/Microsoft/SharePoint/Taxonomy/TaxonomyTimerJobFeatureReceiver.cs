using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaxonomyTimerJobFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(964324920u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "TaxonomyTimerJobs Feature activation stared.");
		try
		{
			if (properties == null || properties.Feature == null)
			{
				return;
			}
			object parent = properties.Feature.Parent;
			SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				if (val is SPAdministrationWebApplication)
				{
					ULS.SendTraceTag(964324921u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Ommitting registration of Taxonomy timer jobs because this is an administration web application");
				}
				else
				{
					TaxonomyField.CheckAndRegisterTimerJob(val);
				}
				ULS.SendTraceTag(964324961u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "TaxonomyTimerJobs Feature activation completed successfully.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(964324962u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TaxonomyTimerJobs Feature activation failed. Exception: {0}.", ex.ToString());
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val != null)
		{
			SubscriberUtility.RemoveLogList(val.RootWeb);
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
