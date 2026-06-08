using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011D2 RID: 4562
	internal class SharingPerms
	{
		// Token: 0x04006B16 RID: 27414
		internal static SharingPerms.PermNameDescMap[] permNameDesc = new SharingPerms.PermNameDescMap[]
		{
			new SharingPerms.PermNameDescMap(SPBasePermissions.ManagePermissions, "perms_STR_MANAGE_PERMISSIONS_DISPLAY", "perms_STR_MANAGE_PERMISSIONS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ViewUsageData, "perms_STR_VIEW_USAGE_DATA_DISPLAY", "perms_STR_VIEW_USAGE_DATA_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ManageSubwebs, "perms_STR_MANAGE_SUBWEBS_DISPLAY", "perms_STR_MANAGE_SUBWEBS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ManageWeb, "perms_STR_MANAGE_WEB_DISPLAY", "perms_STR_MANAGE_WEB_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.AddAndCustomizePages, "perms_STR_ADD_AND_CUSTOMIZE_PAGES_DISPLAY", "perms_STR_ADD_AND_CUSTOMIZE_PAGES_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ManageLists, "perms_STR_MANAGE_LISTS_DISPLAY", "perms_STR_MANAGE_LISTS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ApplyThemeAndBorder, "perms_STR_APPLY_THEMES_AND_BORDERS_DISPLAY", "perms_STR_APPLY_THEMES_AND_BORDERS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ApplyStyleSheets, "perms_STR_APPLY_STYLE_SHEETS_DISPLAY", "perms_STR_APPLY_STYLE_SHEETS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.CancelCheckout, "perms_STR_CANCEL_CHECK_OUT_DISPLAY", "perms_STR_CANCEL_CHECK_OUT_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ManagePersonalViews, "perms_STR_MANAGE_PERSONAL_VIEWS_DISPLAY", "perms_STR_MANAGE_PERSONAL_VIEWS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.AddDelPrivateWebParts, "perms_STR_ADD_REM_PRIVATE_WEBPARTS_DISPLAY", "perms_STR_ADD_REM_PRIVATE_WEBPARTS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.UpdatePersonalWebParts, "perms_STR_UPDATE_PERSONAL_WEBPARTS_DISPLAY", "perms_STR_UPDATE_PERSONAL_WEBPARTS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.AddListItems, "perms_STR_ADD_ITEMS_DISPLAY", "perms_STR_ADD_ITEMS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.EditListItems, "perms_STR_EDIT_ITEMS_DISPLAY", "perms_STR_EDIT_ITEMS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.DeleteListItems, "perms_STR_DELETE_ITEMS_DISPLAY", "perms_STR_DELETE_ITEMS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.CreateGroups, "perms_STR_MANAGE_GROUPS_DISPLAY", "perms_STR_MANAGE_GROUPS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.BrowseDirectories, "perms_STR_BROWSE_DIRECTORIES_DISPLAY", "perms_STR_BROWSE_DIRECTORIES_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ViewListItems, "perms_STR_VIEW_ITEMS_DISPLAY", "perms_STR_VIEW_ITEMS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.CreateSSCSite, "perms_STR_CREATE_A_SITE_DISPLAY", "perms_STR_CREATE_A_SITE_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ViewPages, "perms_STR_VIEW_PAGES_DISPLAY", "perms_STR_VIEW_PAGES_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ApproveItems, "perms_STR_APPROVE_ITEMS_DISPLAY", "perms_STR_APPROVE_ITEMS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.EnumeratePermissions, "perms_STR_ENUMERATE_PERMISSIONS_DISPLAY", "perms_STR_ENUMERATE_PERMISSIONS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.OpenItems, "perms_STR_OPENITEMS_DISPLAY", "perms_STR_OPENITEMS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ViewVersions, "perms_STR_VIEWVERSIONS_DISPLAY", "perms_STR_VIEWVERSIONS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.DeleteVersions, "perms_STR_DELETEVERSIONS_DISPLAY", "perms_STR_DELETEVERSIONS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.BrowseUserInfo, "perms_STR_BROWSEUSERINFO_DISPLAY", "perms_STR_BROWSEUSERINFO_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.CreateAlerts, "perms_STR_CREATEALERTS_DISPLAY", "perms_STR_CREATEALERTS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ManageAlerts, "perms_STR_MANAGEALERTS_DISPLAY", "perms_STR_MANAGEALERTS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.ViewFormPages, "perms_STR_VIEW_FORM_PAGES_DISPLAY", "perms_STR_VIEW_FORM_PAGES_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.UseRemoteAPIs, "perms_STR_USE_REMOTEAPIS_DISPLAY", "perms_STR_USE_REMOTEAPIS_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.UseClientIntegration, "perms_STR_USE_CLIENT_INTEGRATION_DISPLAY", "perms_STR_USE_CLIENT_INTEGRATION_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.Open, "perms_STR_OPENWEB_DISPLAY", "perms_STR_OPENWEB_DESCRIPTION"),
			new SharingPerms.PermNameDescMap(SPBasePermissions.EditMyUserInfo, "perms_STR_EDIT_MY_USERINFO_DISPLAY", "perms_STR_EDIT_MY_USERINFO_DESCRIPTION")
		};

		// Token: 0x020011D3 RID: 4563
		internal struct PermNameDescMap
		{
			// Token: 0x0600B661 RID: 46689 RVA: 0x004937F1 File Offset: 0x004919F1
			internal PermNameDescMap(SPBasePermissions sptIn, string strNameRes, string strDescRes)
			{
				this.basePerm = sptIn;
				this.permName = strNameRes;
				this.permDesc = strDescRes;
			}

			// Token: 0x170036EE RID: 14062
			// (get) Token: 0x0600B662 RID: 46690 RVA: 0x00493808 File Offset: 0x00491A08
			internal SPBasePermissions BasePerm
			{
				get
				{
					return this.basePerm;
				}
			}

			// Token: 0x170036EF RID: 14063
			// (get) Token: 0x0600B663 RID: 46691 RVA: 0x00493810 File Offset: 0x00491A10
			internal string PermName
			{
				get
				{
					return this.permName;
				}
			}

			// Token: 0x170036F0 RID: 14064
			// (get) Token: 0x0600B664 RID: 46692 RVA: 0x00493818 File Offset: 0x00491A18
			internal string PermDesc
			{
				get
				{
					return this.permDesc;
				}
			}

			// Token: 0x04006B17 RID: 27415
			private SPBasePermissions basePerm;

			// Token: 0x04006B18 RID: 27416
			private string permName;

			// Token: 0x04006B19 RID: 27417
			private string permDesc;
		}
	}
}
