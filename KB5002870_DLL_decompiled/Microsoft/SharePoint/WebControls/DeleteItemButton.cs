using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DeleteItemButton : FormButton
{
	private bool m_bRecurrenceInstance;

	private string m_command = "Ribbon.ListForm.Display.Manage.DeleteItem";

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

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.List == null || (base.List.BaseType == SPBaseType.Survey && (ControlMode == SPControlMode.New || ControlMode == SPControlMode.Edit)) || HideDeleteOnSolutionActivatePage() || SPUtility.IsLockedAsReadOnly(base.Item, base.Web))
			{
				return false;
			}
			if (base.List.HasExternalDataSource && !base.List.DataSource.SupportsDelete)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	private bool HideDeleteOnSolutionActivatePage()
	{
		bool result = false;
		if (Page != null && base.List != null && base.List.BaseTemplate == SPListTemplateType.SolutionCatalog)
		{
			string text = Page.Request.Path.ToLower();
			if (text.Length >= "/activate.aspx".Length && text.Substring(text.Length - "/activate.aspx".Length) == "/activate.aspx" && SPRequestParameterUtility.QueryStringEquals(Page.Request, "Op", "DEA", StringComparison.Ordinal))
			{
				result = true;
			}
		}
		return result;
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Visible)
		{
			return;
		}
		if (string.IsNullOrEmpty(base.Text))
		{
			if (base.List.BaseTemplate == SPListTemplateType.Survey)
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextDeleteResponse"));
			}
			else
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextDeleteItem"));
			}
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/delitem.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextDeleteItemAK");
		}
		base.PermissionContext = PermissionContext.CurrentItem;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.DeleteListItems;
		}
		if (string.IsNullOrEmpty(base.OnClientClick) && !base.InDesign)
		{
			string text = null;
			if ((base.ListItem != null && base.ListItem.IsInstanceId) || (!string.IsNullOrEmpty(text = base.ItemId.ToString(CultureInfo.InvariantCulture)) && SPUtility.IsInstanceID(text)))
			{
				m_bRecurrenceInstance = true;
				base.OnClientClick = "return DeleteInstanceConfirmation();";
			}
			else
			{
				base.OnClientClick = "return DeleteItemConfirmation();";
			}
		}
	}

	protected override void OnClick(EventArgs e)
	{
		DeleteItem();
	}

	protected virtual void DeleteItem()
	{
		if (base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID))
		{
			m_bRecurrenceInstance = base.ListItem.IsInstanceId || base.ListItem.IsExceptionId;
		}
		else
		{
			string rawID = base.ItemId.ToString(CultureInfo.InvariantCulture);
			m_bRecurrenceInstance = SPUtility.IsInstanceID(rawID) || SPUtility.IsExceptionID(rawID);
		}
		string redirectUrlForDelete = GetRedirectUrlForDelete();
		if (m_bRecurrenceInstance && base.Item is SPListItem)
		{
			DeleteFromRecurrenceSeries();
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
			Context.Response.Write("<script type='text/javascript'>");
			Context.Response.Write("if(window.parent) { window.parent.location.href = '");
			Context.Response.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(redirectUrlForDelete));
			Context.Response.Write("';} ");
			Context.Response.Write("</script>");
			Context.Response.Flush();
			Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(redirectUrlForDelete, SPRedirectFlags.Default, Context);
		}
	}

	private void DeleteFromRecurrenceSeries()
	{
		if (base.ItemContext.List.BaseTemplate != SPListTemplateType.Events && (base.ItemContext.ContentType == null || !base.ItemContext.ContentType.Id.IsChildOf(SPBuiltInContentTypeId.Event)))
		{
			return;
		}
		ArrayList fieldControlCollection = base.ItemContext.FormContext.FieldControlCollection;
		foreach (Control item in fieldControlCollection)
		{
			if (item is RecurrenceField)
			{
				RecurrenceField recurrenceField = (RecurrenceField)item;
				if (base.ListItem.IsInstanceId)
				{
					recurrenceField.DeleteInstanceItem();
				}
				else if (base.ListItem.IsExceptionId)
				{
					recurrenceField.DeleteExceptionItem();
				}
				break;
			}
		}
	}

	private string GetRedirectUrlForDelete()
	{
		string text = RedirectUrl;
		if (base.Item is SPListItem)
		{
			SPListItem sPListItem = base.Item as SPListItem;
			string url = sPListItem.Url;
			string text2 = SPUtility.GetUrlKeyValue(text, "RootFolder");
			string text3 = text2;
			if (!string.IsNullOrEmpty(text2))
			{
				text3 = SPHttpUtility.UrlKeyValueDecode(text2);
				text2 = sPListItem.ParentList.ParentWeb.GetWebRelativeUrlFromUrl(text3);
			}
			if (SPUtility.StsCompareStrings(url, text2))
			{
				int length = RedirectUrl.IndexOf('?');
				text = RedirectUrl.Substring(0, length);
				string urlDirectory = SPUtility.GetUrlDirectory(text3);
				if (!string.IsNullOrEmpty(urlDirectory))
				{
					text = text + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode("/" + urlDirectory);
				}
			}
			else if (sPListItem.ParentList.BaseTemplate == SPListTemplateType.Posts)
			{
				if (text.IndexOf("Post.aspx?ID=", StringComparison.OrdinalIgnoreCase) > 0)
				{
					text = sPListItem.ParentList.ParentWeb.Url;
				}
				else if (text.IndexOf("Post.aspx?List=", StringComparison.OrdinalIgnoreCase) > 0)
				{
					text = sPListItem.ParentList.DefaultViewUrl;
				}
			}
		}
		return text;
	}
}
