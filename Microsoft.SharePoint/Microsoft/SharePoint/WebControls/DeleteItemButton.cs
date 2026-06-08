using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200233F RID: 9023
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DeleteItemButton : FormButton
	{
		// Token: 0x17006993 RID: 27027
		// (get) Token: 0x0601621F RID: 90655 RVA: 0x00877F74 File Offset: 0x00876174
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIODeleteItem";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x17006994 RID: 27028
		// (get) Token: 0x06016220 RID: 90656 RVA: 0x00877F8A File Offset: 0x0087618A
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016221 RID: 90657 RVA: 0x00877F94 File Offset: 0x00876194
		private bool HideDeleteOnSolutionActivatePage()
		{
			bool flag = false;
			if (this.Page != null && base.List != null && base.List.BaseTemplate == SPListTemplateType.SolutionCatalog)
			{
				string text = this.Page.Request.Path.ToLower();
				if (text.Length >= "/activate.aspx".Length && text.Substring(text.Length - "/activate.aspx".Length) == "/activate.aspx" && SPRequestParameterUtility.QueryStringEquals(this.Page.Request, "Op", "DEA", StringComparison.Ordinal))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x17006995 RID: 27029
		// (get) Token: 0x06016222 RID: 90658 RVA: 0x00878030 File Offset: 0x00876230
		// (set) Token: 0x06016223 RID: 90659 RVA: 0x008780A9 File Offset: 0x008762A9
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && (base.List.BaseType != SPBaseType.Survey || (this.ControlMode != SPControlMode.New && this.ControlMode != SPControlMode.Edit)) && !this.HideDeleteOnSolutionActivatePage() && !SPUtility.IsLockedAsReadOnly(base.Item, base.Web) && (!base.List.HasExternalDataSource || base.List.DataSource.SupportsDelete) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06016224 RID: 90660 RVA: 0x008780B4 File Offset: 0x008762B4
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					if (base.List.BaseTemplate == SPListTemplateType.Survey)
					{
						base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextDeleteResponse", new object[0]));
					}
					else
					{
						base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextDeleteItem", new object[0]));
					}
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/delitem.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextDeleteItemAK", new object[0]);
				}
				base.PermissionContext = PermissionContext.CurrentItem;
				if (base.Permissions == SPBasePermissions.EmptyMask)
				{
					base.Permissions = SPBasePermissions.DeleteListItems;
				}
				if (string.IsNullOrEmpty(base.OnClientClick) && !base.InDesign)
				{
					string text;
					if ((base.ListItem != null && base.ListItem.IsInstanceId) || (!string.IsNullOrEmpty(text = base.ItemId.ToString(CultureInfo.InvariantCulture)) && SPUtility.IsInstanceID(text)))
					{
						this.m_bRecurrenceInstance = true;
						base.OnClientClick = "return DeleteInstanceConfirmation();";
						return;
					}
					base.OnClientClick = "return DeleteItemConfirmation();";
				}
			}
		}

		// Token: 0x06016225 RID: 90661 RVA: 0x008781FD File Offset: 0x008763FD
		protected override void OnClick(EventArgs e)
		{
			this.DeleteItem();
		}

		// Token: 0x06016226 RID: 90662 RVA: 0x00878208 File Offset: 0x00876408
		protected virtual void DeleteItem()
		{
			if (base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID))
			{
				this.m_bRecurrenceInstance = base.ListItem.IsInstanceId || base.ListItem.IsExceptionId;
			}
			else
			{
				string text = base.ItemId.ToString(CultureInfo.InvariantCulture);
				this.m_bRecurrenceInstance = SPUtility.IsInstanceID(text) || SPUtility.IsExceptionID(text);
			}
			string redirectUrlForDelete = this.GetRedirectUrlForDelete();
			if (this.m_bRecurrenceInstance && base.Item is SPListItem)
			{
				this.DeleteFromRecurrenceSeries();
				base.Item.Update();
			}
			else if (base.Item is SPListItem && ((SPListItem)base.Item).ParentList.ParentWeb.Site.WebApplication.RecycleBinEnabled && !((SPListItem)base.Item).ListItems.HasExternalDataSource)
			{
				((SPListItem)base.Item).Recycle();
			}
			else
			{
				base.Item.Delete();
			}
			if (base.ItemContext.IsPopUI)
			{
				this.Context.Response.Write("<script type='text/javascript'>");
				this.Context.Response.Write("if(window.parent) { window.parent.location.href = '");
				this.Context.Response.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(redirectUrlForDelete));
				this.Context.Response.Write("';} ");
				this.Context.Response.Write("</script>");
				this.Context.Response.Flush();
				this.Context.Response.End();
				return;
			}
			SPUtility.Redirect(redirectUrlForDelete, SPRedirectFlags.Default, this.Context);
		}

		// Token: 0x06016227 RID: 90663 RVA: 0x008783C0 File Offset: 0x008765C0
		private void DeleteFromRecurrenceSeries()
		{
			if (base.ItemContext.List.BaseTemplate == SPListTemplateType.Events || (base.ItemContext.ContentType != null && base.ItemContext.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event)))
			{
				ArrayList fieldControlCollection = base.ItemContext.FormContext.FieldControlCollection;
				foreach (object obj in fieldControlCollection)
				{
					Control control = (Control)obj;
					if (control is RecurrenceField)
					{
						RecurrenceField recurrenceField = (RecurrenceField)control;
						if (base.ListItem.IsInstanceId)
						{
							recurrenceField.DeleteInstanceItem();
							break;
						}
						if (base.ListItem.IsExceptionId)
						{
							recurrenceField.DeleteExceptionItem();
							break;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06016228 RID: 90664 RVA: 0x008784A4 File Offset: 0x008766A4
		private string GetRedirectUrlForDelete()
		{
			string text = this.RedirectUrl;
			if (base.Item is SPListItem)
			{
				SPListItem splistItem = base.Item as SPListItem;
				string url = splistItem.Url;
				string text2 = SPUtility.GetUrlKeyValue(text, "RootFolder");
				string text3 = text2;
				if (!string.IsNullOrEmpty(text2))
				{
					text3 = SPHttpUtility.UrlKeyValueDecode(text2);
					text2 = splistItem.ParentList.ParentWeb.GetWebRelativeUrlFromUrl(text3);
				}
				if (SPUtility.StsCompareStrings(url, text2))
				{
					int num = this.RedirectUrl.IndexOf('?');
					text = this.RedirectUrl.Substring(0, num);
					string urlDirectory = SPUtility.GetUrlDirectory(text3);
					if (!string.IsNullOrEmpty(urlDirectory))
					{
						text = text + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode("/" + urlDirectory);
					}
				}
				else if (splistItem.ParentList.BaseTemplate == SPListTemplateType.Posts)
				{
					if (text.IndexOf("Post.aspx?ID=", StringComparison.OrdinalIgnoreCase) > 0)
					{
						text = splistItem.ParentList.ParentWeb.Url;
					}
					else if (text.IndexOf("Post.aspx?List=", StringComparison.OrdinalIgnoreCase) > 0)
					{
						text = splistItem.ParentList.DefaultViewUrl;
					}
				}
			}
			return text;
		}

		// Token: 0x0400E34C RID: 58188
		private bool m_bRecurrenceInstance;

		// Token: 0x0400E34D RID: 58189
		private string m_command = "Ribbon.ListForm.Display.Manage.DeleteItem";
	}
}
