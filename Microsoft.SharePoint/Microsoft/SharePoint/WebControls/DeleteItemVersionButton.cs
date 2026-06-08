using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002344 RID: 9028
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DeleteItemVersionButton : FormButton
	{
		// Token: 0x1700699B RID: 27035
		// (get) Token: 0x0601623F RID: 90687 RVA: 0x00878C7F File Offset: 0x00876E7F
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIODeleteItemVersion";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x1700699C RID: 27036
		// (get) Token: 0x06016240 RID: 90688 RVA: 0x00878C95 File Offset: 0x00876E95
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016241 RID: 90689 RVA: 0x00878CA0 File Offset: 0x00876EA0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("DeleteThisVersion", new object[0]));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/delitem.gif");
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("DeleteThisVersionAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.OnClientClick))
			{
				if (base.Web.Site.WebApplication.RecycleBinEnabled && !((SPListItem)base.Item).ListItems.HasExternalDataSource)
				{
					base.OnClientClick = "return DeleteItemVersionConfirmation(1);";
				}
				else
				{
					base.OnClientClick = "return DeleteItemVersionConfirmation(0);";
				}
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.DeleteVersions;
			}
		}

		// Token: 0x06016242 RID: 90690 RVA: 0x00878D9B File Offset: 0x00876F9B
		protected override void OnClick(EventArgs e)
		{
			this.DeleteItemVersion();
		}

		// Token: 0x06016243 RID: 90691 RVA: 0x00878DA4 File Offset: 0x00876FA4
		protected virtual void DeleteItemVersion()
		{
			if (base.ItemContext != null && !base.ItemContext.IsCurrentItemVersion)
			{
				bool flag = base.ItemContext.File != null && (base.ItemContext.ListItem == null || base.ItemContext.File.InDocumentLibrary);
				bool flag2 = base.ItemContext.List.ParentWeb.Site.WebApplication.RecycleBinEnabled && !((SPListItem)base.Item).ListItems.HasExternalDataSource;
				if (flag)
				{
					if (flag2)
					{
						base.ItemContext.File.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Recycle();
					}
					else
					{
						base.ItemContext.File.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Delete();
					}
				}
				else if (flag2)
				{
					base.ItemContext.ListItem.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Recycle();
				}
				else
				{
					base.ItemContext.ListItem.Versions.GetVersionFromID(base.ItemContext.ItemVersion).Delete();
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

		// Token: 0x0400E354 RID: 58196
		private string m_command = "Ribbon.ListForm.Display.Manage.DeleteItemVersion";
	}
}
