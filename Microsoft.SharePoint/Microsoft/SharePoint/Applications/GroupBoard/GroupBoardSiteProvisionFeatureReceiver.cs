using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034B9 RID: 13497
	internal sealed class GroupBoardSiteProvisionFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0601F839 RID: 129081 RVA: 0x00AF44A8 File Offset: 0x00AF26A8
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(912816433U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "NoWebException", new object[0]);
			}
			GroupBoardSiteProvisionFeatureReceiver.SetLookupListToFacilitiesField(spweb);
			GroupBoardSiteProvisionFeatureReceiver.DisallowDeletion(spweb);
			GroupBoardSiteProvisionFeatureReceiver.SetupWhatsNewLists(spweb);
			this.MoveCalltrackListQuickLaunchToLast(spweb);
		}

		// Token: 0x0601F83A RID: 129082 RVA: 0x00AF44FC File Offset: 0x00AF26FC
		private void MoveCalltrackListQuickLaunchToLast(SPWeb web)
		{
			foreach (object obj in web.Navigation.QuickLaunch)
			{
				SPNavigationNode spnavigationNode = (SPNavigationNode)obj;
				if (spnavigationNode.Id == 1003)
				{
					SPNavigationNodeCollection children = spnavigationNode.Children;
					if (children != null && children.Count > 0)
					{
						children[0].MoveToLast(children);
						break;
					}
					break;
				}
			}
		}

		// Token: 0x0601F83B RID: 129083 RVA: 0x00AF4584 File Offset: 0x00AF2784
		private static void SetLookupListToFacilitiesField(SPWeb web)
		{
			SPList splist = null;
			SPList splist2 = null;
			foreach (object obj in web.Lists)
			{
				SPList splist3 = (SPList)obj;
				if (splist3.BaseTemplate == SPListTemplateType.Events)
				{
					splist = splist3;
				}
				else if (splist3.BaseTemplate == SPListTemplateType.Facility)
				{
					splist2 = splist3;
				}
			}
			if (splist == null || splist2 == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(912816436U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "CantFindResourceAndEventList", new object[] { splist, splist2 });
			}
			SPFieldLookup spfieldLookup = splist.Fields.GetFieldByInternalName("Facilities") as SPFieldLookup;
			if (spfieldLookup != null)
			{
				spfieldLookup.LookupList = splist2.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				spfieldLookup.Update();
			}
			splist.EnableResourceSelector = true;
			splist.EnablePeopleSelector = true;
			splist.Update();
		}

		// Token: 0x0601F83C RID: 129084 RVA: 0x00AF4684 File Offset: 0x00AF2884
		private static void DisallowDeletion(SPWeb web)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				SPListTemplateType baseTemplate = splist.BaseTemplate;
				if (baseTemplate == SPListTemplateType.Timecard || baseTemplate == SPListTemplateType.CallTrack || baseTemplate == SPListTemplateType.Holidays || baseTemplate == SPListTemplateType.Whereabouts || baseTemplate == SPListTemplateType.Facility)
				{
					splist.AllowDeletion = false;
					splist.Update();
				}
			}
		}

		// Token: 0x0601F83D RID: 129085 RVA: 0x00AF4714 File Offset: 0x00AF2914
		private static void SetupWhatsNewLists(SPWeb web)
		{
			foreach (object obj in web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate == SPListTemplateType.Events)
				{
					SPField fieldByInternalName = splist.Fields.GetFieldByInternalName("Modified", false);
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
}
