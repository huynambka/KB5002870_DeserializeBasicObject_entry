using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class BasicSearchFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824370u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed Basic Search feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824371u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Uninstalled Basic Search feature.");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684824372u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "The parent web application of the Basic Search feature is null.");
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		ULS.SendTraceTag(1684824373u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating Basic Search feature for web appplication '{0}'.", val.GetResponseUri((SPUrlZone)0));
		SearchService service = SearchService.GetService(((SPPersistedObject)val).Farm);
		string username = ((SPWindowsService)service).ProcessIdentity.Username;
		ULS.SendTraceTag(1684824374u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Found Microsoft Search Server service account '{0}'.", username);
		SearchAdminUtils.EnsureFullReadAccess(val, username);
		ULS.SendTraceTag(1684824375u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Basic Search feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824376u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivating Basic Search feature.");
	}
}
