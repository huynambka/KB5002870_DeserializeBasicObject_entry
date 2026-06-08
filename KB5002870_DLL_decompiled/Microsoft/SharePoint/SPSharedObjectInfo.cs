using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

internal class SPSharedObjectInfo
{
	private SPSecurableObject securableObject;

	private SPSharedObjectType objectType;

	private SPSite site;

	private SPCollaborationTypes? siteCollaborationType = null;

	internal SPSecurableObject SecurableObject => securableObject;

	internal SPSharedObjectType ObjectType => objectType;

	internal SPSite Site => site;

	internal SPCollaborationTypes SiteCollaborationType
	{
		get
		{
			if (!siteCollaborationType.HasValue)
			{
				if (site != null)
				{
					siteCollaborationType = SPSharingSettingsManager.GetSiteEffectiveCollaborationType(site);
					ULS.SendTraceTag(22848333u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharedObjectInfo.SiteCollaborationType: site {0} effective collaboration type is: {1}.", site.Url, siteCollaborationType);
				}
				else
				{
					siteCollaborationType = SPCollaborationTypes.None;
					ULS.SendTraceTag(22848334u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharedObjectInfo.SiteCollaborationType: site is null, return SPCollaborationTypes.None as site collaboration type.");
				}
			}
			return siteCollaborationType.Value;
		}
	}

	public SPSharedObjectInfo(SPSecurableObject secObject)
	{
		if (secObject == null)
		{
			ULS.SendTraceTag(20480641u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharedObjectInfo: securable object is null.");
			throw new ArgumentNullException("secObject");
		}
		securableObject = secObject;
		if (secObject is SPListItem)
		{
			SPListItem sPListItem = secObject as SPListItem;
			objectType = SPSharedObjectType.Item;
			site = sPListItem.Web.Site;
		}
		else if (secObject is SPList)
		{
			SPList sPList = secObject as SPList;
			objectType = SPSharedObjectType.List;
			site = sPList.ParentWeb.Site;
		}
		else if (secObject is SPWeb)
		{
			SPWeb sPWeb = secObject as SPWeb;
			objectType = SPSharedObjectType.Web;
			site = sPWeb.Site;
		}
	}
}
