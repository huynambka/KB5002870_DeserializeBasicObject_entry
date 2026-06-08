namespace Microsoft.SharePoint;

internal class SharingPerms
{
	internal struct PermNameDescMap
	{
		private SPBasePermissions basePerm;

		private string permName;

		private string permDesc;

		internal SPBasePermissions BasePerm => basePerm;

		internal string PermName => permName;

		internal string PermDesc => permDesc;

		internal PermNameDescMap(SPBasePermissions sptIn, string strNameRes, string strDescRes)
		{
			basePerm = sptIn;
			permName = strNameRes;
			permDesc = strDescRes;
		}
	}

	internal static PermNameDescMap[] permNameDesc = new PermNameDescMap[33]
	{
		new PermNameDescMap(SPBasePermissions.ManagePermissions, "perms_STR_MANAGE_PERMISSIONS_DISPLAY", "perms_STR_MANAGE_PERMISSIONS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ViewUsageData, "perms_STR_VIEW_USAGE_DATA_DISPLAY", "perms_STR_VIEW_USAGE_DATA_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ManageSubwebs, "perms_STR_MANAGE_SUBWEBS_DISPLAY", "perms_STR_MANAGE_SUBWEBS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ManageWeb, "perms_STR_MANAGE_WEB_DISPLAY", "perms_STR_MANAGE_WEB_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.AddAndCustomizePages, "perms_STR_ADD_AND_CUSTOMIZE_PAGES_DISPLAY", "perms_STR_ADD_AND_CUSTOMIZE_PAGES_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ManageLists, "perms_STR_MANAGE_LISTS_DISPLAY", "perms_STR_MANAGE_LISTS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ApplyThemeAndBorder, "perms_STR_APPLY_THEMES_AND_BORDERS_DISPLAY", "perms_STR_APPLY_THEMES_AND_BORDERS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ApplyStyleSheets, "perms_STR_APPLY_STYLE_SHEETS_DISPLAY", "perms_STR_APPLY_STYLE_SHEETS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.CancelCheckout, "perms_STR_CANCEL_CHECK_OUT_DISPLAY", "perms_STR_CANCEL_CHECK_OUT_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ManagePersonalViews, "perms_STR_MANAGE_PERSONAL_VIEWS_DISPLAY", "perms_STR_MANAGE_PERSONAL_VIEWS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.AddDelPrivateWebParts, "perms_STR_ADD_REM_PRIVATE_WEBPARTS_DISPLAY", "perms_STR_ADD_REM_PRIVATE_WEBPARTS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.UpdatePersonalWebParts, "perms_STR_UPDATE_PERSONAL_WEBPARTS_DISPLAY", "perms_STR_UPDATE_PERSONAL_WEBPARTS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.AddListItems, "perms_STR_ADD_ITEMS_DISPLAY", "perms_STR_ADD_ITEMS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.EditListItems, "perms_STR_EDIT_ITEMS_DISPLAY", "perms_STR_EDIT_ITEMS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.DeleteListItems, "perms_STR_DELETE_ITEMS_DISPLAY", "perms_STR_DELETE_ITEMS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.CreateGroups, "perms_STR_MANAGE_GROUPS_DISPLAY", "perms_STR_MANAGE_GROUPS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.BrowseDirectories, "perms_STR_BROWSE_DIRECTORIES_DISPLAY", "perms_STR_BROWSE_DIRECTORIES_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ViewListItems, "perms_STR_VIEW_ITEMS_DISPLAY", "perms_STR_VIEW_ITEMS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.CreateSSCSite, "perms_STR_CREATE_A_SITE_DISPLAY", "perms_STR_CREATE_A_SITE_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ViewPages, "perms_STR_VIEW_PAGES_DISPLAY", "perms_STR_VIEW_PAGES_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ApproveItems, "perms_STR_APPROVE_ITEMS_DISPLAY", "perms_STR_APPROVE_ITEMS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.EnumeratePermissions, "perms_STR_ENUMERATE_PERMISSIONS_DISPLAY", "perms_STR_ENUMERATE_PERMISSIONS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.OpenItems, "perms_STR_OPENITEMS_DISPLAY", "perms_STR_OPENITEMS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ViewVersions, "perms_STR_VIEWVERSIONS_DISPLAY", "perms_STR_VIEWVERSIONS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.DeleteVersions, "perms_STR_DELETEVERSIONS_DISPLAY", "perms_STR_DELETEVERSIONS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.BrowseUserInfo, "perms_STR_BROWSEUSERINFO_DISPLAY", "perms_STR_BROWSEUSERINFO_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.CreateAlerts, "perms_STR_CREATEALERTS_DISPLAY", "perms_STR_CREATEALERTS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ManageAlerts, "perms_STR_MANAGEALERTS_DISPLAY", "perms_STR_MANAGEALERTS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.ViewFormPages, "perms_STR_VIEW_FORM_PAGES_DISPLAY", "perms_STR_VIEW_FORM_PAGES_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.UseRemoteAPIs, "perms_STR_USE_REMOTEAPIS_DISPLAY", "perms_STR_USE_REMOTEAPIS_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.UseClientIntegration, "perms_STR_USE_CLIENT_INTEGRATION_DISPLAY", "perms_STR_USE_CLIENT_INTEGRATION_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.Open, "perms_STR_OPENWEB_DISPLAY", "perms_STR_OPENWEB_DESCRIPTION"),
		new PermNameDescMap(SPBasePermissions.EditMyUserInfo, "perms_STR_EDIT_MY_USERINFO_DISPLAY", "perms_STR_EDIT_MY_USERINFO_DESCRIPTION")
	};
}
