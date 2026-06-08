using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200234D RID: 9037
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EnterFolderButton : FormButton
	{
		// Token: 0x170069A7 RID: 27047
		// (get) Token: 0x06016265 RID: 90725 RVA: 0x0087A5E1 File Offset: 0x008787E1
		// (set) Token: 0x06016266 RID: 90726 RVA: 0x0087A614 File Offset: 0x00878814
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.ControlMode != SPControlMode.New && this.ControlMode != SPControlMode.Invalid && base.ListItem != null && base.ListItem.FileSystemObjectType == SPFileSystemObjectType.Folder && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069A8 RID: 27048
		// (get) Token: 0x06016267 RID: 90727 RVA: 0x0087A61D File Offset: 0x0087881D
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOEnterFolder";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069A9 RID: 27049
		// (get) Token: 0x06016268 RID: 90728 RVA: 0x0087A633 File Offset: 0x00878833
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016269 RID: 90729 RVA: 0x0087A63C File Offset: 0x0087883C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEnterFolder", new object[0]));
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = "+";
				}
				if (string.IsNullOrEmpty(base.NavigateUrl))
				{
					base.NavigateUrl = (string)base.ListItem["FileRef"];
				}
				if (SPRequestParameterUtility.HasParameter(this.Context.Request, "IsDlg"))
				{
					base.OnClientClick = "window.frameElement.navigateParent(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.NavigateUrl) + "\"); return false;";
				}
			}
		}

		// Token: 0x0400E357 RID: 58199
		private string m_command = "Ribbon.ListForm.Display.Manage.EnterFolder";
	}
}
