using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200357F RID: 13695
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PersonalSettingsButton : FormButton
	{
		// Token: 0x1700A38D RID: 41869
		// (get) Token: 0x0601FD99 RID: 130457 RVA: 0x00B0A858 File Offset: 0x00B08A58
		// (set) Token: 0x0601FD9A RID: 130458 RVA: 0x00B0A8A5 File Offset: 0x00B08AA5
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "PersonalSetting", "1", StringComparison.OrdinalIgnoreCase) && (base.Web == null || base.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo)) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601FD9B RID: 130459 RVA: 0x00B0A8B0 File Offset: 0x00B08AB0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("WAToolbarButtonPersonalSettings", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbwapset.gif";
				}
				if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
				{
					base.NavigateUrl = string.Concat(new string[]
					{
						base.Web.Url,
						"/",
						base.List.Forms[PAGETYPE.PAGE_EDITFORM].Url,
						"?ID=",
						Convert.ToString(base.ItemId, CultureInfo.InvariantCulture),
						"&PersonalSetting=1"
					});
				}
			}
		}
	}
}
