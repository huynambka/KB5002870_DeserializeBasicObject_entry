using System;
using System.Drawing;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class CellValueRendererColor : IComponentGridValueCellRenderer
{
	public bool HandlesType(Type type)
	{
		return typeof(Color).Equals(type);
	}

	public WebControl GetCellViewRenderer(ComponentProperty componentProperty, string id)
	{
		Color c = Color.Empty;
		if (componentProperty.Value != null)
		{
			if (typeof(Color).Equals(componentProperty.Value.GetType()))
			{
				c = (Color)componentProperty.Value;
			}
			else if (typeof(string).Equals(componentProperty.Value.GetType()))
			{
				c = ColorTranslator.FromHtml((string)componentProperty.Value);
			}
		}
		TextBox textBox = new TextBox();
		string value = PropertyGridViewTemplate.GetIsTabPressedString() + PropertyGridViewTemplate.GetOnChangeString(componentProperty) + ";Pub.HtmlDesign.HtmlDesignGridView.showSelectColorDialog('" + componentProperty.PropertyIdentifier + "','" + id + "');";
		textBox.Attributes.Add("onkeypress", value);
		textBox.Attributes.Add("onclick", value);
		textBox.Text = ColorTranslator.ToHtml(c);
		textBox.ID = id;
		textBox.Width = Unit.Percentage(85.0);
		return textBox;
	}
}
