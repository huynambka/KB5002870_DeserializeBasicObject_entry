using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class PropertyGridViewTemplate : ITemplate
{
	private PropertyColumnType columnType;

	private static IList<IComponentGridValueCellRenderer> gridValueRendererList;

	internal static IList<IComponentGridValueCellRenderer> GridValueRendererList
	{
		get
		{
			if (gridValueRendererList == null)
			{
				gridValueRendererList = new List<IComponentGridValueCellRenderer>();
				gridValueRendererList.Add(new CellValueRendererBoolean());
				gridValueRendererList.Add(new CellValueRendererEnum());
				gridValueRendererList.Add(new CellValueRendererColor());
			}
			return gridValueRendererList;
		}
	}

	internal PropertyGridViewTemplate(PropertyColumnType columnType)
	{
		this.columnType = columnType;
	}

	public void InstantiateIn(Control container)
	{
		Literal literal = new Literal();
		literal.DataBinding += OnDisplayCell;
		container.Controls.Add(literal);
	}

	private void OnDisplayCell(object sender, EventArgs e)
	{
		if (!(sender is Literal literal))
		{
			return;
		}
		if (!(DataBinder.GetDataItem(literal.NamingContainer) is ComponentProperty componentProperty))
		{
			literal.Text = Resources.GetString("HtmlDesignGridViewPropertyNull");
			return;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		switch (componentProperty.GridRowType)
		{
		case PropertyGridRowType.Header:
			if (columnType == PropertyColumnType.Name)
			{
				HyperLink hyperLink = new HyperLink();
				if (string.Compare(componentProperty.Name, ComponentPropertyGroup.DesignerImportantPropertiesCategory, StringComparison.OrdinalIgnoreCase) == 0)
				{
					hyperLink.CssClass = "ms-propertygrid-groupname ms-propertygroup-important";
				}
				else
				{
					hyperLink.CssClass = "ms-propertygrid-groupname";
				}
				hyperLink.NavigateUrl = "javascript:{}";
				hyperLink.Style.Value = "a:link {text-decoration: none;};a:visited {text-decoration: none;};a:hover {text-decoration: none;};a:active {text-decoration: none;};color: #000000;";
				hyperLink.Text = SPHttpUtility.HtmlEncode(componentProperty.Name);
				hyperLink.RenderControl(htmlTextWriter);
			}
			else
			{
				Label label3 = new Label();
				label3.CssClass = "ms-propertygrid-groupvalue";
				label3.RenderControl(htmlTextWriter);
			}
			break;
		case PropertyGridRowType.Element:
			switch (columnType)
			{
			case PropertyColumnType.Value:
			{
				Label label2 = new Label();
				label2.CssClass = "ms-propertygrid-value";
				label2.Text = RenderPropertyValue(componentProperty);
				label2.RenderControl(htmlTextWriter);
				break;
			}
			case PropertyColumnType.Name:
			{
				Label label = new Label();
				label.ID = "Name_" + componentProperty.PropertyIdentifier;
				if (componentProperty.IsCustomValue)
				{
					label.Style.Add("font-weight", "bold");
				}
				label.CssClass = "ms-propertygrid-name";
				label.Text = SPHttpUtility.HtmlEncode(componentProperty.Name);
				label.RenderControl(htmlTextWriter);
				break;
			}
			}
			break;
		}
		htmlTextWriter.Flush();
		literal.Text = stringWriter.ToString();
	}

	private static string RenderPropertyValue(ComponentProperty componentProperty)
	{
		IComponentGridValueCellRenderer componentGridValueCellRenderer = null;
		foreach (IComponentGridValueCellRenderer gridValueRenderer in GridValueRendererList)
		{
			if (gridValueRenderer.HandlesType(componentProperty.PropertyType))
			{
				componentGridValueCellRenderer = gridValueRenderer;
				break;
			}
		}
		if (componentGridValueCellRenderer == null)
		{
			componentGridValueCellRenderer = new CellValueRendererDefault();
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		HiddenField hiddenField = new HiddenField();
		hiddenField.ID = "sys_changed:" + componentProperty.PropertyIdentifier;
		hiddenField.Value = "0";
		WebControl cellViewRenderer = componentGridValueCellRenderer.GetCellViewRenderer(componentProperty, "ComponentPropertyValue_" + componentProperty.PropertyIdentifier);
		if (componentProperty.IsCustomValue)
		{
			cellViewRenderer.Style.Add("font-weight", "bold");
			if (ComponentPropertyGridControl.IsNewValue(componentProperty.PropertyIdentifier))
			{
				hiddenField.Value = "1";
			}
			else
			{
				hiddenField.Value = "2";
			}
		}
		cellViewRenderer.RenderControl(htmlTextWriter);
		hiddenField.RenderControl(htmlTextWriter);
		htmlTextWriter.Flush();
		return stringWriter.ToString();
	}

	internal static string GetIsTabPressedString()
	{
		return "if (Pub.HtmlDesign.HtmlDesignGridView.isTabPressed(event)){ return true;};";
	}

	internal static string GetOnChangeString(ComponentProperty componentProperty)
	{
		return "Pub.HtmlDesign.HtmlDesignGridView.changeGridCellValue('" + componentProperty.PropertyIdentifier + "');";
	}
}
