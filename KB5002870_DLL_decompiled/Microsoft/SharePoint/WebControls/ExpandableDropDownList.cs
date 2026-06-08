using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ControlValueProperty("SelectedValue")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ExpandableDropDownList : WebControl, IPostBackDataHandler
{
	private const string ScriptFunctionVariables = "var ExpandableDropDownList_MoreText = '{0}';var ExpandableDropDownList_LessText = '{1}';";

	private const string ScriptFunction = "\r\nfunction ExpandableDropDownList_OnChange(dropDownId, allItems, subsetItems, expandable)\r\n{\r\n    var oDropDown = document.getElementById(dropDownId);\r\n    var oExpanded = document.getElementById(dropDownId + '_Expanded');\r\n    var oLastValue = document.getElementById(dropDownId + '_LastValue');\r\n    if (expandable && oDropDown != null && oExpanded != null && oLastValue != null)\r\n    {\r\n        if (oDropDown.selectedIndex >= 0)\r\n        {\r\n            if (oExpanded.value == '0' && \r\n                oDropDown.selectedIndex == oDropDown.options.length -1)\r\n            {\r\n                var items = allItems;\r\n\t\t        oDropDown.options.length=0;\r\n                oDropDown.options[0] = new Option(ExpandableDropDownList_LessText, '');\r\n\t\t        for(var i=1; i < items.length / 2 +1 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i-2], items[2*i-1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n                if (oDropDown.selectedIndex <= 0)\r\n                    oDropDown.selectedIndex = 1;\r\n                oExpanded.value = '1';\r\n            }\r\n            else if (oExpanded.value == '1' &&\r\n                    oDropDown.selectedIndex == 0)\r\n            {\r\n                var items = subsetItems;\r\n\t\t        oDropDown.options.length=0;\r\n                var i = 0;\r\n\t\t        for(i=0; i < items.length / 2 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i], items[2*i+1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n\t\t        oDropDown.options[i] = new Option(ExpandableDropDownList_MoreText, '');\r\n                if (oDropDown.selectedIndex = i)\r\n                    oDropDown.selectedIndex = 0;\r\n                oExpanded.value = '0';\r\n            }\r\n            else\r\n            {\r\n                oLastValue.value = oDropDown.options[oDropDown.selectedIndex].value;\r\n            }\r\n        }\r\n    }\r\n}\r\n";

	private ListItemCollection m_subsetItems;

	private ListItemCollection m_items;

	private bool m_expanded;

	private string m_selectedValue;

	public ListItemCollection SubsetItems
	{
		get
		{
			if (m_subsetItems == null)
			{
				m_subsetItems = new ListItemCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)m_subsetItems).TrackViewState();
				}
			}
			return m_subsetItems;
		}
	}

	public ListItemCollection Items
	{
		get
		{
			if (m_items == null)
			{
				m_items = new ListItemCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)m_items).TrackViewState();
				}
			}
			return m_items;
		}
	}

	private bool Expandable
	{
		get
		{
			if (SubsetItems.Count != 0)
			{
				return Items.Count > SubsetItems.Count;
			}
			return false;
		}
	}

	public bool Expanded
	{
		get
		{
			if (!Expandable)
			{
				return true;
			}
			return m_expanded;
		}
		set
		{
			m_expanded = value;
		}
	}

	public string SelectedValue
	{
		get
		{
			return m_selectedValue;
		}
		set
		{
			m_selectedValue = value;
		}
	}

	public ExpandableDropDownList()
		: base(HtmlTextWriterTag.Select)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = new string[2]
		{
			"Items" + ClientID,
			"SubsetItems" + ClientID
		};
		ListItemCollection[] array2 = new ListItemCollection[2] { Items, SubsetItems };
		for (int i = 0; i < 2; i++)
		{
			stringBuilder.Length = 0;
			foreach (ListItem item in array2[i])
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(item.Text));
				stringBuilder.Append("\",\"");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(item.Value));
				stringBuilder.Append("\"");
			}
			SPPageContentManager.RegisterArrayDeclaration(Page, array[i], stringBuilder.ToString());
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "ExpandedDropDownOnChange", string.Format(CultureInfo.InvariantCulture, "var ExpandableDropDownList_MoreText = '{0}';var ExpandableDropDownList_LessText = '{1}';", new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("HelpUIMoreItems")),
			SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("LessItems"))
		}) + "\r\nfunction ExpandableDropDownList_OnChange(dropDownId, allItems, subsetItems, expandable)\r\n{\r\n    var oDropDown = document.getElementById(dropDownId);\r\n    var oExpanded = document.getElementById(dropDownId + '_Expanded');\r\n    var oLastValue = document.getElementById(dropDownId + '_LastValue');\r\n    if (expandable && oDropDown != null && oExpanded != null && oLastValue != null)\r\n    {\r\n        if (oDropDown.selectedIndex >= 0)\r\n        {\r\n            if (oExpanded.value == '0' && \r\n                oDropDown.selectedIndex == oDropDown.options.length -1)\r\n            {\r\n                var items = allItems;\r\n\t\t        oDropDown.options.length=0;\r\n                oDropDown.options[0] = new Option(ExpandableDropDownList_LessText, '');\r\n\t\t        for(var i=1; i < items.length / 2 +1 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i-2], items[2*i-1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n                if (oDropDown.selectedIndex <= 0)\r\n                    oDropDown.selectedIndex = 1;\r\n                oExpanded.value = '1';\r\n            }\r\n            else if (oExpanded.value == '1' &&\r\n                    oDropDown.selectedIndex == 0)\r\n            {\r\n                var items = subsetItems;\r\n\t\t        oDropDown.options.length=0;\r\n                var i = 0;\r\n\t\t        for(i=0; i < items.length / 2 ; i++)\r\n\t\t        {\r\n\t\t\t        oDropDown.options[i] = new Option(items[2*i], items[2*i+1]);\r\n\t\t\t        if(oDropDown.options[i].value == oLastValue.value)\r\n\t\t\t\t        oDropDown.selectedIndex = i;\r\n\t\t        }\r\n\t\t        oDropDown.options[i] = new Option(ExpandableDropDownList_MoreText, '');\r\n                if (oDropDown.selectedIndex = i)\r\n                    oDropDown.selectedIndex = 0;\r\n                oExpanded.value = '0';\r\n            }\r\n            else\r\n            {\r\n                oLastValue.value = oDropDown.options[oDropDown.selectedIndex].value;\r\n            }\r\n        }\r\n    }\r\n}\r\n");
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		string format = "ExpandableDropDownList_OnChange('{0}', Items{0}, SubsetItems{0}, {1})";
		format = string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			SPHttpUtility.NoEncode(ClientID),
			Expandable ? "true" : "false"
		});
		writer.AddAttribute(HtmlTextWriterAttribute.Onchange, format);
		writer.AddAttribute(HtmlTextWriterAttribute.Name, UniqueID);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		ListItemCollection listItemCollection = ((!Expanded && Expandable) ? SubsetItems : Items);
		if (Expanded && Expandable)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Value, "", fEncode: true);
			writer.RenderBeginTag(HtmlTextWriterTag.Option);
			SPHttpUtility.HtmlEncode(SPResource.GetString("LessItems"), writer);
			writer.RenderEndTag();
		}
		foreach (ListItem item in listItemCollection)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Value, item.Value, fEncode: true);
			if (item.Value == SelectedValue)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Selected, "selected");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Option);
			SPHttpUtility.HtmlEncode(item.Text, writer);
			writer.RenderEndTag();
		}
		if (!Expanded && Expandable)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Value, "", fEncode: true);
			writer.RenderBeginTag(HtmlTextWriterTag.Option);
			SPHttpUtility.HtmlEncode(SPResource.GetString("HelpUIMoreItems"), writer);
			writer.RenderEndTag();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_Expanded");
		writer.AddAttribute(HtmlTextWriterAttribute.Name, UniqueID + "$Expanded");
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
		writer.AddAttribute(HtmlTextWriterAttribute.Value, Expanded ? "1" : "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Input);
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_LastValue");
		writer.AddAttribute(HtmlTextWriterAttribute.Name, UniqueID + "$LastValue");
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
		writer.RenderBeginTag(HtmlTextWriterTag.Input);
		writer.RenderEndTag();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			Triplet triplet = (Triplet)savedState;
			base.LoadViewState(triplet.First);
			((IStateManager)SubsetItems).LoadViewState(triplet.Second);
			((IStateManager)Items).LoadViewState(triplet.Third);
		}
		else
		{
			base.LoadViewState((object)null);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		object obj2 = ((IStateManager)SubsetItems).SaveViewState();
		object obj3 = ((IStateManager)Items).SaveViewState();
		if (obj != null || obj2 != null || obj3 != null)
		{
			return new Triplet(obj, obj2, obj3);
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void TrackViewState()
	{
		base.TrackViewState();
		((IStateManager)SubsetItems).TrackViewState();
		((IStateManager)Items).TrackViewState();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		SelectedValue = postCollection[UniqueID];
		string text = postCollection[UniqueID + "$Expanded"];
		if (text != null && text == "1")
		{
			Expanded = true;
		}
		else
		{
			Expanded = false;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackDataHandler.RaisePostDataChangedEvent()
	{
	}
}
