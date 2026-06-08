using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200357B RID: 13691
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CirculationEditItemButton : EditItemButton
	{
		// Token: 0x1700A388 RID: 41864
		// (get) Token: 0x0601FD89 RID: 130441 RVA: 0x00B0A43C File Offset: 0x00B0863C
		// (set) Token: 0x0601FD8A RID: 130442 RVA: 0x00B0A4B3 File Offset: 0x00B086B3
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (base.List.BaseTemplate == SPListTemplateType.Circulation && GroupBoardUtility.IsOfficialNotice(base.ListItem))
				{
					string text = (string)base.ListItem["Author"];
					int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.OrdinalIgnoreCase)), CultureInfo.InvariantCulture);
					int id = GroupBoardUtility.LogonUser.ID;
					if (num != id)
					{
						return false;
					}
				}
				return base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}
	}
}
