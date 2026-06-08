using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002347 RID: 9031
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EditItemButton : FormButton
	{
		// Token: 0x170069A0 RID: 27040
		// (get) Token: 0x0601624F RID: 90703 RVA: 0x00879727 File Offset: 0x00877927
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOEditItem";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069A1 RID: 27041
		// (get) Token: 0x06016250 RID: 90704 RVA: 0x0087973D File Offset: 0x0087793D
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016251 RID: 90705 RVA: 0x00879748 File Offset: 0x00877948
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (string.IsNullOrEmpty(base.Text))
			{
				if (base.List.BaseTemplate == SPListTemplateType.Survey)
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditResponse", new object[0]));
				}
				else
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditItem", new object[0]));
				}
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/edititem.gif");
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("ButtonTextEditItemAK", new object[0]);
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.EditListItems;
			}
			if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null && base.ListItem != null)
			{
				string text = null;
				string text2 = null;
				string text3 = null;
				string text4;
				if (!base.InDesign && base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID))
				{
					text4 = base.ListItem.RecurrenceID;
				}
				else if (base.ListItem != null && base.ListItem.HasExternalDataSource)
				{
					text4 = (string)base.ListItem["BdcIdentity"];
				}
				else
				{
					text4 = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
				}
				if (SPUtility.IsLockedAsReadOnly(base.Item, base.Web))
				{
					this.Visible = false;
					return;
				}
				if (!base.InDesign && base.ListItem.IsDeletedExceptionId)
				{
					this.Visible = false;
					return;
				}
				if (base.List.BaseTemplate == SPListTemplateType.WebPageLibrary && !WikiEditPage.DoesWikiHaveOtherProperties(base.List.Fields))
				{
					this.Visible = false;
					return;
				}
				if (base.List.HasExternalDataSource && !base.List.DataSource.HasUpdater)
				{
					this.Visible = false;
					return;
				}
				string text5 = base.ItemContext.QueryStringRootFolderUrl;
				if (!string.IsNullOrEmpty(text5))
				{
					text5 = "&RootFolder=" + SPHttpUtility.UrlKeyValueEncode(text5);
				}
				string text6 = this.RedirectUrl;
				if (!string.IsNullOrEmpty(text6))
				{
					text6 = "&Source=" + SPHttpUtility.UrlKeyValueEncode(text6);
				}
				string text7 = "0";
				string text8 = "0";
				if (base.List.ForceCheckout && !base.ItemContext.FormContext.IsFolder && !SPUtility.IsCheckedOut(base.ListItem))
				{
					text7 = "1";
				}
				if (base.List.BaseType == SPBaseType.DocumentLibrary)
				{
					text8 = (string)base.Item["IsCheckedoutToLocal"];
				}
				if (base.ItemContext != null && base.ItemContext.ContentType != null)
				{
					text3 = base.ItemContext.ContentType.EditFormUrl;
					if (text3.StartsWith("~layouts/", StringComparison.Ordinal))
					{
						text3 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
					}
					if (!string.IsNullOrEmpty(text3))
					{
						text3 += (text3.Contains("?") ? "&" : "?");
						text3 = text3 + "ID=" + SPHttpUtility.UrlKeyValueEncode(text4);
						text = "&List=" + SPHttpUtility.UrlKeyValueEncode(base.List.ID.ToString());
						text2 = "&Web=" + SPHttpUtility.UrlKeyValueEncode(base.Web.ID.ToString());
					}
				}
				if (string.IsNullOrEmpty(text3))
				{
					string text9 = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					string text10 = 6.ToString(CultureInfo.InvariantCulture);
					text3 = string.Concat(new string[]
					{
						base.Web.Url,
						"/",
						SPUtility.ContextLayoutsFolder,
						"/listform.aspx?ListId=",
						SPHttpUtility.UrlKeyValueEncode(text9),
						"&PageType=",
						text10,
						"&ID=",
						SPHttpUtility.UrlKeyValueEncode(text4)
					});
				}
				if (string.IsNullOrEmpty(text3))
				{
					this.Visible = false;
					return;
				}
				text3 = base.Web.GetServerRelativeUrlFromUrl(text3);
				text3 = text3 + text + text2 + text5;
				if (!SPContext.Current.IsPopUI)
				{
					text3 += text6;
				}
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ClientRender");
				if (!string.IsNullOrEmpty(value))
				{
					text3 += "&ClientRender=";
					text3 += value;
				}
				base.OnClientClick = string.Concat(new string[]
				{
					"javascript:STSNavigateWithCheckoutAlert('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
					"','",
					text7,
					"','",
					text8,
					"','",
					base.List.HasExternalDataSource ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode((string)base.Item["FileRef"]),
					"','",
					SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl))
				});
				if (SPUtility.IsCheckedOut(base.ListItem))
				{
					int num = 0;
					if (base.Web.CurrentUser != null)
					{
						num = base.Web.CurrentUser.ID;
					}
					SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue((string)base.ListItem["CheckedOutUserId"]);
					string onClientClick = base.OnClientClick;
					base.OnClientClick = string.Concat(new string[]
					{
						onClientClick,
						"','",
						num.ToString(CultureInfo.InvariantCulture),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(spfieldLookupValue.LookupValue)
					});
				}
				base.OnClientClick += "'); return false;";
				if (string.IsNullOrEmpty(base.NavigateUrl))
				{
					base.NavigateUrl = string.Concat(new string[]
					{
						"javascript:STSNavigateWithCheckoutAlert('",
						SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
						"','",
						text7,
						"','",
						text8,
						"','",
						base.List.HasExternalDataSource ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode((string)base.Item["FileRef"]),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)),
						"');"
					});
				}
			}
		}

		// Token: 0x0400E356 RID: 58198
		private string m_command = "Ribbon.ListForm.Display.Manage.EditItem";
	}
}
