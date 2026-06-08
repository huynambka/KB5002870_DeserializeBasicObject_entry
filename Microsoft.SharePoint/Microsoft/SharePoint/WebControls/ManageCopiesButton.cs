using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200235F RID: 9055
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ManageCopiesButton : FormButton
	{
		// Token: 0x170069CE RID: 27086
		// (get) Token: 0x060162C5 RID: 90821 RVA: 0x0087C6F0 File Offset: 0x0087A8F0
		// (set) Token: 0x060162C6 RID: 90822 RVA: 0x0087C747 File Offset: 0x0087A947
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				SPListTemplateType baseTemplate = base.List.BaseTemplate;
				return !base.ItemContext.FormContext.IsFolder && (baseTemplate == SPListTemplateType.DocumentLibrary || baseTemplate == SPListTemplateType.PictureLibrary || baseTemplate == SPListTemplateType.DataConnectionLibrary || baseTemplate == SPListTemplateType.XMLForm) && !base.List.HasExternalDataSource && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069CF RID: 27087
		// (get) Token: 0x060162C7 RID: 90823 RVA: 0x0087C750 File Offset: 0x0087A950
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x060162C8 RID: 90824 RVA: 0x0087C758 File Offset: 0x0087A958
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (!base.List.HasExternalDataSource)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextManageCopies", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/manageCopies.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextManageCopiesAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.NavigateUrl))
				{
					base.NavigateUrl = "javascript:";
				}
				if (string.IsNullOrEmpty(base.OnClientClick) && !base.InDesign)
				{
					base.OnClientClick = string.Concat(new string[]
					{
						"javascript:CoreInvoke('NavigateToManageCopiesPage','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Url),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"])),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode((string)base.Item["FSObjType"]),
						"');return false;"
					});
				}
				base.PermissionContext = PermissionContext.CurrentFolder;
				if (base.Permissions == SPBasePermissions.EmptyMask)
				{
					base.Permissions = SPBasePermissions.EditListItems;
				}
			}
			base.OnLoad(e);
		}

		// Token: 0x0400E36A RID: 58218
		private string m_command = "Ribbon.ListForm.Display.Manage.ManageCopies";
	}
}
