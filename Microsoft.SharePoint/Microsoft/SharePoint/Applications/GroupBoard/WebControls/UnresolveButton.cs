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
	// Token: 0x02003581 RID: 13697
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UnresolveButton : FormButton
	{
		// Token: 0x1700A38F RID: 41871
		// (get) Token: 0x0601FDA1 RID: 130465 RVA: 0x00B0AB10 File Offset: 0x00B08D10
		// (set) Token: 0x0601FDA2 RID: 130466 RVA: 0x00B0AB69 File Offset: 0x00B08D69
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(base.ListItem);
				string text = ((base.Web.CurrentUser == null) ? string.Empty : calltrackConfirmFields.GetResolveCommand(base.Web.CurrentUser.ID));
				return !(text != "Unresolve") && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601FDA3 RID: 130467 RVA: 0x00B0AB74 File Offset: 0x00B08D74
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("CTToolbarButtonMarkAsUnresolved", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbmrkd.gif";
				}
				base.OnClientClick = string.Concat(new object[]
				{
					"SubmitFormPost(\"",
					base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/CalltrackMark.aspx"),
					"?List=",
					base.ListId.ToString("B", CultureInfo.InstalledUICulture),
					"&Cmd=Unresolve&ID=",
					base.ItemId,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true)),
					"\")"
				});
			}
		}
	}
}
