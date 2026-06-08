using System;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[DefaultProperty("LineItemsXmlField")]
[ToolboxData("<{0}:MultiLineField runat=server></{0}:MultiLineField>")]
public class MultiLineField : DataControlField
{
	private PropertyDescriptor lineItemsXmlPropertyDescriptor;

	[Category("Appearance")]
	[DefaultValue("")]
	public string LineItemsXmlField
	{
		get
		{
			string text = (string)base.ViewState["LineItemsXmlField"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["LineItemsXmlField"] = value;
			OnFieldChanged();
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string CssClass
	{
		get
		{
			string text = (string)base.ViewState["CssClass"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["CssClass"] = value;
			OnFieldChanged();
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string LineHeadingCssClass
	{
		get
		{
			string text = (string)base.ViewState["LineHeadingCssClass"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["LineHeadingCssClass"] = value;
			OnFieldChanged();
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public string TextCssClass
	{
		get
		{
			string text = (string)base.ViewState["TextCssClass"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["TextCssClass"] = value;
			OnFieldChanged();
		}
	}

	protected override DataControlField CreateField()
	{
		return new MultiLineField();
	}

	public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
	{
		base.InitializeCell(cell, cellType, rowState, rowIndex);
		if (cellType == DataControlCellType.DataCell)
		{
			cell.CssClass = CssClass;
			MultiLineControl multiLineControl = new MultiLineControl();
			multiLineControl.LineValueCssClass = TextCssClass;
			multiLineControl.HeadingCssClass = LineHeadingCssClass;
			multiLineControl.CssClass = CssClass;
			cell.Controls.Add(multiLineControl);
			if ((rowState & DataControlRowState.Insert) == 0)
			{
				multiLineControl.DataBinding += DataBindingEventHandler;
			}
		}
	}

	private void DataBindingEventHandler(object sender, EventArgs e)
	{
		MultiLineControl multiLineControl = sender as MultiLineControl;
		if (multiLineControl.NamingContainer == null)
		{
			throw new InvalidOperationException("No naming container");
		}
		object dataItem = DataBinder.GetDataItem(multiLineControl.NamingContainer);
		if (dataItem == null)
		{
			throw new InvalidOperationException("Data Item not found");
		}
		if (lineItemsXmlPropertyDescriptor == null)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
			lineItemsXmlPropertyDescriptor = DataBindingControlUtilities.GetProperty(properties, LineItemsXmlField);
		}
		string empty = string.Empty;
		if (lineItemsXmlPropertyDescriptor != null)
		{
			empty = DataBindingControlUtilities.GetPropertyValue(dataItem, lineItemsXmlPropertyDescriptor.Name);
			multiLineControl.LineItemsXml = empty;
		}
	}
}
