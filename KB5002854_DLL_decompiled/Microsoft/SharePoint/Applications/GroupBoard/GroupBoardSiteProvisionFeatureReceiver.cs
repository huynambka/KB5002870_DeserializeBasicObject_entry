using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class GroupBoardSiteProvisionFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		if (sPWeb == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(912816433u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "NoWebException");
		}
		SetLookupListToFacilitiesField(sPWeb);
		DisallowDeletion(sPWeb);
		SetupWhatsNewLists(sPWeb);
		MoveCalltrackListQuickLaunchToLast(sPWeb);
	}

	private void MoveCalltrackListQuickLaunchToLast(SPWeb web)
	{
		foreach (SPNavigationNode item in web.Navigation.QuickLaunch)
		{
			if (item.Id == 1003)
			{
				SPNavigationNodeCollection children = item.Children;
				if (children != null && children.Count > 0)
				{
					children[0].MoveToLast(children);
				}
				break;
			}
		}
	}

	private static void SetLookupListToFacilitiesField(SPWeb web)
	{
		SPList sPList = null;
		SPList sPList2 = null;
		foreach (SPList list in web.Lists)
		{
			if (list.BaseTemplate == SPListTemplateType.Events)
			{
				sPList = list;
			}
			else if (list.BaseTemplate == SPListTemplateType.Facility)
			{
				sPList2 = list;
			}
		}
		if (sPList == null || sPList2 == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(912816436u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "CantFindResourceAndEventList", sPList, sPList2);
		}
		if (sPList.Fields.GetFieldByInternalName("Facilities") is SPFieldLookup sPFieldLookup)
		{
			sPFieldLookup.LookupList = sPList2.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			sPFieldLookup.Update();
		}
		sPList.EnableResourceSelector = true;
		sPList.EnablePeopleSelector = true;
		sPList.Update();
	}

	private static void DisallowDeletion(SPWeb web)
	{
		foreach (SPList list in web.Lists)
		{
			SPListTemplateType baseTemplate = list.BaseTemplate;
			if (baseTemplate == SPListTemplateType.Timecard || baseTemplate == SPListTemplateType.CallTrack || baseTemplate == SPListTemplateType.Holidays || baseTemplate == SPListTemplateType.Whereabouts || baseTemplate == SPListTemplateType.Facility)
			{
				list.AllowDeletion = false;
				list.Update();
			}
		}
	}

	private static void SetupWhatsNewLists(SPWeb web)
	{
		foreach (SPList list in web.Lists)
		{
			if (list.BaseTemplate == SPListTemplateType.Events)
			{
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName("Modified", bThrowException: false);
				if (fieldByInternalName != null)
				{
					fieldByInternalName.Indexed = true;
					fieldByInternalName.Update();
					break;
				}
			}
		}
	}
}
