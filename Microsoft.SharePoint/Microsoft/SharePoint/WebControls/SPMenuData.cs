using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002313 RID: 8979
	internal static class SPMenuData
	{
		// Token: 0x06016092 RID: 90258 RVA: 0x0086C630 File Offset: 0x0086A830
		private static List<SerializableLinkData> FilterStaticSettingsLinks(SPContext spContext, SPWeb spWeb, SPList spList, string webAbsoluteUrl)
		{
			List<SerializableLinkData> list = new List<SerializableLinkData>();
			foreach (PermissionTrimmedLinkData permissionTrimmedLinkData in SPMenuData.DefaultSettingsLinks)
			{
				if (permissionTrimmedLinkData == null)
				{
					list.Add(null);
				}
				else if (RightsSensitiveVisibilityHelper.UserHasRights(permissionTrimmedLinkData.PermissionContext, permissionTrimmedLinkData.PermissionMask, PermissionMode.Any, spContext, spWeb, spList))
				{
					ConditionalTrimmedLinkData conditionalTrimmedLinkData = permissionTrimmedLinkData as ConditionalTrimmedLinkData;
					if (conditionalTrimmedLinkData == null || conditionalTrimmedLinkData.isEnabled(spContext))
					{
						list.Add(permissionTrimmedLinkData.ToSerializableLinkData(webAbsoluteUrl));
					}
				}
			}
			return list;
		}

		// Token: 0x06016093 RID: 90259 RVA: 0x0086C6AC File Offset: 0x0086A8AC
		public static List<SerializableLinkData> GenerateSettingsLinks(SPContext spContext, SPWeb spWeb, SPList spList, string webAbsoluteUrl)
		{
			if (!SPKillSwitch.IsActivated(SPMenuData.KillSwitch_CustomActionsInMenuDataV2, "7/11/2016", "CustomActionsInMenuDataForSPPageContextInfo"))
			{
				List<SerializableLinkData> list = new List<SerializableLinkData>();
				List<LinkData> list2 = new List<LinkData>();
				foreach (PermissionTrimmedLinkData permissionTrimmedLinkData in SPMenuData.DefaultSettingsLinks)
				{
					if (permissionTrimmedLinkData != null && RightsSensitiveVisibilityHelper.UserHasRights(permissionTrimmedLinkData.PermissionContext, permissionTrimmedLinkData.PermissionMask, PermissionMode.Any, spContext, spWeb, spList))
					{
						ConditionalTrimmedLinkData conditionalTrimmedLinkData = permissionTrimmedLinkData as ConditionalTrimmedLinkData;
						if (conditionalTrimmedLinkData == null || conditionalTrimmedLinkData.isEnabled(spContext))
						{
							list2.Add(permissionTrimmedLinkData);
						}
					}
				}
				SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
				List<SPCustomActionElement> list3 = availableProvider.QueryForCustomActions(spWeb, spList, null, "Microsoft.SharePoint.StandardMenu", "SiteActions");
				string text = ((spList == null) ? string.Empty : spList.BaseTemplate.ToString(CultureInfo.InvariantCulture));
				foreach (SPCustomActionElement spcustomActionElement in list3)
				{
					if (spList == null || FeatureMenuTemplate.ActionMatchesList(spcustomActionElement, spList, text))
					{
						string text2 = (string.IsNullOrEmpty(spcustomActionElement.UrlAction) ? null : SPCustomActionElement.ReplaceUrlTokens(spcustomActionElement.UrlAction, spWeb, spList, null, false));
						if (!string.IsNullOrEmpty(spcustomActionElement.Id) && !string.IsNullOrEmpty(spcustomActionElement.Title) && !string.IsNullOrEmpty(text2) && SPUrlUtility.IsProtocolAllowed(text2))
						{
							list2.Add(new LinkData(spcustomActionElement.Id, spcustomActionElement.Title, text2, spcustomActionElement.MenuGroupId, spcustomActionElement.Sequence));
						}
					}
				}
				LinkData[] array = list2.ToArray();
				long[] array2 = new long[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array2[j] = array[j].SortKey;
				}
				SPUtility.StableSort<long, LinkData>(array2, array, Comparer<long>.Default);
				LinkData linkData = null;
				foreach (LinkData linkData2 in array)
				{
					SerializableLinkData serializableLinkData = linkData2.ToSerializableLinkData(spWeb);
					if (serializableLinkData != null)
					{
						if (linkData != null && linkData2.MenuGroupId != linkData.MenuGroupId)
						{
							list.Add(null);
						}
						list.Add(serializableLinkData);
						linkData = linkData2;
					}
				}
				return list;
			}
			return SPMenuData.FilterStaticSettingsLinks(spContext, spWeb, spList, webAbsoluteUrl);
		}

		// Token: 0x06016094 RID: 90260 RVA: 0x0086C8E4 File Offset: 0x0086AAE4
		public static string GenerateSignOutLink(string webAbsoluteUrl)
		{
			return SPUrlUtility.CombineUrl(webAbsoluteUrl, "/_layouts/15/SignOut.aspx");
		}

		// Token: 0x06016095 RID: 90261 RVA: 0x0086C8F1 File Offset: 0x0086AAF1
		public static string GenerateSignInLink(string serverRelativeUrl, string requestRawUrl)
		{
			return SPUtility.ConcatUrls(serverRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "Authenticate.aspx")) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(DeltaPage.RemoveDeltaQueryParameters(requestRawUrl));
		}

		// Token: 0x06016096 RID: 90262 RVA: 0x0086C920 File Offset: 0x0086AB20
		private static LinkData CustomActionToLinkData(SPCustomActionElement action, SPWeb web, SPList list)
		{
			string text = SPCustomActionElement.ReplaceUrlTokens(action.UrlAction, web, list, null, false);
			return new LinkData(action.Id, action.Title, text, action.MenuGroupId, action.Sequence);
		}

		// Token: 0x0400E1FC RID: 57852
		private static readonly PermissionTrimmedLinkData AddAnApp = new PermissionTrimmedLinkData("SuiteMenu_zz5_MenuItemCreate", "siteactions_addapp15", "_layouts/15/addanapp.aspx", 200, 230, PermissionContext.CurrentSite, SPBasePermissions.ManageLists | SPBasePermissions.ManageSubwebs);

		// Token: 0x0400E1FD RID: 57853
		private static readonly PermissionTrimmedLinkData SiteContents = new PermissionTrimmedLinkData("SuiteMenu_zz6_MenuItem_ViewAllSiteContents", "quiklnch_allcontent_15", "_layouts/15/viewlsts.aspx", 200, 240, PermissionContext.CurrentSite, SPBasePermissions.ViewFormPages);

		// Token: 0x0400E1FE RID: 57854
		private static readonly PermissionTrimmedLinkData SiteSettings = new PermissionTrimmedLinkData("SuiteMenu_zz7_MenuItem_Settings", "siteactions_settings15", "_layouts/15/settings.aspx", 300, 320, PermissionContext.CurrentSite, SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ApplyThemeAndBorder | SPBasePermissions.ViewUsageData | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManageWeb | SPBasePermissions.ManageAlerts | SPBasePermissions.EnumeratePermissions);

		// Token: 0x0400E1FF RID: 57855
		private static readonly PermissionTrimmedLinkData[] DefaultSettingsLinks = new PermissionTrimmedLinkData[]
		{
			SPMenuData.AddAnApp,
			SitePagesUtility.AddAPage,
			SPMenuData.SiteContents,
			null,
			SPMenuData.SiteSettings
		};

		// Token: 0x0400E200 RID: 57856
		private static readonly Guid KillSwitch_CustomActionsInMenuDataV2 = new Guid("C65BBD09-BF07-47FF-9D7C-8C70972E61C6");
	}
}
