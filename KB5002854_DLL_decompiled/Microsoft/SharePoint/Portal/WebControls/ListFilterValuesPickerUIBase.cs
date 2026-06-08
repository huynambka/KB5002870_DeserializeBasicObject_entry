using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class ListFilterValuesPickerUIBase<T> : FilterValuesPickerUI<T> where T : ListFilterValuesPickerUIContextBase
{
	private sealed class ListFilterValuesPickerValuesComparer : IComparer<FilterValuePair>
	{
		public int Compare(FilterValuePair x, FilterValuePair y)
		{
			int num = string.Compare(x.Value, y.Value, ignoreCase: false, CultureInfo.CurrentUICulture);
			if (num == 0)
			{
				return 0;
			}
			int num2 = string.Compare(x.Description, y.Description, ignoreCase: false, CultureInfo.CurrentUICulture);
			if (num2 != 0)
			{
				return num2;
			}
			return num;
		}
	}

	private List<FilterValuePair> items = new List<FilterValuePair>();

	private Dictionary<string, object> dupDict;

	private List<FilterValuePair> sortedItems;

	private bool sortItems;

	private bool eliminateDuplicates = true;

	private bool needsResort = true;

	private Collection<CheckBox> checkboxes = new Collection<CheckBox>();

	private string warningMessageAfterListItems;

	protected bool EliminateDuplicates
	{
		get
		{
			return eliminateDuplicates;
		}
		set
		{
			eliminateDuplicates = value;
			if (!value)
			{
				dupDict = null;
			}
		}
	}

	protected bool SortItems
	{
		get
		{
			return sortItems;
		}
		set
		{
			sortItems = value;
		}
	}

	protected string WarningMessageAfterListItems
	{
		get
		{
			return warningMessageAfterListItems;
		}
		set
		{
			warningMessageAfterListItems = value;
		}
	}

	public override string GetSelectionScriptReference()
	{
		EnsureChildControls();
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)base.Page, "ListFiltersEncodedItemsScript"))
		{
			string text = "\r\nvar clickedItems = new Array();\r\n\r\nfunction OnItemClick(item)\r\n{   \r\n    for (var i=0;i<clickedItems.length;i++)\r\n    {\r\n       if(clickedItems[i]==item)\r\n       {\r\n          return;\r\n       }\r\n    }\r\n    clickedItems[clickedItems.length]=item;\r\n}\r\n\r\nfunction GetEncodedSelectedItems(listControlParent)\r\n{\r\n  \r\n    var s='';\r\n    var first=true;\r\n    for(var i=0; i<clickedItems.length; i++)\r\n    {\r\n        var item=clickedItems[i];\r\n        if(item.checked)\r\n        {\r\n            if(!first) s+='&';\r\n            first=false;\r\n            var labels=item.parentNode.getElementsByTagName('label');\r\n            var text = '';\r\n            if(labels!=null && labels.length==1)\r\n            {\r\n                if (labels[0].innerText)\r\n                   text=labels[0].innerText;\r\n                else if (labels[0].textContent)\r\n                   text=labels[0].textContent;\r\n                else\r\n                   text=labels[0].innerHTML;\r\n            } \r\n            s += item.getAttribute('filterValue') + '=' + escapeProperly(text);\r\n        }\r\n    }\r\n    return escapeProperly(s);\r\n}";
			SPPageContentManager.RegisterClientScriptBlock((Page)base.Page, typeof(Page), "ListFiltersEncodedItemsScript", text);
		}
		ScriptLink.Register((Page)base.Page, "init.js", SPUtility.ContextCompatibilityLevel < 15);
		ScriptLink.Register((Page)base.Page, "ows.js", SPUtility.ContextCompatibilityLevel < 15);
		return "GetEncodedSelectedItems(document.getElementById('" + ClientID + "_tbl'))";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		PopulateUIWithExceptionHandling();
		base.OnPreRender(e);
	}

	protected override void PopulateUI()
	{
		T configuration = base.Configuration;
		if (configuration.ShowEmptyValue)
		{
			AddListItem(null, StringResourceManager.GetString(LocStringId.Filters_EmptyValueLabel));
		}
		PopulateListItems();
		List<FilterValuePair> list = (sortItems ? GetSortedItems() : items);
		string[] array = FilterValues.PairsToValues(PreSelectedItems);
		if (array != null)
		{
			Array.Sort(array);
		}
		int num = 0;
		foreach (FilterValuePair item in list)
		{
			CheckBox checkBox = null;
			T configuration2 = base.Configuration;
			if (configuration2.MultiValue)
			{
				checkBox = new CheckBox();
			}
			else
			{
				checkBox = new RadioButton();
				((RadioButton)checkBox).GroupName = ClientID + "_grp";
			}
			checkBox.Attributes.Add("onclick", "OnItemClick(this)");
			checkBox.Text = SPHttpUtility.HtmlEncode(item.Description);
			string value = ((item.Value == null) ? FilterValues.EmptyValue : SPHttpUtility.UrlKeyValueEncode(item.Value));
			checkBox.InputAttributes.Add("filterValue", value);
			checkBox.LabelAttributes.Add("style", "padding-left:4px");
			checkBox.ID = num.ToString(CultureInfo.InvariantCulture);
			num = checked(num + 1);
			checkBox.Checked = array != null && Array.BinarySearch(array, item.Value) >= 0;
			if (checkBox.Checked)
			{
				SPPageContentManager.RegisterStartupScript((Page)base.Page, GetType(), "Prepop" + num.ToString(CultureInfo.InvariantCulture), "clickedItems[clickedItems.length]=document.getElementById('" + checkBox.ClientID + "');");
			}
			checkboxes.Add(checkBox);
		}
		if (list.Count == 0)
		{
			WarningMessageAfterListItems = WCUtil.Text(htmlEncode: false, LocStringId.Filter_NoItemsFound);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter w)
	{
		w.AddAttribute(HtmlTextWriterAttribute.Id, ClientID + "_tbl");
		w.AddAttribute(HtmlTextWriterAttribute.Width, Unit.Percentage(100.0).ToString());
		w.RenderBeginTag(HtmlTextWriterTag.Table);
		foreach (CheckBox checkbox in checkboxes)
		{
			w.RenderBeginTag(HtmlTextWriterTag.Tr);
			w.RenderBeginTag(HtmlTextWriterTag.Td);
			checkbox.RenderControl(w);
			w.RenderEndTag();
			w.RenderEndTag();
		}
		if (!string.IsNullOrEmpty(warningMessageAfterListItems))
		{
			w.RenderBeginTag(HtmlTextWriterTag.Tr);
			w.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpartpickerwarning");
			w.RenderBeginTag(HtmlTextWriterTag.Td);
			w.Write(SPHttpUtility.HtmlEncode(warningMessageAfterListItems));
			w.RenderEndTag();
			w.RenderEndTag();
		}
		w.RenderEndTag();
	}

	protected abstract void PopulateListItems();

	protected void AddCheckBox(CheckBox cb)
	{
		checkboxes.Add(cb);
	}

	protected void ShowWarningMessageAfterListItems()
	{
		WarningMessageAfterListItems = WCUtil.Text(htmlEncode: false, LocStringId.Filter_NoItemsFound);
	}

	protected void AddListItem(string value, string description)
	{
		if (EliminateDuplicates)
		{
			if (string.Equals(value, description, StringComparison.Ordinal))
			{
				description = null;
			}
			string key = value + "-" + description;
			if (dupDict == null)
			{
				dupDict = new Dictionary<string, object>();
			}
			else if (dupDict.ContainsKey(key))
			{
				return;
			}
			dupDict[key] = null;
		}
		items.Add(new FilterValuePair(value, description));
		needsResort = true;
	}

	protected List<FilterValuePair> GetSortedItems()
	{
		if (needsResort)
		{
			sortedItems = new List<FilterValuePair>(items);
			sortedItems.Sort(new ListFilterValuesPickerValuesComparer());
			needsResort = false;
		}
		return sortedItems;
	}
}
