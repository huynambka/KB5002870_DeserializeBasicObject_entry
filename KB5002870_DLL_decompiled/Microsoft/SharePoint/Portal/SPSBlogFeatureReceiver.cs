using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPSBlogFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	private SPLog Log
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

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val != null)
		{
			SPList postsList = GetPostsList(val);
			if (postsList != null)
			{
				Type typeFromHandle = typeof(SPSBlogListEventReceiver);
				FeedNotificationUtils.AddEventReceiver(postsList.EventReceivers, typeFromHandle, (SPEventReceiverType)10001, 1000, (SPEventReceiverSynchronization)0);
				FeedNotificationUtils.AddEventReceiver(postsList.EventReceivers, typeFromHandle, (SPEventReceiverType)2, 1000, (SPEventReceiverSynchronization)0);
				FeedNotificationUtils.AddEventReceiver(postsList.EventReceivers, typeFromHandle, (SPEventReceiverType)3, 1000, (SPEventReceiverSynchronization)0);
				EnableLikes(val, postsList);
			}
			else
			{
				ULS.SendTraceTag(1950370u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "SPSBlogFeatureReceiver.FeatureActivated(): Cannot find the posts list for blog: {0}", val.Url);
			}
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		if (string.Equals(upgradeActionName, "EnableLikes", StringComparison.Ordinal))
		{
			Log.InfoTag(2467851u, "Begin EnableLikes() [SPWeb Url=" + val.Url + "]");
			EnableLikes(val);
			Log.InfoTag(2467852u, "End EnableLikes() [SPWeb Url=" + val.Url + "]");
		}
	}

	private void EnableLikes(SPWeb web, SPList posts = null)
	{
		//IL_00a6: Expected O, but got Unknown
		try
		{
			if (web.Site.Features[RatingsFeatureConstants.RatingsFieldGuid_FeatureId] != null)
			{
				if (posts == null)
				{
					posts = GetPostsList(web);
				}
				if (posts != null)
				{
					if (!posts.Fields.Contains(RatingsFeatureConstants.RatingsFieldGuid_AverageRating))
					{
						ReputationHelper.EnableReputation(posts, "Likes");
					}
					else
					{
						ReputationHelper.EnableReputation(posts, "Ratings");
					}
				}
				else
				{
					ULS.SendTraceTag(2365340u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "SPSBlogFeatureReceiver.EnableLikes(): Cannot find the posts list for blog: {0}", web.Url);
				}
			}
			else
			{
				ULS.SendTraceTag(2365341u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "SPSBlogFeatureReceiver.EnableLikes(): Cannot enable likes due to missing Ratings feature on [SPWeb Url={0}]", web.Url);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			Log.WarningTag(2742029u, "SPSBlogFeatureReceiver.EnableLikes(): Failed to enable likes/ratings on the posts list for blog website at: {0} because of exception: {1}", new object[2] { web.Url, ex2 });
		}
		catch (ArgumentException ex3)
		{
			Log.WarningTag(2742030u, "SPSBlogFeatureReceiver.EnableLikes(): Failed to enable likes/ratings on the posts list for blog website at: {0} because of exception: {1}", new object[2] { web.Url, ex3 });
		}
	}

	private static SPList GetPostsList(SPWeb blogsWeb)
	{
		string url = SPUrlUtility.CombineUrl(blogsWeb.Url, SPUtility.GetLocalizedString("$Resources:core,lists_Folder", (string)null, blogsWeb.Language) + "/" + SPUtility.GetLocalizedString("$Resources:core,blogpost_Folder", (string)null, blogsWeb.Language));
		return FunctionalityEnablers.TryGetList(blogsWeb, url);
	}
}
