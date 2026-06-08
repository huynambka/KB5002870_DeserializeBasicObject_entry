using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003585 RID: 13701
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TimeCardSettingsMenu : ToolBarMenuButton
	{
		// Token: 0x1700A393 RID: 41875
		// (get) Token: 0x0601FDB1 RID: 130481 RVA: 0x00B0B0C4 File Offset: 0x00B092C4
		public override string Text
		{
			get
			{
				return SPHttpUtility.NoEncode(SPResource.GetString("ToolBarSettingsMenu", new object[0]));
			}
		}

		// Token: 0x1700A394 RID: 41876
		// (get) Token: 0x0601FDB2 RID: 130482 RVA: 0x00B0B0DB File Offset: 0x00B092DB
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardTimeCardSettingsMenu";
			}
		}

		// Token: 0x0601FDB3 RID: 130483 RVA: 0x00B0B0E4 File Offset: 0x00B092E4
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void SetMenuItemProperties()
		{
			base.MenuTemplateControl.LargeIconMode = true;
			MenuItemTemplate menuItem = base.GetMenuItem("TimeCardSettings");
			if (menuItem != null)
			{
				string text = string.Concat(new string[]
				{
					base.WebLayoutsPath,
					"TimecardSettings.aspx?List=",
					base.ListIdForUrlKeyValue,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(this.Web.Site.MakeFullUrl(SPUtility.OriginalServerRelativeRequestUrl))
				});
				menuItem.ClientOnClickNavigateUrl = text;
			}
			base.MenuControl.ID = "GroupBoardTimeCardSettingsMenu";
		}
	}
}
