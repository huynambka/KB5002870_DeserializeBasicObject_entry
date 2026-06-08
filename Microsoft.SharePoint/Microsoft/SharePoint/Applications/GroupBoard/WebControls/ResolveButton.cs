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
	// Token: 0x02003580 RID: 13696
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ResolveButton : FormButton
	{
		// Token: 0x1700A38E RID: 41870
		// (get) Token: 0x0601FD9D RID: 130461 RVA: 0x00B0A9A0 File Offset: 0x00B08BA0
		// (set) Token: 0x0601FD9E RID: 130462 RVA: 0x00B0A9F9 File Offset: 0x00B08BF9
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(base.ListItem);
				string text = ((base.Web.CurrentUser == null) ? string.Empty : calltrackConfirmFields.GetResolveCommand(base.Web.CurrentUser.ID));
				return !(text != "Resolve") && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601FD9F RID: 130463 RVA: 0x00B0AA04 File Offset: 0x00B08C04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("CTToolbarButtonMarkAsResolved", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbmrk.gif";
				}
				base.OnClientClick = string.Concat(new object[]
				{
					"SubmitFormPost(\"",
					base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/CalltrackMark.aspx"),
					"?List=",
					base.ListId.ToString("B", CultureInfo.InstalledUICulture),
					"&Cmd=Resolve&ID=",
					base.ItemId,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true)),
					"\")"
				});
			}
		}
	}
}
