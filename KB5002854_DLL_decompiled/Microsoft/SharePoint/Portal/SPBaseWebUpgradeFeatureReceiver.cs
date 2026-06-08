using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal;

internal sealed class SPBaseWebUpgradeFeatureReceiver : SPFeatureReceiver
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

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		Log.VerboseTag(2467784u, "Entering FeatureUpgrading");
		if (upgradeActionName.Equals("RemoveRelatedItemsWebFeature", StringComparison.Ordinal))
		{
			Log.VerboseTag(2467785u, "Entering RemoveRelatedItemsWebFeature");
			Log.VerboseTag(2467786u, "Selecting feature to delete");
			Guid featureId = new Guid("7D1D415A-2A7D-48A3-BA43-F7D1ABB8020D");
			Log.VerboseTag(2467787u, "Selecting target web");
			SPWeb webForFeature = GetWebForFeature(properties);
			if (webForFeature != null)
			{
				Log.VerboseTag(2467788u, "Executing RemoveRelatedItemsWebFeature for " + webForFeature.Name);
				DeleteFeature(webForFeature.Site, webForFeature.ID, featureId, force: true);
			}
		}
		else if (upgradeActionName.Equals("AddSPSBlogFeatureForBlogs", StringComparison.Ordinal))
		{
			Log.VerboseTag(2467789u, "Entering AddSPSBlogFeatureForBlogs");
			Guid guid = new Guid("D97DED76-7647-4b1e-B868-2AF51872E1B3");
			SPWeb webForFeature2 = GetWebForFeature(properties);
			if (webForFeature2 != null && webForFeature2.WebTemplateId == 9 && webForFeature2.Features[guid] == null)
			{
				Log.VerboseTag(2467790u, "Activating SPSBlog feature for web: " + webForFeature2.Url);
				webForFeature2.Features.Add(guid);
				Log.VerboseTag(2467791u, "Activated SPSBlog feature for web: " + webForFeature2.Url);
			}
		}
		else if (upgradeActionName.Equals("ActivateTaskListNewsFeed", StringComparison.Ordinal))
		{
			SPWeb webForFeature3 = GetWebForFeature(properties);
			if (webForFeature3 != null)
			{
				Log.VerboseTag(2467792u, "Activating TaskListNewsFeed feature for " + webForFeature3.Name);
				ActivateTaskListNewsFeed(webForFeature3);
			}
		}
	}

	private static SPWeb GetWebForFeature(SPFeatureReceiverProperties properties)
	{
		SPWeb result = null;
		if (properties.Feature.Parent == null || (!(properties.Feature.Parent is SPSite) && !(properties.Feature.Parent is SPWeb)))
		{
			throw new ArgumentException("Unable to get parent of the feature");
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

	private void DeleteFeature(SPSite site, Guid webID, Guid featureId, bool force)
	{
		bool flag = false;
		SPWeb val = site.AllWebs[webID];
		Log.VerboseTag(2467793u, "Executing DeleteFeature for " + webID.ToString("D"));
		foreach (SPFeature item in (IEnumerable<SPFeature>)val.Features)
		{
			if (item.DefinitionId == featureId)
			{
				Log.VerboseTag(2467794u, "Found feature " + featureId.ToString("D"));
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Log.VerboseTag(2467795u, "Removed feature " + featureId.ToString("D"));
			val.Features.Remove(featureId, force);
		}
	}

	private static void ActivateTaskListNewsFeed(SPWeb web)
	{
		Guid guid = new Guid("FF13819A-A9AC-46FB-8163-9D53357EF98D");
		foreach (SPFeature item in (IEnumerable<SPFeature>)web.Features)
		{
			if (item.DefinitionId == guid)
			{
				return;
			}
		}
		web.Features.Add(guid);
	}
}
