using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200324B RID: 12875
	[TargetSchemaVersion("15.0.35.0")]
	internal class EnsureEditRole : SPSiteWssAction
	{
		// Token: 0x17009DD6 RID: 40406
		// (get) Token: 0x0601E8FC RID: 125180 RVA: 0x00A86454 File Offset: 0x00A84654
		public override string Description
		{
			get
			{
				return "Upgrade action that creates the Edit role if not present.";
			}
		}

		// Token: 0x0601E8FD RID: 125181 RVA: 0x00A8645C File Offset: 0x00A8465C
		public override void Upgrade()
		{
			base.Log.InfoTag(2488137U, "Checking for the presence of the Edit role");
			SPWeb rootWeb = base.Site.RootWeb;
			SPRoleDefinitionCollection roleDefinitions = rootWeb.RoleDefinitions;
			bool flag = false;
			string @string = SPResource.GetString(rootWeb.UICulture, "EditRole", new object[0]);
			string string2 = SPResource.GetString(rootWeb.UICulture, "EditRoleDesc", new object[0]);
			foreach (object obj in roleDefinitions)
			{
				SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
				if (sproleDefinition.Type == SPRoleType.Editor || string.Compare(@string, sproleDefinition.Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				base.Log.InfoTag(2488138U, "Adding the Edit role");
				try
				{
					SPRoleDefinition sproleDefinition2 = new SPRoleDefinition(roleDefinitions, rootWeb, -1, @string, string2, false, 48, SPRoleType.Editor, SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.DeleteVersions | SPBasePermissions.ManagePersonalViews | SPBasePermissions.ManageLists | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.AddDelPrivateWebParts | SPBasePermissions.UpdatePersonalWebParts | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts | SPBasePermissions.EditMyUserInfo, -1);
					rootWeb.RoleDefinitions.AddInternal(sproleDefinition2);
					return;
				}
				catch (Exception ex)
				{
					base.Log.WarningTag(2488139U, "Failed to add Editor role to site: {0}\r\nSite Url: {1} with error {2}\nThis may be fixed by SPWeb.RecreateMissingDefaultRoleDefinitions", new object[]
					{
						base.Site.RootWeb.Name,
						base.Site.Url,
						ex
					});
					return;
				}
			}
			base.Log.InfoTag(2488140U, "Edit role found; no action required");
		}
	}
}
