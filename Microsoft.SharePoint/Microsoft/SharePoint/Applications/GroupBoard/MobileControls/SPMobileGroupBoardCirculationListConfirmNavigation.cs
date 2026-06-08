using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034E9 RID: 13545
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileGroupBoardCirculationListConfirmNavigation : SPMobileCancelNavigation
	{
		// Token: 0x1700A281 RID: 41601
		// (get) Token: 0x0601F965 RID: 129381 RVA: 0x00AF6F24 File Offset: 0x00AF5124
		protected string Command
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Command))
				{
					CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(this.ListItem);
					this.m_Command = circulationConfirmFields.GetConfirmCommand(this.Web.CurrentUser.ID);
				}
				return this.m_Command;
			}
		}

		// Token: 0x1700A282 RID: 41602
		// (get) Token: 0x0601F966 RID: 129382 RVA: 0x00AF6F6C File Offset: 0x00AF516C
		internal string ConfirmCmdString
		{
			get
			{
				return "Confirm";
			}
		}

		// Token: 0x1700A283 RID: 41603
		// (get) Token: 0x0601F967 RID: 129383 RVA: 0x00AF6F73 File Offset: 0x00AF5173
		internal string DisconfirmCmdString
		{
			get
			{
				return "Disconfirm";
			}
		}

		// Token: 0x1700A284 RID: 41604
		// (get) Token: 0x0601F968 RID: 129384 RVA: 0x00AF6F7A File Offset: 0x00AF517A
		public override string Text
		{
			get
			{
				if (!(this.Command == this.DisconfirmCmdString))
				{
					return SPResource.GetString("CLToolbarButtonConfirm", new object[0]);
				}
				return SPResource.GetString("CLToolbarButtonDisconfirm", new object[0]);
			}
		}

		// Token: 0x1700A285 RID: 41605
		// (get) Token: 0x0601F969 RID: 129385 RVA: 0x00AF6FB0 File Offset: 0x00AF51B0
		protected override bool DisplayNavigation
		{
			get
			{
				return !string.IsNullOrEmpty(this.Command) && this.AllowEdit(this.ListItem);
			}
		}

		// Token: 0x0601F96A RID: 129386 RVA: 0x00AF6FCD File Offset: 0x00AF51CD
		protected override void OnClick(object sender, EventArgs e)
		{
			this.UpdateConfirmation(this.Command);
			base.OnClick(sender, e);
		}

		// Token: 0x0601F96B RID: 129387 RVA: 0x00AF6FE4 File Offset: 0x00AF51E4
		protected virtual void UpdateConfirmation(string stCmd)
		{
			if (string.IsNullOrEmpty(stCmd) || this.Web == null || this.Web.CurrentUser == null)
			{
				return;
			}
			CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(this.ListItem);
			if (stCmd == this.ConfirmCmdString)
			{
				circulationConfirmFields.Confirm(this.Web.CurrentUser);
			}
			else
			{
				circulationConfirmFields.Disconfirm(this.Web.CurrentUser);
			}
			this.ListItem.SystemUpdate();
		}

		// Token: 0x04019E09 RID: 105993
		private string m_Command = string.Empty;
	}
}
