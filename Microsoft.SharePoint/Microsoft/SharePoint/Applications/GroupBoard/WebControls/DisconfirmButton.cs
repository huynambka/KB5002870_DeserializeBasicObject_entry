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
	// Token: 0x02003583 RID: 13699
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DisconfirmButton : FormButton
	{
		// Token: 0x1700A391 RID: 41873
		// (get) Token: 0x0601FDA9 RID: 130473 RVA: 0x00B0ADF0 File Offset: 0x00B08FF0
		// (set) Token: 0x0601FDAA RID: 130474 RVA: 0x00B0AE49 File Offset: 0x00B09049
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(base.ListItem);
				string text = ((base.Web.CurrentUser == null) ? string.Empty : circulationConfirmFields.GetConfirmCommand(base.Web.CurrentUser.ID));
				return !(text != "Disconfirm") && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601FDAB RID: 130475 RVA: 0x00B0AE54 File Offset: 0x00B09054
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("CLToolbarButtonDisconfirm", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gbcnfd.gif";
				}
				base.OnClientClick = string.Concat(new object[]
				{
					"SubmitFormPost(\"",
					base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/CirculationConfirm.aspx"),
					"?List=",
					base.ListId.ToString("B", CultureInfo.InstalledUICulture),
					"&Cmd=Disconfirm&ID=",
					base.ItemId,
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true)),
					"\")"
				});
			}
		}
	}
}
