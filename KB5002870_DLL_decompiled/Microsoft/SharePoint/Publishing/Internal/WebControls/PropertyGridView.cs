using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class PropertyGridView : GridView
{
	internal PropertyGridView()
	{
		ShowHeader = false;
		AutoGenerateColumns = false;
		Width = Unit.Pixel(600);
		BorderWidth = Unit.Pixel(0);
		GridLines = GridLines.None;
		TemplateField field = new TemplateField
		{
			ItemTemplate = new PropertyGridViewTemplate(PropertyColumnType.Name)
		};
		Columns.Add(field);
		TemplateField field2 = new TemplateField
		{
			ItemTemplate = new PropertyGridViewTemplate(PropertyColumnType.Value)
		};
		Columns.Add(field2);
	}

	protected override void OnRowDataBound(GridViewRowEventArgs e)
	{
		base.OnRowDataBound(e);
		if (!(e.Row.DataItem is ComponentProperty componentProperty))
		{
			return;
		}
		checked
		{
			switch (componentProperty.GridRowType)
			{
			case PropertyGridRowType.Header:
			{
				e.Row.CssClass = "ms-propertygrid-rowheader";
				e.Row.Attributes.Add("onclick", "javascript:collapseExpand(this);");
				int num2 = 0;
				{
					foreach (TableCell cell in e.Row.Cells)
					{
						cell.CssClass = "ms-propertygrid-cellheader-" + num2;
						num2++;
					}
					break;
				}
			}
			case PropertyGridRowType.Element:
			{
				e.Row.CssClass = "ms-propertygrid-rownormal";
				e.Row.Style.Add("display", "none");
				int num = 0;
				{
					foreach (TableCell cell2 in e.Row.Cells)
					{
						cell2.CssClass = "ms-propertygrid-cellnormal-" + num;
						num++;
					}
					break;
				}
			}
			}
		}
	}

	protected override void InitializePager(GridViewRow row, int columnSpan, PagedDataSource pagedDataSource)
	{
		base.InitializePager(row, columnSpan, pagedDataSource);
	}
}
