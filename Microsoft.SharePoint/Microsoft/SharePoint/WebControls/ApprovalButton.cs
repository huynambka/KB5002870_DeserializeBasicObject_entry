using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002358 RID: 9048
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ApprovalButton : FormButton
	{
		// Token: 0x170069B9 RID: 27065
		// (get) Token: 0x0601629B RID: 90779 RVA: 0x0087BBDC File Offset: 0x00879DDC
		// (set) Token: 0x0601629C RID: 90780 RVA: 0x0087BC11 File Offset: 0x00879E11
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.ControlMode == SPControlMode.Display && base.List != null && base.List.EnableModeration && !SPUtility.IsCheckedOut(base.Item) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069BA RID: 27066
		// (get) Token: 0x0601629D RID: 90781 RVA: 0x0087BC1A File Offset: 0x00879E1A
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOAppDenyItem";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069BB RID: 27067
		// (get) Token: 0x0601629E RID: 90782 RVA: 0x0087BC30 File Offset: 0x00879E30
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x0601629F RID: 90783 RVA: 0x0087BC38 File Offset: 0x00879E38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextApproveRejectItem", new object[0]));
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextApproveRejectItemAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.NavigateUrl) && base.List != null)
				{
					string text = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
					base.NavigateUrl = string.Concat(new string[]
					{
						base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/approve.aspx?List="),
						base.ListIdForUrlKeyValue,
						"&ID=",
						SPHttpUtility.UrlKeyValueEncode(text),
						"&Source=",
						SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true))
					});
				}
				base.PermissionContext = PermissionContext.CurrentItem;
				if (base.Permissions == SPBasePermissions.EmptyMask)
				{
					base.Permissions = SPBasePermissions.ApproveItems;
				}
			}
		}

		// Token: 0x0400E363 RID: 58211
		private string m_command = "Ribbon.ListForm.Display.Manage.ApproveReject";
	}
}
