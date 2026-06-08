using System;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiDataGridViewColumnHeaderCell : DataGridViewColumnHeaderCell
{
	private bool contentSensitiveAlignment;

	public BiDiDataGridViewColumnHeaderCell()
	{
	}

	public BiDiDataGridViewColumnHeaderCell(bool contentSensitiveAlignment)
	{
		this.contentSensitiveAlignment = contentSensitiveAlignment;
	}

	protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates dataGridViewElementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
	{
		if (cellStyle == null)
		{
			throw new ArgumentNullException("cellStyle");
		}
		if (!(formattedValue is string))
		{
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, dataGridViewElementState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);
			return;
		}
		string text = (string)formattedValue;
		BiDiUtils.Category stringBiDiCategory = BiDiUtils.GetStringBiDiCategory(text);
		if (BiDiUtils.DoesCategoryMatchRTL(stringBiDiCategory, base.DataGridView.RightToLeft))
		{
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, dataGridViewElementState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);
			return;
		}
		DataGridViewPaintParts dataGridViewPaintParts = paintParts & ~DataGridViewPaintParts.ContentForeground;
		if (dataGridViewPaintParts != DataGridViewPaintParts.None)
		{
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, dataGridViewElementState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, dataGridViewPaintParts);
		}
		if ((paintParts & DataGridViewPaintParts.ContentForeground) != DataGridViewPaintParts.None)
		{
			Rectangle cellValueBounds = BiDiDataGridViewUtils.GetCellValueBounds(this, cellBounds, cellStyle);
			BiDiDataGridViewUtils.PaintCellText(this, graphics, cellValueBounds, dataGridViewElementState, BiDiDataGridViewUtils.GetRightToLeftFromCellCategory(this, stringBiDiCategory) == RightToLeft.Yes, contentSensitiveAlignment ? (stringBiDiCategory == BiDiUtils.Category.RTL) : (base.DataGridView.RightToLeft == RightToLeft.Yes), text, cellStyle);
		}
	}

	protected override Rectangle GetContentBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
	{
		if (cellStyle == null)
		{
			throw new ArgumentNullException("cellStyle");
		}
		if (rowIndex != -1)
		{
			throw new ArgumentOutOfRangeException("rowIndex");
		}
		if (base.DataGridView == null || rowIndex < 0 || base.OwningColumn == null)
		{
			return Rectangle.Empty;
		}
		object value = GetValue(rowIndex);
		object formattedValue = GetFormattedValue(value, rowIndex, ref cellStyle, null, null, DataGridViewDataErrorContexts.Formatting);
		if (!(formattedValue is string))
		{
			return base.GetContentBounds(graphics, cellStyle, rowIndex);
		}
		string text = (string)formattedValue;
		if (BiDiUtils.DoesCategoryMatchRTL(BiDiUtils.GetStringBiDiCategory(text), base.DataGridView.RightToLeft))
		{
			return base.GetContentBounds(graphics, cellStyle, rowIndex);
		}
		Rectangle cellBounds = new Rectangle(new Point(0, 0), GetSize(rowIndex));
		Rectangle cellValueBounds = BiDiDataGridViewUtils.GetCellValueBounds(this, cellBounds, cellStyle);
		return BiDiDataGridViewUtils.GetCellTextBounds(cellValueBounds, BiDiDataGridViewUtils.GetRightToLeftFromCellCategory(this, BiDiUtils.GetStringBiDiCategory(text)) == RightToLeft.Yes, contentSensitiveAlignment ? (BiDiUtils.GetStringBiDiCategory(text) == BiDiUtils.Category.RTL) : (base.DataGridView.RightToLeft == RightToLeft.Yes), text, cellStyle);
	}
}
