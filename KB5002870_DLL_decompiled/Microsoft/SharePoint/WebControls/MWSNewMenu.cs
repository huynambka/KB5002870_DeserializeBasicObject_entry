using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MWSNewMenu : NewMenu
{
	private SPListItemCollection m_items;

	private SPListItemCollection Items
	{
		get
		{
			if (m_items == null)
			{
				List<string> list = new List<string>();
				list.Add("ID");
				SPField fieldByInternalName = List.Fields.GetFieldByInternalName("fRecurrence", bThrowException: false);
				if (fieldByInternalName != null)
				{
					string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(fieldByInternalName.Node, "Name", "EventType");
					string fieldRefAttrValueByType2 = SPGlobal.GetFieldRefAttrValueByType(fieldByInternalName.Node, "Name", "MasterSeriesItemID");
					if (!string.IsNullOrEmpty(fieldRefAttrValueByType))
					{
						list.Add(fieldRefAttrValueByType);
					}
					if (!string.IsNullOrEmpty(fieldRefAttrValueByType2))
					{
						list.Add(fieldRefAttrValueByType2);
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string item in list)
				{
					stringBuilder.Append("<FieldRef Name=\"" + item + "\"/>");
				}
				SPQuery sPQuery = new SPQuery();
				sPQuery.ViewFields = stringBuilder.ToString();
				sPQuery.ViewAttributes = "Scope=\"Recursive\"";
				sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
				sPQuery.RowLimit = 1u;
				m_items = List.GetItems(sPQuery);
			}
			return m_items;
		}
	}

	public override string Text
	{
		get
		{
			if (List.BaseTemplate == SPListTemplateType.TextBox && Items.Count > 0)
			{
				return SPHttpUtility.NoEncode(SPResource.GetString("ToolBarEditMenu"));
			}
			return base.Text;
		}
	}

	protected override void AddMenuItems()
	{
		base.AddMenuItems();
		if (List.BaseTemplate == SPListTemplateType.TextBox && Items.Count > 0)
		{
			MenuItemTemplate menuItem = GetMenuItem("New0");
			if (menuItem != null)
			{
				menuItem.Text = SPResource.GetString("ButtonTextBoxEditItem");
				menuItem.Description = null;
				menuItem.UseShortId = true;
				SPListItem sPListItem = Items[0];
				string keyOrValueToEncode = ((base.InDesign || sPListItem == null || string.IsNullOrEmpty(sPListItem.RecurrenceID)) ? Convert.ToString(sPListItem.ID, CultureInfo.InvariantCulture) : sPListItem.RecurrenceID);
				string keyOrValueToEncode2 = List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				string text = 6.ToString(CultureInfo.InvariantCulture);
				string text2 = Web.ServerRelativeUrl + ((Web.ServerRelativeUrl[Web.ServerRelativeUrl.Length - 1] == '/') ? "" : "/") + SPUtility.ContextLayoutsFolder + "/listform.aspx?ListId=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode2) + "&PageType=" + text;
				text2 = text2 + "&ID=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode);
				string defaultAction = (menuItem.ClientOnClickScript = "javascript:EditItem2(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "'); return false;");
				m_DefaultAction = defaultAction;
			}
		}
	}
}
