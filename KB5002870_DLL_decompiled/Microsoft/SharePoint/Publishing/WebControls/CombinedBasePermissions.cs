using System;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class CombinedBasePermissions
{
	private SPBasePermissions rootSitePermissions;

	private SPBasePermissions currentSitePermissions;

	private SPBasePermissions currentListPermissions;

	private SPBasePermissions currentListItemPermissions;

	internal SPBasePermissions ListItemPermissions => currentListItemPermissions;

	internal SPBasePermissions ListPermissions => currentListPermissions;

	internal SPBasePermissions SitePermissions => currentSitePermissions;

	internal SPBasePermissions RootSitePermissions => rootSitePermissions;

	[SuppressPoundPercentUnsafeRef(new string[] { "17354053-2D88-4234-BADC-7D5BCC34FB07" })]
	internal CombinedBasePermissions()
	{
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		SPContext current = SPContext.Current;
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		if (current == null || managerForContextSite == null || managerForContextSite.ObjectFactory == null)
		{
			return;
		}
		if (current.Site != null)
		{
			SPWeb rootWeb = current.Site.RootWeb;
			if (rootWeb != null)
			{
				try
				{
					ICachedArea cachedArea = managerForContextSite.ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(current.Web));
					if (cachedArea != null)
					{
						while (cachedArea.ParentID != null)
						{
							cachedArea = managerForContextSite.ObjectFactory.CreateObjectFromID(cachedArea.ParentID, NodeTypes.Area, SPContext.Current.Web) as ICachedArea;
						}
					}
					if (cachedArea != null)
					{
						rootSitePermissions = cachedArea.GetEffectivePermissions(current.Web);
					}
					else
					{
						rootSitePermissions = ((SPSecurableObject)rootWeb).EffectiveBasePermissions;
					}
				}
				catch (NullReferenceException)
				{
				}
			}
		}
		ICachedArea cachedArea2 = managerForContextSite.ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(current.Web));
		if (current.Web != null)
		{
			currentSitePermissions = cachedArea2.GetEffectivePermissions(current.Web);
		}
		if (current.List != null)
		{
			if (!((SPSecurableObject)current.List).HasUniqueRoleAssignments)
			{
				currentListPermissions = currentSitePermissions;
			}
			else
			{
				currentListPermissions = ((SPSecurableObject)current.List).EffectiveBasePermissions;
			}
		}
		else
		{
			currentListPermissions = (SPBasePermissions)0;
		}
		if (current != null && current.ContextPageInfo != null && current.ContextPageInfo.BasePermissions.HasValue)
		{
			currentListItemPermissions = current.ContextPageInfo.BasePermissions.Value;
			return;
		}
		if (current.ListItem != null)
		{
			try
			{
				if (((SPItem)current.ListItem).ID > 0)
				{
					currentListItemPermissions = ((SPSecurableObject)current.ListItem).EffectiveBasePermissions;
				}
				else if (current.ListItem.File != null)
				{
					currentListItemPermissions = ((SPSecurableObject)current.ListItem.File.ParentFolder.Item).EffectiveBasePermissions;
				}
				else
				{
					currentListItemPermissions = currentListPermissions;
				}
				return;
			}
			catch (NullReferenceException)
			{
				currentListItemPermissions = currentListPermissions;
				return;
			}
		}
		currentListItemPermissions = (SPBasePermissions)0;
	}
}
