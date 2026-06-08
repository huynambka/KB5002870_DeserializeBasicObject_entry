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
	// Token: 0x02003582 RID: 13698
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ConfirmButton : FormButton
	{
		// Token: 0x1700A390 RID: 41872
		// (get) Token: 0x0601FDA5 RID: 130469 RVA: 0x00B0AC80 File Offset: 0x00B08E80
		// (set) Token: 0x0601FDA6 RID: 130470 RVA: 0x00B0ACD9 File Offset: 0x00B08ED9
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(base.ListItem);
				string text = ((base.Web.CurrentUser == null) ? string.Empty : circulationConfirmFields.GetConfirmCommand(base.Web.CurrentUser.ID));
				return !(text != "Confirm") && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601FDA7 RID: 130471 RVA: 0x00B0ACE4 File Offset: 0x00B08EE4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("CLToolbarButtonConfirm", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbcnf.gif";
				}
				base.OnClientClick = string.Concat(new object[]
				{
					"SubmitFormPost(\"",
					base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/CirculationConfirm.aspx"),
					"?List=",
					base.ListId.ToString("B", CultureInfo.InstalledUICulture),
					"&Cmd=Confirm&ID=",
					base.ItemId,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true)),
					"\")"
				});
			}
		}
	}
}
