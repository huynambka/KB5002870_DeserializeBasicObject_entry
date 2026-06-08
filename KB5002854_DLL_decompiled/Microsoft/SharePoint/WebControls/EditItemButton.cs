using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EditItemButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.Manage.EditItem";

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

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (string.IsNullOrEmpty(base.Text))
		{
			if (base.List.BaseTemplate == SPListTemplateType.Survey)
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditResponse"));
			}
			else
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditItem"));
			}
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/edititem.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextEditItemAK");
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.EditListItems;
		}
		if (!string.IsNullOrEmpty(base.OnClientClick) || base.List == null || base.ListItem == null)
		{
			return;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		string keyOrValueToEncode = ((!base.InDesign && base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID)) ? base.ListItem.RecurrenceID : ((base.ListItem == null || !base.ListItem.HasExternalDataSource) ? Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) : ((string)base.ListItem["BdcIdentity"])));
		if (SPUtility.IsLockedAsReadOnly(base.Item, base.Web))
		{
			Visible = false;
			return;
		}
		if (!base.InDesign && base.ListItem.IsDeletedExceptionId)
		{
			Visible = false;
			return;
		}
		if (base.List.BaseTemplate == SPListTemplateType.WebPageLibrary && !WikiEditPage.DoesWikiHaveOtherProperties(base.List.Fields))
		{
			Visible = false;
			return;
		}
		if (base.List.HasExternalDataSource && !base.List.DataSource.HasUpdater)
		{
			Visible = false;
			return;
		}
		string text4 = base.ItemContext.QueryStringRootFolderUrl;
		if (!string.IsNullOrEmpty(text4))
		{
			text4 = "&RootFolder=" + SPHttpUtility.UrlKeyValueEncode(text4);
		}
		string text5 = RedirectUrl;
		if (!string.IsNullOrEmpty(text5))
		{
			text5 = "&Source=" + SPHttpUtility.UrlKeyValueEncode(text5);
		}
		string text6 = "0";
		string text7 = "0";
		if (base.List.ForceCheckout && !base.ItemContext.FormContext.IsFolder && !SPUtility.IsCheckedOut(base.ListItem))
		{
			text6 = "1";
		}
		if (base.List.BaseType == SPBaseType.DocumentLibrary)
		{
			text7 = (string)base.Item["IsCheckedoutToLocal"];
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
				text3 = text3 + "ID=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode);
				text = "&List=" + SPHttpUtility.UrlKeyValueEncode(base.List.ID.ToString());
				text2 = "&Web=" + SPHttpUtility.UrlKeyValueEncode(base.Web.ID.ToString());
			}
		}
		if (string.IsNullOrEmpty(text3))
		{
			string keyOrValueToEncode2 = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			string text8 = 6.ToString(CultureInfo.InvariantCulture);
			text3 = base.Web.Url + "/" + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode2) + "&PageType=" + text8 + "&ID=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode);
		}
		if (string.IsNullOrEmpty(text3))
		{
			Visible = false;
			return;
		}
		text3 = base.Web.GetServerRelativeUrlFromUrl(text3);
		text3 = text3 + text + text2 + text4;
		if (!SPContext.Current.IsPopUI)
		{
			text3 += text5;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "ClientRender");
		if (!string.IsNullOrEmpty(value))
		{
			text3 += "&ClientRender=";
			text3 += value;
		}
		base.OnClientClick = "javascript:STSNavigateWithCheckoutAlert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "','" + text6 + "','" + text7 + "','" + (base.List.HasExternalDataSource ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode((string)base.Item["FileRef"])) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl));
		if (SPUtility.IsCheckedOut(base.ListItem))
		{
			int num = 0;
			if (base.Web.CurrentUser != null)
			{
				num = base.Web.CurrentUser.ID;
			}
			SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue((string)base.ListItem["CheckedOutUserId"]);
			string onClientClick = base.OnClientClick;
			base.OnClientClick = onClientClick + "','" + num.ToString(CultureInfo.InvariantCulture) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(sPFieldLookupValue.LookupValue);
		}
		base.OnClientClick += "'); return false;";
		if (string.IsNullOrEmpty(base.NavigateUrl))
		{
			base.NavigateUrl = "javascript:STSNavigateWithCheckoutAlert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "','" + text6 + "','" + text7 + "','" + (base.List.HasExternalDataSource ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode((string)base.Item["FileRef"])) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)) + "');";
		}
	}
}
