using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal static class SPMenuData
{
	private static readonly PermissionTrimmedLinkData AddAnApp = new PermissionTrimmedLinkData("SuiteMenu_zz5_MenuItemCreate", "siteactions_addapp15", "_layouts/15/addanapp.aspx", 200, 230, PermissionContext.CurrentSite, SPBasePermissions.ManageLists | SPBasePermissions.ManageSubwebs);

	private static readonly PermissionTrimmedLinkData SiteContents = new PermissionTrimmedLinkData("SuiteMenu_zz6_MenuItem_ViewAllSiteContents", "quiklnch_allcontent_15", "_layouts/15/viewlsts.aspx", 200, 240, PermissionContext.CurrentSite, SPBasePermissions.ViewFormPages);

	private static readonly PermissionTrimmedLinkData SiteSettings = new PermissionTrimmedLinkData("SuiteMenu_zz7_MenuItem_Settings", "siteactions_settings15", "_layouts/15/settings.aspx", 300, 320, PermissionContext.CurrentSite, SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ApplyThemeAndBorder | SPBasePermissions.ViewUsageData | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManageWeb | SPBasePermissions.ManageAlerts | SPBasePermissions.EnumeratePermissions);

	private static readonly PermissionTrimmedLinkData[] DefaultSettingsLinks = new PermissionTrimmedLinkData[5]
	{
		AddAnApp,
		SitePagesUtility.AddAPage,
		SiteContents,
		null,
		SiteSettings
	};

	private static readonly Guid KillSwitch_CustomActionsInMenuDataV2 = new Guid("C65BBD09-BF07-47FF-9D7C-8C70972E61C6");

	private static List<SerializableLinkData> FilterStaticSettingsLinks(SPContext spContext, SPWeb spWeb, SPList spList, string webAbsoluteUrl)
	{
		List<SerializableLinkData> list = new List<SerializableLinkData>();
		PermissionTrimmedLinkData[] defaultSettingsLinks = DefaultSettingsLinks;
		foreach (PermissionTrimmedLinkData permissionTrimmedLinkData in defaultSettingsLinks)
		{
			if (permissionTrimmedLinkData == null)
			{
				list.Add(null);
			}
			else if (RightsSensitiveVisibilityHelper.UserHasRights(permissionTrimmedLinkData.PermissionContext, permissionTrimmedLinkData.PermissionMask, PermissionMode.Any, spContext, spWeb, spList) && (!(permissionTrimmedLinkData is ConditionalTrimmedLinkData conditionalTrimmedLinkData) || conditionalTrimmedLinkData.isEnabled(spContext)))
			{
				list.Add(permissionTrimmedLinkData.ToSerializableLinkData(webAbsoluteUrl));
			}
		}
		return list;
	}

	public static List<SerializableLinkData> GenerateSettingsLinks(SPContext spContext, SPWeb spWeb, SPList spList, string webAbsoluteUrl)
	{
		if (!SPKillSwitch.IsActivated(KillSwitch_CustomActionsInMenuDataV2, "7/11/2016", "CustomActionsInMenuDataForSPPageContextInfo"))
		{
			List<SerializableLinkData> list = new List<SerializableLinkData>();
			List<LinkData> list2 = new List<LinkData>();
			PermissionTrimmedLinkData[] defaultSettingsLinks = DefaultSettingsLinks;
			foreach (PermissionTrimmedLinkData permissionTrimmedLinkData in defaultSettingsLinks)
			{
				if (permissionTrimmedLinkData != null && RightsSensitiveVisibilityHelper.UserHasRights(permissionTrimmedLinkData.PermissionContext, permissionTrimmedLinkData.PermissionMask, PermissionMode.Any, spContext, spWeb, spList) && (!(permissionTrimmedLinkData is ConditionalTrimmedLinkData conditionalTrimmedLinkData) || conditionalTrimmedLinkData.isEnabled(spContext)))
				{
					list2.Add(permissionTrimmedLinkData);
				}
			}
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPCustomActionElement> list3 = availableProvider.QueryForCustomActions(spWeb, spList, null, "Microsoft.SharePoint.StandardMenu", "SiteActions");
			string listTemplateId = ((spList == null) ? string.Empty : spList.BaseTemplate.ToString(CultureInfo.InvariantCulture));
			foreach (SPCustomActionElement item in list3)
			{
				if (spList == null || FeatureMenuTemplate.ActionMatchesList(item, spList, listTemplateId))
				{
					string text = (string.IsNullOrEmpty(item.UrlAction) ? null : SPCustomActionElement.ReplaceUrlTokens(item.UrlAction, spWeb, spList, null));
					if (!string.IsNullOrEmpty(item.Id) && !string.IsNullOrEmpty(item.Title) && !string.IsNullOrEmpty(text) && SPUrlUtility.IsProtocolAllowed(text))
					{
						list2.Add(new LinkData(item.Id, item.Title, text, item.MenuGroupId, item.Sequence));
					}
				}
			}
			LinkData[] array = list2.ToArray();
			long[] array2 = new long[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = array[j].SortKey;
			}
			SPUtility.StableSort(array2, array, Comparer<long>.Default);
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
		return FilterStaticSettingsLinks(spContext, spWeb, spList, webAbsoluteUrl);
	}

	public static string GenerateSignOutLink(string webAbsoluteUrl)
	{
		return SPUrlUtility.CombineUrl(webAbsoluteUrl, "/_layouts/15/SignOut.aspx");
	}

	public static string GenerateSignInLink(string serverRelativeUrl, string requestRawUrl)
	{
		return SPUtility.ConcatUrls(serverRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "Authenticate.aspx")) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(DeltaPage.RemoveDeltaQueryParameters(requestRawUrl));
	}

	private static LinkData CustomActionToLinkData(SPCustomActionElement action, SPWeb web, SPList list)
	{
		string url = SPCustomActionElement.ReplaceUrlTokens(action.UrlAction, web, list, null);
		return new LinkData(action.Id, action.Title, url, action.MenuGroupId, action.Sequence);
	}
}
