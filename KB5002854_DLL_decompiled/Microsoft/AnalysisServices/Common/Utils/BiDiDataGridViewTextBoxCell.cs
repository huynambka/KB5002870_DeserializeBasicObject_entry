using System;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiDataGridViewTextBoxCell : DataGridViewTextBoxCell
{
	private bool? contentSensitiveAlignment;

	public BiDiDataGridViewTextBoxCell()
	{
	}

	public BiDiDataGridViewTextBoxCell(bool contentSensitiveAlignmentInput)
	{
		contentSensitiveAlignment = contentSensitiveAlignmentInput;
	}

	protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
	{
		if (cellStyle == null)
		{
			throw new ArgumentNullException("cellStyle");
		}
		if (!(formattedValue is string))
		{
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);
			return;
		}
		string text = (string)formattedValue;
		BiDiUtils.Category stringBiDiCategory = BiDiUtils.GetStringBiDiCategory(text);
		if (BiDiUtils.DoesCategoryMatchRTL(stringBiDiCategory, base.DataGridView.RightToLeft))
		{
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);
			return;
		}
		DataGridViewPaintParts dataGridViewPaintParts = paintParts & ~(DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.ErrorIcon);
		if (dataGridViewPaintParts != DataGridViewPaintParts.None)
		{
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, dataGridViewPaintParts);
		}
		if ((paintParts & DataGridViewPaintParts.ContentForeground) != DataGridViewPaintParts.None)
		{
			bool isContentSensitiveAlignmentSetting = GetIsContentSensitiveAlignmentSetting();
			Rectangle cellValueBounds = BiDiDataGridViewUtils.GetCellValueBounds(this, cellBounds, cellStyle);
			BiDiDataGridViewUtils.PaintCellText(this, graphics, cellValueBounds, cellState, stringBiDiCategory == BiDiUtils.Category.RTL, isContentSensitiveAlignmentSetting ? (stringBiDiCategory == BiDiUtils.Category.RTL) : (base.DataGridView.RightToLeft == RightToLeft.Yes), text, cellStyle);
		}
		if ((paintParts & DataGridViewPaintParts.ErrorIcon) != DataGridViewPaintParts.None)
		{
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts & DataGridViewPaintParts.ErrorIcon);
		}
	}

	protected override Rectangle GetErrorIconBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
	{
		Rectangle errorIconBounds = base.GetErrorIconBounds(graphics, cellStyle, rowIndex);
		double scaleFactor = DpiCommon.GetScaleFactor(base.DataGridView);
		if (scaleFactor > 1.0)
		{
			errorIconBounds.Width = (int)((double)errorIconBounds.Width * scaleFactor);
			errorIconBounds.Height = (int)((double)errorIconBounds.Height * scaleFactor);
			errorIconBounds.X -= errorIconBounds.Width / 2;
			errorIconBounds.Y -= errorIconBounds.Height / 2;
		}
		return errorIconBounds;
	}

	protected override Rectangle GetContentBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
	{
		if (cellStyle == null)
		{
			throw new ArgumentNullException("cellStyle");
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
		Rectangle cellBounds = new Rectangle(new Point(0, 0), base.GetSize(rowIndex));
		Rectangle cellValueBounds = BiDiDataGridViewUtils.GetCellValueBounds(this, cellBounds, cellStyle);
		bool isContentSensitiveAlignmentSetting = GetIsContentSensitiveAlignmentSetting();
		return BiDiDataGridViewUtils.GetCellTextBounds(cellValueBounds, BiDiUtils.GetStringBiDiCategory(text) == BiDiUtils.Category.RTL, isContentSensitiveAlignmentSetting ? (BiDiUtils.GetStringBiDiCategory(text) == BiDiUtils.Category.RTL) : (base.DataGridView.RightToLeft == RightToLeft.Yes), text, cellStyle);
	}

	private bool GetIsContentSensitiveAlignmentSetting()
	{
		if (contentSensitiveAlignment.HasValue)
		{
			return contentSensitiveAlignment.Value;
		}
		if (base.RowIndex == -1 || base.ColumnIndex == -1)
		{
			return false;
		}
		if (base.DataGridView == null || base.ColumnIndex >= base.DataGridView.ColumnCount)
		{
			return false;
		}
		if (!(base.DataGridView.Columns[base.ColumnIndex].CellTemplate is BiDiDataGridViewTextBoxCell biDiDataGridViewTextBoxCell))
		{
			return false;
		}
		if (biDiDataGridViewTextBoxCell.contentSensitiveAlignment.HasValue)
		{
			return biDiDataGridViewTextBoxCell.contentSensitiveAlignment.Value;
		}
		return false;
	}
}
