using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.35.0")]
internal class EnsureEditRole : SPSiteWssAction
{
	public override string Description => "Upgrade action that creates the Edit role if not present.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2488137u, "Checking for the presence of the Edit role");
		SPWeb rootWeb = base.Site.RootWeb;
		SPRoleDefinitionCollection roleDefinitions = rootWeb.RoleDefinitions;
		bool flag = false;
		string text = SPResource.GetString(rootWeb.UICulture, "EditRole");
		string description = SPResource.GetString(rootWeb.UICulture, "EditRoleDesc");
		foreach (SPRoleDefinition item in roleDefinitions)
		{
			if (item.Type == SPRoleType.Editor || string.Compare(text, item.Name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			base.Log.InfoTag(2488138u, "Adding the Edit role");
			try
			{
				SPRoleDefinition role = new SPRoleDefinition(roleDefinitions, rootWeb, -1, text, description, hidden: false, 48, SPRoleType.Editor, SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ManageLists | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo, -1);
				rootWeb.RoleDefinitions.AddInternal(role);
				return;
			}
			catch (Exception ex)
			{
				base.Log.WarningTag(2488139u, "Failed to add Editor role to site: {0}\r\nSite Url: {1} with error {2}\nThis may be fixed by SPWeb.RecreateMissingDefaultRoleDefinitions", base.Site.RootWeb.Name, base.Site.Url, ex);
				return;
			}
		}
		base.Log.InfoTag(2488140u, "Edit role found; no action required");
	}
}
