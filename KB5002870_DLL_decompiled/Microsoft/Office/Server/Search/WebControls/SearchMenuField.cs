using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

public class SearchMenuField : SPMenuField
{
	private PropertyDescriptor prefixHtmlPropertyDescriptor;

	private PropertyDescriptor suffixHtmlPropertyDescriptor;

	public string MenuPrefixHtmlField
	{
		get
		{
			object obj = ((DataControlField)this).ViewState["MenuPrefixHtmlField"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			((DataControlField)this).ViewState["MenuPrefixHtmlField"] = value;
			((DataControlField)(object)this).OnFieldChanged();
		}
	}

	public string MenuSuffixHtmlField
	{
		get
		{
			object obj = ((DataControlField)this).ViewState["MenuSuffixHtmlField"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			((DataControlField)this).ViewState["MenuSuffixHtmlField"] = value;
			((DataControlField)(object)this).OnFieldChanged();
		}
	}

	protected override DataControlField CreateField()
	{
		return (DataControlField)(object)new SearchMenuField();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
	{
		((SPMenuField)this).InitializeCell(cell, cellType, rowState, rowIndex);
		if (cellType != DataControlCellType.DataCell || (rowState & DataControlRowState.Insert) != DataControlRowState.Normal || string.IsNullOrEmpty(MenuPrefixHtmlField))
		{
			return;
		}
		foreach (Control control in cell.Controls)
		{
			Menu val = (Menu)(object)((control is Menu) ? control : null);
			if (val != null)
			{
				((Control)(object)val).DataBinding += SearchDataBindingEventHandler;
			}
		}
	}

	private void SearchDataBindingEventHandler(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		Menu val = (Menu)sender;
		if (((Control)(object)val).NamingContainer == null)
		{
			throw new InvalidOperationException("No naming container");
		}
		object dataItem = DataBinder.GetDataItem(((Control)(object)val).NamingContainer);
		if (dataItem == null)
		{
			throw new InvalidOperationException("Data Item not found");
		}
		if (prefixHtmlPropertyDescriptor == null)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
			prefixHtmlPropertyDescriptor = DataBindingControlUtilities.GetProperty(properties, MenuPrefixHtmlField);
		}
		if (suffixHtmlPropertyDescriptor == null)
		{
			PropertyDescriptorCollection properties2 = TypeDescriptor.GetProperties(dataItem);
			suffixHtmlPropertyDescriptor = DataBindingControlUtilities.GetProperty(properties2, MenuSuffixHtmlField);
		}
		string empty = string.Empty;
		if (prefixHtmlPropertyDescriptor != null)
		{
			empty = DataBindingControlUtilities.GetPropertyValue(dataItem, prefixHtmlPropertyDescriptor.Name);
			val.PrefixHtml = empty;
		}
		string empty2 = string.Empty;
		if (suffixHtmlPropertyDescriptor != null)
		{
			empty2 = DataBindingControlUtilities.GetPropertyValue(dataItem, suffixHtmlPropertyDescriptor.Name);
			val.SuffixHtml = empty2;
		}
	}
}
