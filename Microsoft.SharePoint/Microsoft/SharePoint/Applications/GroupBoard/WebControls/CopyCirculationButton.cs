using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003584 RID: 13700
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CopyCirculationButton : FormButton
	{
		// Token: 0x1700A392 RID: 41874
		// (get) Token: 0x0601FDAD RID: 130477 RVA: 0x00B0AF60 File Offset: 0x00B09160
		// (set) Token: 0x0601FDAE RID: 130478 RVA: 0x00B0AFAF File Offset: 0x00B091AF
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return (base.List.BaseTemplate != SPListTemplateType.Circulation || !GroupBoardUtility.IsOfficialNotice(base.ListItem)) && (base.Web == null || base.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo)) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601FDAF RID: 130479 RVA: 0x00B0AFB8 File Offset: 0x00B091B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("CLToolbarButtonCopyCirculation", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/edititem.gif";
				}
				base.OnClientClick = string.Concat(new object[]
				{
					"SubmitFormPost(\"",
					base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/CirculationConfirm.aspx"),
					"?List=",
					base.ListId.ToString("B", CultureInfo.InstalledUICulture),
					"&Cmd=CopyCirculation&ID=",
					base.ItemId,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true)),
					"\")"
				});
			}
		}
	}
}
