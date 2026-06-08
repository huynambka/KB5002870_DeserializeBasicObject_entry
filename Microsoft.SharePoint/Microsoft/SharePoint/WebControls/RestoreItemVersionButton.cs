using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002345 RID: 9029
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RestoreItemVersionButton : FormButton
	{
		// Token: 0x1700699D RID: 27037
		// (get) Token: 0x06016245 RID: 90693 RVA: 0x0087902B File Offset: 0x0087722B
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIORestoreItemVersion";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x1700699E RID: 27038
		// (get) Token: 0x06016246 RID: 90694 RVA: 0x00879041 File Offset: 0x00877241
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016247 RID: 90695 RVA: 0x0087904C File Offset: 0x0087724C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("RestoreThisVersion", new object[0]));
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("RestoreThisVersionAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.OnClientClick))
			{
				base.OnClientClick = "return RestoreItemVersionConfirmation();";
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.EditListItems;
			}
		}

		// Token: 0x06016248 RID: 90696 RVA: 0x008790DC File Offset: 0x008772DC
		protected override void OnClick(EventArgs e)
		{
			this.RestoreItemVersion();
		}

		// Token: 0x06016249 RID: 90697 RVA: 0x008790E4 File Offset: 0x008772E4
		protected virtual void RestoreItemVersion()
		{
			if (base.ItemContext != null && !base.ItemContext.IsCurrentItemVersion)
			{
				bool flag = base.ItemContext.File != null && (base.ItemContext.ListItem == null || base.ItemContext.File.InDocumentLibrary);
				if (flag)
				{
					base.ItemContext.File.Versions.RestoreByID(base.ItemContext.ItemVersion);
				}
				else
				{
					base.ItemContext.ListItem.Versions.RestoreByID(base.ItemContext.ItemVersion);
				}
			}
			string text;
			if (base.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				text = SPResourcePath.GetDecodedUrlOrDefault(base.ListItem.File.ServerRelativePath);
			}
			else
			{
				string defaultViewUrl = base.List.DefaultViewUrl;
				text = string.Concat(new string[]
				{
					base.Web.Site.MakeFullUrl(base.List.ParentWebUrl),
					"/",
					SPUtility.ContextLayoutsFolder,
					"/versions.aspx?list=",
					base.ListIdForUrlKeyValue,
					"&FileName=",
					SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"]),
					"&Id=",
					SPHttpUtility.UrlKeyValueEncode(base.Item.ID.ToString(CultureInfo.InvariantCulture)),
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(base.List.ParentWeb.Site.MakeFullUrl(defaultViewUrl))
				});
				if (SPRequestParameterUtility.HasParameter(this.Context.Request, "IsDlg"))
				{
					text += "&IsDlg=1";
				}
			}
			this.Context.Response.Redirect(text);
		}

		// Token: 0x0400E355 RID: 58197
		private string m_command = "Ribbon.ListForm.Display.Manage.RestoreItemVersion";
	}
}
