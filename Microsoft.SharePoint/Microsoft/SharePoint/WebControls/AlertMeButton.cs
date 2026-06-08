using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200235D RID: 9053
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AlertMeButton : FormButton
	{
		// Token: 0x170069CA RID: 27082
		// (get) Token: 0x060162BD RID: 90813 RVA: 0x0087C282 File Offset: 0x0087A482
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidSubscribeButton";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069CB RID: 27083
		// (get) Token: 0x060162BE RID: 90814 RVA: 0x0087C298 File Offset: 0x0087A498
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x060162BF RID: 90815 RVA: 0x0087C2A0 File Offset: 0x0087A4A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (base.List.HasExternalDataSource)
			{
				base.Visible = false;
				return;
			}
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextAlertMe", new object[0]));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/alertme.png");
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("ButtonTextAlertMeAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				string text = (SPRibbon.ToolbarRibbonAdapterDataRenderingOnly ? SPRibbon.OriginalServerRelativeRequestUrl : this.RedirectUrl);
				string text2 = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
				base.NavigateUrl = string.Concat(new string[]
				{
					base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/SubNew.aspx?List="),
					base.ListIdForUrlKeyValue,
					"&ID=",
					SPHttpUtility.UrlKeyValueEncode(text2),
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(text, true))
				});
			}
			base.PermissionContext = PermissionContext.CurrentSite;
			base.PermissionMode = PermissionMode.Any;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.CreateAlerts;
			}
		}

		// Token: 0x0400E368 RID: 58216
		private string m_command = "Ribbon.ListForm.Display.Manage.Alert";
	}
}
