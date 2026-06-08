using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class FastCentralAdminFeatureReceiver : SPFeatureReceiver
{
	private const string FastEndUserHelpCollection = "FastCentralAdmin";

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1718907445u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed Fast Central Admin Help Collection Feature");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1718907446u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Uninstalled Fast Central Admin Help Collection Feature");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPSite val = null;
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (properties.Feature != null)
			{
				object parent = properties.Feature.Parent;
				val = (SPSite)((parent is SPSite) ? parent : null);
				if (val != null)
				{
					SPSiteExtension.ActivateHelpCollection(val, "FastCentralAdmin");
				}
				else
				{
					ULS.SendTraceTag(1718907447u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating Fast Central Admin Help Collection failed - site is null");
				}
			}
			else
			{
				ULS.SendTraceTag(1718907448u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating Fast Central Admin Help Collection failed - properties.feature is null");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718907449u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "FAST Central Admin CAB activation failed. site:{0}. Exception:{1}", new object[2]
			{
				(val == null) ? "null" : "<PII site.Url>",
				ex.GetType()
			}));
		}
		ULS.SendTraceTag(1718907696u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Fast Central Admin Help Collection Feature");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		SPSite val = null;
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (properties.Feature != null)
			{
				object parent = properties.Feature.Parent;
				val = (SPSite)((parent is SPSite) ? parent : null);
				if (val != null)
				{
					SPSiteExtension.DeactivateHelpCollection(val, "FastCentralAdmin");
				}
				else
				{
					ULS.SendTraceTag(1718907697u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivating Fast Central Admin Help Collection failed - site is null");
				}
			}
			else
			{
				ULS.SendTraceTag(1718907698u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivating Fast Central Admin Help Collection failed - properties.feature is null");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718907699u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "FAST Central Admin CAB deactivation failed. site:{0}. Exception:{1}", new object[2]
			{
				(val == null) ? "null" : "<PII site.Url>",
				ex.GetType()
			}));
		}
		ULS.SendTraceTag(1718907700u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivated Fast Central Admin Help Collection Feature");
	}
}
