using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SearchCenterUrlSiteFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824628u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Installed Search Center Url Site feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(893661u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activating Search Center Url Site Feature");
		try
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
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val == null)
			{
				throw new ArgumentNullException("properties.Feature.Parent");
			}
			if (val.CompatibilityLevel != 14)
			{
				try
				{
					SiteSettings siteSettings = new SiteSettings(val);
					siteSettings.Upgrade();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1943771u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Medium, "Exception while initializing search service site settings. Will upgrade site settings later. {0}", ex.Message);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684824629u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "{0}", ex2.GetType());
		}
		ULS.SendTraceTag(1684824630u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Search Center Url Site Feature");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1684824631u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivated Search Center Url Site Feature");
	}
}
