using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class CellValueRendererBoolean : IComponentGridValueCellRenderer
{
	public bool HandlesType(Type type)
	{
		return typeof(bool).Equals(type);
	}

	public WebControl GetCellViewRenderer(ComponentProperty componentProperty, string id)
	{
		DropDownList dropDownList = new DropDownList();
		dropDownList.Attributes.Add("onChange", PropertyGridViewTemplate.GetOnChangeString(componentProperty));
		ListItem listItem = new ListItem(bool.TrueString);
		ListItem listItem2 = new ListItem(bool.FalseString);
		if (bool.TrueString.Equals(componentProperty.Value.ToString()))
		{
			listItem.Selected = true;
		}
		else
		{
			listItem2.Selected = true;
		}
		dropDownList.Items.Add(listItem);
		dropDownList.Items.Add(listItem2);
		dropDownList.ID = id;
		dropDownList.Width = Unit.Percentage(95.0);
		return dropDownList;
	}
}
