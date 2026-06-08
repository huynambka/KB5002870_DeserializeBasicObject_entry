using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class CellValueRendererEnum : IComponentGridValueCellRenderer
{
	public bool HandlesType(Type type)
	{
		return typeof(Enum).Equals(type);
	}

	public WebControl GetCellViewRenderer(ComponentProperty componentProperty, string id)
	{
		string value = ((componentProperty.Value == null) ? null : componentProperty.Value.ToString());
		DropDownList dropDownList = new DropDownList();
		dropDownList.Attributes.Add("onChange", PropertyGridViewTemplate.GetOnChangeString(componentProperty));
		if (string.IsNullOrWhiteSpace(value))
		{
			ListItem listItem = new ListItem();
			listItem.Selected = true;
			dropDownList.Items.Add(listItem);
		}
		string[] enumNames = componentProperty.Value.GetType().GetEnumNames();
		foreach (string text in enumNames)
		{
			ListItem listItem2 = new ListItem(text);
			if (text.Equals(value))
			{
				listItem2.Selected = true;
			}
			dropDownList.Items.Add(listItem2);
		}
		dropDownList.ID = id;
		dropDownList.Width = Unit.Percentage(95.0);
		return dropDownList;
	}
}
