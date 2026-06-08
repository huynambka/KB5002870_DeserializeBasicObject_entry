using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200235E RID: 9054
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ManagePermissionsButton : FormButton
	{
		// Token: 0x170069CC RID: 27084
		// (get) Token: 0x060162C1 RID: 90817 RVA: 0x0087C411 File Offset: 0x0087A611
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOPermissions";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069CD RID: 27085
		// (get) Token: 0x060162C2 RID: 90818 RVA: 0x0087C427 File Offset: 0x0087A627
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x060162C3 RID: 90819 RVA: 0x0087C430 File Offset: 0x0087A630
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (base.List.HasExternalDataSource)
			{
				base.Visible = false;
				return;
			}
			if (string.IsNullOrEmpty(base.OnClientClick))
			{
				string text;
				if (!base.InDesign && base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID))
				{
					if (base.ListItem.IsInstanceId || base.ListItem.IsExceptionId || base.ListItem.IsDeletedExceptionId)
					{
						base.Visible = false;
						return;
					}
					text = base.ListItem.RecurrenceID;
				}
				else
				{
					text = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
					if (SPUtility.IsExceptionID(text) || SPUtility.IsInstanceID(text))
					{
						base.Visible = false;
						return;
					}
				}
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					string text2 = "javascript:EnsureScriptFunc('sharing.js', 'DisplaySharedWithDialog', function () {{ DisplaySharedWithDialogCore('{0}','{1}','{2}',{3},{4},'{5}','{6}');}});return false;";
					base.OnClientClick = string.Format(CultureInfo.InvariantCulture, text2, new object[]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)),
						base.ListIdForUrlKeyValue,
						SPHttpUtility.UrlKeyValueEncode(text),
						"false",
						"false",
						(int)base.ListItem.FileSystemObjectType,
						base.ListItem.ContentType
					});
				}
				else
				{
					base.OnClientClick = string.Concat(new string[]
					{
						"javascript:CoreInvoke('NavigateToManagePermsPageEx','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)),
						"','",
						base.ListIdForUrlKeyValue,
						"', ",
						SPHttpUtility.UrlKeyValueEncode(text),
						", ",
						base.ItemContext.IsPopUI ? "true" : "false",
						");return false;"
					});
				}
			}
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextManagePermissions", new object[0]));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/manageperm.gif");
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("ButtonTextManagePermissionsAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				base.NavigateUrl = "javascript:";
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			base.PermissionMode = PermissionMode.Any;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					base.Permissions = SPBasePermissions.ViewPages;
					return;
				}
				base.Permissions = SPBasePermissions.EnumeratePermissions;
			}
		}

		// Token: 0x0400E369 RID: 58217
		private string m_command = "Ribbon.ListForm.Display.Manage.ManagePermissions";
	}
}
