using System;
using System.Globalization;

namespace Microsoft.SharePoint.Deployment;

internal class SecurityCheck
{
	internal static bool DoesUserHavePermissions(SPSite site, object oAcl, SPBasePermissions perm)
	{
		return ((ulong)perm & site.Request.GetEffectiveRightsForCurrentUser(site.Url, oAcl, 0uL)) == (ulong)perm;
	}

	public static bool OnWebExport(DeploymentStreamingContext context, object oAcl)
	{
		bool flag = context.IsCurrentUserSiteAdminOrAuditor || DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ManageWeb);
		Log(flag, context, "OnWebExport");
		return flag;
	}

	public static bool OnWebExport(DeploymentStreamingContext context, SPWeb web)
	{
		bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
		Log(flag, context, "OnWebExport");
		return flag;
	}

	public static bool OnWebImport(ImportStreamingContext context, SPWeb parentWeb, SPWeb currentWeb)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || (!context.Settings.RetainObjectIdentity && (currentWeb?.DoesUserHavePermissions(SPBasePermissions.ManageWeb) ?? false));
		Log(flag, context, "OnWebImport");
		return flag;
	}

	public static bool OnFileExport(DeploymentStreamingContext context, SPWeb web, SPFile file)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || ((file.Item == null) ? web.DoesUserHavePermissions(SPBasePermissions.ViewPages) : file.Item.DoesUserHavePermissions(SPBasePermissions.ViewListItems));
		Log(flag, context, "OnFileExport");
		return flag;
	}

	public static bool OnFileExport(DeploymentStreamingContext context, object oAcl)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
		Log(flag, context, "OnFileExport");
		return flag;
	}

	public static bool OnFileImport(ImportStreamingContext context, bool bGhostFile, bool bFileExists, SPWeb web, SPListItem item)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || (!context.Settings.RetainObjectIdentity && ((!bFileExists || item == null) ? web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages) : item.DoesUserHavePermissions(SPBasePermissions.EditListItems)));
		Log(flag, context, "OnFileImport");
		return flag;
	}

	public static bool OnFolderExport(DeploymentStreamingContext context, SPWeb web, SPFolder folder)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || ((folder.Item == null) ? web.DoesUserHavePermissions(SPBasePermissions.ViewPages) : folder.Item.DoesUserHavePermissions(SPBasePermissions.ViewListItems));
		Log(flag, context, "OnFolderExport");
		return flag;
	}

	public static bool OnFolderExport(DeploymentStreamingContext context, object oAcl)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
		Log(flag, context, "OnFolderExport");
		return flag;
	}

	public static bool OnFolderImport(ImportStreamingContext context, SPWeb web, SPFolder folder)
	{
		bool flag = false;
		if (context.IsCurrentUserSiteAdminOrAuditor)
		{
			flag = true;
		}
		else if (context.Settings.RetainObjectIdentity)
		{
			flag = false;
		}
		else if (context.Settings.MigrationType == SPMigrationType.Copy && context.Settings.UserToken != null)
		{
			flag = true;
		}
		else
		{
			SPList sPList = null;
			if (folder != null)
			{
				Guid containingDocumentLibrary = folder.ContainingDocumentLibrary;
				if (!containingDocumentLibrary.Equals(Guid.Empty))
				{
					sPList = web.Lists[containingDocumentLibrary];
					if (sPList != null)
					{
						flag = sPList.DoesUserHavePermissions(SPBasePermissions.ManageLists);
					}
				}
			}
			if (sPList == null)
			{
				flag = web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
			}
		}
		Log(flag, context, "OnFolderImport");
		return flag;
	}

	public static bool OnListExport(DeploymentStreamingContext context, SPList list)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || list.DoesUserHavePermissions(SPBasePermissions.ViewListItems);
		Log(flag, context, "OnListExport");
		return flag;
	}

	public static bool OnListExport(DeploymentStreamingContext context, object oAcl)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
		Log(flag, context, "OnListExport");
		return flag;
	}

	public static bool OnListImport(ImportStreamingContext context, SPWeb web, SPList list)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || (!context.Settings.RetainObjectIdentity && (list?.DoesUserHavePermissions(SPBasePermissions.ManageLists) ?? web.DoesUserHavePermissions(SPBasePermissions.ManageLists)));
		Log(flag, context, "OnListImport");
		return flag;
	}

	public static bool OnListItemExport(DeploymentStreamingContext context, object oAcl)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
		Log(flag, context, "OnListItemExport");
		return flag;
	}

	public static bool OnListItemImport(ImportStreamingContext context, SPList list, SPListItem item)
	{
		bool flag = false;
		flag = (context.IsCurrentUserSiteAdminOrAuditor && context.HasAddAndCustomizePagesPermission) || (!context.Settings.RetainObjectIdentity && ((context.Settings.MigrationType == SPMigrationType.Copy && context.Settings.UserToken != null) || (item?.DoesUserHavePermissions(SPBasePermissions.EditListItems | SPBasePermissions.AddAndCustomizePages) ?? list.DoesUserHavePermissions(SPBasePermissions.AddListItems | SPBasePermissions.AddAndCustomizePages))));
		Log(flag, context, "OnListItemImport");
		return flag;
	}

	public static bool OnWebStructureExport(DeploymentStreamingContext context, SPWeb web)
	{
		bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
		Log(flag, context, "OnWebStructureExport");
		return flag;
	}

	public static bool OnWebStructureImport(DeploymentStreamingContext context, SPWeb web)
	{
		bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
		Log(flag, context, "OnWebStructureImport");
		return flag;
	}

	public static bool OnContentTypeExport(DeploymentStreamingContext context, SPWeb web)
	{
		bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
		Log(flag, context, "OnContentTypeExport");
		return flag;
	}

	public static bool OnContentTypeImport(DeploymentStreamingContext context, SPWeb web)
	{
		bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
		Log(flag, context, "OnContentTypeImport");
		return flag;
	}

	public static bool OnContentTypeImport(DeploymentStreamingContext context, SPList list)
	{
		bool flag = context.IsCurrentUserSiteAdminOrAuditor || list.DoesUserHavePermissions(SPBasePermissions.ManageLists);
		Log(flag, context, "OnContentTypeImport");
		return flag;
	}

	public static bool OnUserGroupExport(DeploymentStreamingContext context)
	{
		bool isCurrentUserSiteAdminOrAuditor = context.IsCurrentUserSiteAdminOrAuditor;
		Log(isCurrentUserSiteAdminOrAuditor, context, "OnUserGroupExport");
		return isCurrentUserSiteAdminOrAuditor;
	}

	public static bool OnUserGroupImport(DeploymentStreamingContext context)
	{
		bool isCurrentUserSiteAdminOrAuditor = context.IsCurrentUserSiteAdminOrAuditor;
		ImportStreamingContext importStreamingContext = context as ImportStreamingContext;
		isCurrentUserSiteAdminOrAuditor = isCurrentUserSiteAdminOrAuditor || (importStreamingContext != null && importStreamingContext.Settings.MigrationType == SPMigrationType.Copy && importStreamingContext.Settings.UserToken != null);
		Log(isCurrentUserSiteAdminOrAuditor, context, "OnUserGroupImport");
		return isCurrentUserSiteAdminOrAuditor;
	}

	public static bool OnRoleExport(DeploymentStreamingContext context, SPWeb web)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
		Log(flag, context, "OnRoleExport");
		return flag;
	}

	public static bool OnRoleImport(DeploymentStreamingContext context, SPWeb web)
	{
		bool flag = false;
		flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
		Log(flag, context, "OnRoleImport");
		return flag;
	}

	public static void Log(bool bResult, DeploymentStreamingContext context, string strFunctionName)
	{
		if (!bResult)
		{
			context.ObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Debug, string.Format(CultureInfo.InvariantCulture, "Security check failed in ") + strFunctionName);
		}
	}
}
