using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class CellValueRendererDefault : IComponentGridValueCellRenderer
{
	public bool HandlesType(Type type)
	{
		return true;
	}

	public WebControl GetCellViewRenderer(ComponentProperty componentProperty, string id)
	{
		TextBox textBox = new TextBox();
		textBox.Attributes.Add("onkeypress", PropertyGridViewTemplate.GetIsTabPressedString() + PropertyGridViewTemplate.GetOnChangeString(componentProperty));
		textBox.Text = ((componentProperty.Value == null) ? string.Empty : componentProperty.Value.ToString());
		textBox.ID = id;
		textBox.Width = Unit.Percentage(95.0);
		return textBox;
	}
}
