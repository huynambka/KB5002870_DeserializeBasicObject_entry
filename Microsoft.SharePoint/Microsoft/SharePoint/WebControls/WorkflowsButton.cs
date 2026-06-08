using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200234F RID: 9039
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WorkflowsButton : FormButton
	{
		// Token: 0x170069AC RID: 27052
		// (get) Token: 0x0601626F RID: 90735 RVA: 0x0087A964 File Offset: 0x00878B64
		// (set) Token: 0x06016270 RID: 90736 RVA: 0x0087A9BC File Offset: 0x00878BBC
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				try
				{
					if (base.ListItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
					{
						return false;
					}
				}
				catch
				{
				}
				return !base.List.HasExternalDataSource && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069AD RID: 27053
		// (get) Token: 0x06016271 RID: 90737 RVA: 0x0087A9C5 File Offset: 0x00878BC5
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016272 RID: 90738 RVA: 0x0087A9D0 File Offset: 0x00878BD0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextStartWorkflow", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					if (SPUtility.ContextCompatibilityLevel >= 15)
					{
						base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/workflows.png");
					}
					else
					{
						base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/workflows.gif");
					}
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextStartWorkflowAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.NavigateUrl))
				{
					string text = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
					base.NavigateUrl = string.Concat(new string[]
					{
						base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/Workflow.aspx?ID="),
						SPHttpUtility.UrlKeyValueEncode(text),
						"&List=",
						base.List.ID.ToString(),
						"&Source=",
						SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true))
					});
				}
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			base.PermissionMode = PermissionMode.Any;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.EditListItems;
			}
		}

		// Token: 0x0400E359 RID: 58201
		private string m_command = "Ribbon.ListForm.Display.Manage.Workflows";
	}
}
