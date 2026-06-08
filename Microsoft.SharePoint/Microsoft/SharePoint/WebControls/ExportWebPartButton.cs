using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002362 RID: 9058
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ExportWebPartButton : FormButton
	{
		// Token: 0x170069D6 RID: 27094
		// (get) Token: 0x060162D7 RID: 90839 RVA: 0x0087CE9A File Offset: 0x0087B09A
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOExport";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069D7 RID: 27095
		// (get) Token: 0x060162D8 RID: 90840 RVA: 0x0087CEB0 File Offset: 0x0087B0B0
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x060162D9 RID: 90841 RVA: 0x0087CEB8 File Offset: 0x0087B0B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextExportWebPart", new object[0]));
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("ButtonTextExportWebPartAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/tbsprsht.gif");
			}
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl("_vti_bin/expurlwp.aspx?FileName=") + SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileLeafRef"]);
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.ViewListItems;
			}
		}

		// Token: 0x0400E36D RID: 58221
		private string m_command = "Ribbon.DocLibListForm.Edit.Actions.ExportWebPart";
	}
}
