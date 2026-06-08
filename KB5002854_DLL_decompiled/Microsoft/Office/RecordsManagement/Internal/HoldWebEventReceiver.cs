using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class HoldWebEventReceiver : SPWebEventReceiver
{
	internal const string ReceiverName = "Web Deletion";

	public override void WebDeleting(SPWebEventProperties properties)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		if (properties == null || properties.Web == null || properties.FullUrl == null || ((SPEventPropertiesBase)properties).OriginatingUserToken == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(880441449u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold Web Deletion activation event handled.");
		bool isWebDeletionBlocked = false;
		StringCollection scApplicableChildHolds = null;
		bool isOriginatingUserSiteAdmin = properties.Web.CurrentUser.IsSiteAdmin;
		CommonUtilities.RunWithElevatedSiteAndWebEx(properties.Web.Site, properties.Web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			isWebDeletionBlocked = IsWebDeletionBlocked(webElev, isOriginatingUserSiteAdmin, out scApplicableChildHolds);
			if (!isWebDeletionBlocked)
			{
				try
				{
					if (scApplicableChildHolds != null)
					{
						Hold.RemoveHoldsFromCache(webElev, scApplicableChildHolds);
						webElev.Properties.Update();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(880441450u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, ex.Message);
				}
			}
		});
		if (isWebDeletionBlocked)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.DeleteWebOnHoldError);
		}
	}

	internal static bool IsWebDeletionBlocked(SPWeb webElev, bool isOriginatingUserSiteAdmin, out StringCollection scApplicableChildHolds)
	{
		bool flag = false;
		StringCollection scApplicableParentHolds = null;
		Hold.GetApplicableHoldsListUrls(webElev, out scApplicableChildHolds, out scApplicableParentHolds);
		if (!isOriginatingUserSiteAdmin)
		{
			flag = CheckIfDeleteBlocked(webElev);
			if (!flag)
			{
				flag = CheckIfDeleteBlockedByHolds(webElev, scApplicableParentHolds);
				if (!flag)
				{
					flag = CheckIfDeleteBlockedByHolds(webElev, scApplicableChildHolds);
				}
			}
		}
		return flag;
	}

	internal static bool IsWebDeletionBlocked(SPWeb webElev)
	{
		StringCollection scApplicableChildHolds;
		return IsWebDeletionBlocked(webElev, isOriginatingUserSiteAdmin: false, out scApplicableChildHolds);
	}

	private static bool CheckIfDeleteBlocked(SPWeb web)
	{
		string value = ((StringDictionary)(object)web.Properties)[Hold.BlockWebDeletionProperty];
		return !string.IsNullOrEmpty(value);
	}

	private static bool CheckIfDeleteBlockedByHolds(SPWeb web, StringCollection scApplicableHoldsListsUrls)
	{
		bool flag = false;
		if (scApplicableHoldsListsUrls != null && scApplicableHoldsListsUrls.Count != 0)
		{
			StringEnumerator enumerator = scApplicableHoldsListsUrls.GetEnumerator();
			while (enumerator.MoveNext())
			{
				try
				{
					SPSite hubSite = null;
					SPWeb web2 = null;
					SPList val = null;
					val = Hold.GetListFromHoldUrl(web.Site, ref hubSite, enumerator.Current, out web2);
					try
					{
						if (val != null && val.ItemCount > 0)
						{
							flag = Hold.CheckForActiveHolds(val);
						}
					}
					finally
					{
						if (web2 != null)
						{
							web2.Close();
							web2 = null;
						}
						if (hubSite != null)
						{
							hubSite.Close();
							hubSite = null;
						}
					}
					if (flag)
					{
						break;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(880441451u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Unable to retrive holdsList from url ({0}). Exception : {1}", enumerator.Current, ex.Message);
				}
			}
		}
		return flag;
	}
}
