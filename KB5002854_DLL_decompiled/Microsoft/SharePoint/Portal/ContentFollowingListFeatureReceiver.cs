using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search;
using Microsoft.SharePoint.Portal.Project;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal sealed class ContentFollowingListFeatureReceiver : SPFeatureReceiver
{
	private const string FollowedContentPageLocation = "Followed Content/FollowedContent.aspx";

	private const string FollowedSitesPageLocation = "Followed Content/FollowedSites.aspx";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1075347u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "ContentFollowingListFeatureReceiver FeatureActivated");
		SPWeb webForFeature = GetWebForFeature(properties);
		AddWebPartToRightZone(webForFeature, "Followed Content/FollowedContent.aspx", MakeRecommendationWebPart("Document"));
		AddWebPartToRightZone(webForFeature, "Followed Content/FollowedSites.aspx", MakeRecommendationWebPart("Site"));
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1075348u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "ContentFollowingListFeatureReceiver FeatureUpgrading");
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		SPWeb webForFeature = GetWebForFeature(properties);
		if (upgradeActionName.Equals("UnGhostAndAddProjectDiscoveryWebPart", StringComparison.InvariantCultureIgnoreCase))
		{
			ReGhostPageIfGhosted(webForFeature, "Followed Content/FollowedContent.aspx");
			ReGhostPageIfGhosted(webForFeature, "Followed Content/FollowedSites.aspx");
			AddWebPartToRightZone(webForFeature, "Followed Content/FollowedContent.aspx", MakeRecommendationWebPart("Document"));
			AddWebPartToRightZone(webForFeature, "Followed Content/FollowedSites.aspx", MakeRecommendationWebPart("Site"));
		}
	}

	private SPWeb GetWebForFeature(SPFeatureReceiverProperties properties)
	{
		SPWeb result = null;
		if (properties.Feature.Parent == null || (!(properties.Feature.Parent is SPSite) && !(properties.Feature.Parent is SPWeb)))
		{
			throw new ArgumentException("properties");
		}
		if (properties.Feature.Parent is SPWeb)
		{
			object parent = properties.Feature.Parent;
			result = (SPWeb)((parent is SPWeb) ? parent : null);
		}
		else if (properties.Feature.Parent is SPSite)
		{
			object parent2 = properties.Feature.Parent;
			SPSite val = (SPSite)((parent2 is SPSite) ? parent2 : null);
			result = val.RootWeb;
		}
		return result;
	}

	private void ReGhostPageIfGhosted(SPWeb web, string pageName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		SPFile file = web.GetFile(pageName);
		if (file.Exists && (int)file.CustomizedPageStatus == 2)
		{
			file.RevertContentStream();
		}
	}

	private WebPart MakeRecommendationWebPart(string categoryString)
	{
		ProjectSearchBrowseWebpart projectSearchBrowseWebpart = new ProjectSearchBrowseWebpart();
		projectSearchBrowseWebpart.Mode = ProjectDisplayMode.TopRecommendations;
		projectSearchBrowseWebpart.Description = "Use the Top Recommendations Web Part to interact with recommended content on your feed web page.";
		projectSearchBrowseWebpart.ID = "projectSearchBrowseWebPart";
		projectSearchBrowseWebpart.Title = "Recommended for you:";
		projectSearchBrowseWebpart.CategoryString = categoryString;
		projectSearchBrowseWebpart.Style.Add("overflow", "hidden");
		projectSearchBrowseWebpart.Style.Add("width", "200px");
		return projectSearchBrowseWebpart;
	}

	private void AddWebPartToRightZone(SPWeb web, string pageName, WebPart webPart)
	{
		SPFile file = web.GetFile(pageName);
		checked
		{
			if (file.Exists)
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					bool flag = false;
					string text = StringResourceManager.GetString((LocStringId)5385);
					if (limitedWebPartManager != null && ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count > 0)
					{
						for (int num = ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count - 1; num >= 0; num--)
						{
							WebPart webPart2 = limitedWebPartManager.WebParts[num];
							if (webPart2 is ProjectSearchBrowseWebpart)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						limitedWebPartManager.AddWebPart(webPart, text, 0);
					}
					return;
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			ULS.SendTraceTag(1075349u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Verbose, "not adding webpart to " + pageName + " - file not found in web");
		}
	}
}
