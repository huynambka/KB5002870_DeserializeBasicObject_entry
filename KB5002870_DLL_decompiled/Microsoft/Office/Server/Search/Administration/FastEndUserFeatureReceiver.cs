using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class FastEndUserFeatureReceiver : SPFeatureReceiver
{
	private const string FastEndUserHelpCollection = "FastEndUser";

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1718907701u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed Fast End User Help Collection Feature");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1718907702u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Uninstalled Fast End User Help Collection Feature");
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
					SPSiteExtension.ActivateHelpCollection(val, "FastEndUser");
				}
				else
				{
					ULS.SendTraceTag(1718907703u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating Fast End User Help Collection failed - site is null");
				}
			}
			else
			{
				ULS.SendTraceTag(1718907704u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating Fast End User Help Collection failed - properties.feature is null");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718907705u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "FAST End User CAB activation failed. site:{0}. Exception:{1}", new object[2]
			{
				(val == null) ? "null" : "<PII site.Url>",
				ex.GetType()
			}));
		}
		ULS.SendTraceTag(1718907952u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Fast End User Help Collection Feature");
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
					SPSiteExtension.DeactivateHelpCollection(val, "FastEndUser");
				}
				else
				{
					ULS.SendTraceTag(1718907953u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivating Fast End User Help Collection failed - site is null");
				}
			}
			else
			{
				ULS.SendTraceTag(1718907954u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivating Fast End User Help Collection failed -  properties.feature is null");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718907955u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "FAST End User CAB deactivation failed. site:{0}. Exception:{1}", new object[2]
			{
				(val == null) ? "null" : "<PII site.Url>",
				ex.GetType()
			}));
		}
		ULS.SendTraceTag(1718907956u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivated Fast End User Help Collection Feature");
	}
}
