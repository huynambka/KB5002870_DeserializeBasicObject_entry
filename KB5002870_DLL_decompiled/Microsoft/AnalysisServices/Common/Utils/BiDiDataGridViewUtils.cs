using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Microsoft.AnalysisServices.Common.Utils;

internal static class BiDiDataGridViewUtils
{
	private static VisualStyleRenderer columnHeaderCellVisualStyleRenderer;

	public static VisualStyleRenderer ColumnHeaderCellVisualStyleRenderer
	{
		get
		{
			if (columnHeaderCellVisualStyleRenderer == null)
			{
				columnHeaderCellVisualStyleRenderer = new VisualStyleRenderer(VisualStyleElement.Header.Item.Normal);
			}
			return columnHeaderCellVisualStyleRenderer;
		}
	}

	internal static TextFormatFlags ComputeTextFormatFlagsForCellStyleAlignment(bool rightToLeftText, bool rightToLeftAlignment, DataGridViewContentAlignment alignment, DataGridViewTriState wrapMode)
	{
		TextFormatFlags textFormatFlags;
		switch (alignment)
		{
		case DataGridViewContentAlignment.TopLeft:
			textFormatFlags = TextFormatFlags.Default;
			textFormatFlags = ((!rightToLeftAlignment) ? textFormatFlags : (textFormatFlags | TextFormatFlags.Right));
			break;
		case DataGridViewContentAlignment.TopCenter:
			textFormatFlags = TextFormatFlags.HorizontalCenter;
			break;
		case DataGridViewContentAlignment.TopRight:
			textFormatFlags = TextFormatFlags.Default;
			textFormatFlags = ((!rightToLeftAlignment) ? (textFormatFlags | TextFormatFlags.Right) : textFormatFlags);
			break;
		case DataGridViewContentAlignment.MiddleLeft:
			textFormatFlags = TextFormatFlags.VerticalCenter;
			textFormatFlags = ((!rightToLeftAlignment) ? textFormatFlags : (textFormatFlags | TextFormatFlags.Right));
			break;
		case DataGridViewContentAlignment.MiddleCenter:
			textFormatFlags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
			break;
		case DataGridViewContentAlignment.MiddleRight:
			textFormatFlags = TextFormatFlags.VerticalCenter;
			textFormatFlags = ((!rightToLeftAlignment) ? (textFormatFlags | TextFormatFlags.Right) : textFormatFlags);
			break;
		case DataGridViewContentAlignment.BottomLeft:
			textFormatFlags = TextFormatFlags.Bottom;
			textFormatFlags = ((!rightToLeftAlignment) ? textFormatFlags : (textFormatFlags | TextFormatFlags.Right));
			break;
		case DataGridViewContentAlignment.BottomCenter:
			textFormatFlags = TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter;
			break;
		case DataGridViewContentAlignment.BottomRight:
			textFormatFlags = TextFormatFlags.Bottom;
			textFormatFlags = ((!rightToLeftAlignment) ? (textFormatFlags | TextFormatFlags.Right) : textFormatFlags);
			break;
		default:
			textFormatFlags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
			break;
		}
		textFormatFlags = ((wrapMode != DataGridViewTriState.False) ? (textFormatFlags | TextFormatFlags.WordBreak) : (textFormatFlags | TextFormatFlags.SingleLine));
		textFormatFlags |= TextFormatFlags.NoPrefix;
		textFormatFlags |= TextFormatFlags.PreserveGraphicsClipping;
		if (rightToLeftText)
		{
			textFormatFlags |= TextFormatFlags.RightToLeft;
		}
		return textFormatFlags;
	}

	internal static Rectangle GetCellValueBounds(DataGridViewCell cell, Rectangle cellBounds, DataGridViewCellStyle cellStyle)
	{
		Rectangle result = cellBounds;
		if (cellStyle.Padding != Padding.Empty)
		{
			if (cell.DataGridView.RightToLeft == RightToLeft.Yes)
			{
				result.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
			}
			else
			{
				result.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
			}
			result.Width -= cellStyle.Padding.Horizontal;
			result.Height -= cellStyle.Padding.Vertical;
		}
		return result;
	}

	internal static void PaintCellText(DataGridViewCell cell, Graphics graphics, Rectangle cellValueBounds, DataGridViewElementStates cellState, bool rightToLeftText, bool rightToLeftAlignment, string cellText, DataGridViewCellStyle cellStyle)
	{
		bool flag = (cellState & DataGridViewElementStates.Selected) != 0;
		Color foreColor = ((cell.RowIndex != -1 || cell.ColumnIndex < 0 || !cell.DataGridView.EnableHeadersVisualStyles || !Application.RenderWithVisualStyles) ? (flag ? cellStyle.SelectionForeColor : cellStyle.ForeColor) : ColumnHeaderCellVisualStyleRenderer.GetColor(ColorProperty.TextColor));
		if (cellValueBounds.Width > 0 && cellValueBounds.Height > 0)
		{
			TextFormatFlags textFormatFlags = ComputeTextFormatFlagsForCellStyleAlignment(rightToLeftText, rightToLeftAlignment, cellStyle.Alignment, cellStyle.WrapMode);
			if ((textFormatFlags & TextFormatFlags.SingleLine) != TextFormatFlags.Default)
			{
				textFormatFlags |= TextFormatFlags.EndEllipsis;
			}
			TextRenderer.DrawText(graphics, cellText, cellStyle.Font, cellValueBounds, foreColor, textFormatFlags);
		}
	}

	internal static Rectangle GetCellTextBounds(Rectangle cellBounds, bool rightToLeftText, bool rightToLeftAlignment, string text, DataGridViewCellStyle cellStyle)
	{
		TextFormatFlags textFormatFlags = ComputeTextFormatFlagsForCellStyleAlignment(rightToLeftText, rightToLeftAlignment, cellStyle.Alignment, cellStyle.WrapMode);
		Font font = cellStyle.Font;
		if ((textFormatFlags & TextFormatFlags.SingleLine) != TextFormatFlags.Default && TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue), textFormatFlags).Width > cellBounds.Width)
		{
			textFormatFlags |= TextFormatFlags.EndEllipsis;
		}
		Size size = new Size(cellBounds.Width, cellBounds.Height);
		Size size2 = TextRenderer.MeasureText(text, font, size, textFormatFlags);
		if (size2.Width > size.Width)
		{
			size2.Width = size.Width;
		}
		if (size2.Height > size.Height)
		{
			size2.Height = size.Height;
		}
		if (size2 == size)
		{
			return cellBounds;
		}
		return new Rectangle(GetTextLocation(cellBounds, size2, textFormatFlags, cellStyle), size2);
	}

	internal static Point GetTextLocation(Rectangle cellBounds, Size sizeText, TextFormatFlags flags, DataGridViewCellStyle cellStyle)
	{
		Point result = new Point(0, 0);
		DataGridViewContentAlignment dataGridViewContentAlignment = cellStyle.Alignment;
		if ((flags & TextFormatFlags.RightToLeft) != TextFormatFlags.Default)
		{
			switch (dataGridViewContentAlignment)
			{
			case DataGridViewContentAlignment.TopLeft:
				dataGridViewContentAlignment = DataGridViewContentAlignment.TopRight;
				break;
			case DataGridViewContentAlignment.TopRight:
				dataGridViewContentAlignment = DataGridViewContentAlignment.TopLeft;
				break;
			case DataGridViewContentAlignment.MiddleLeft:
				dataGridViewContentAlignment = DataGridViewContentAlignment.MiddleRight;
				break;
			case DataGridViewContentAlignment.MiddleRight:
				dataGridViewContentAlignment = DataGridViewContentAlignment.MiddleLeft;
				break;
			case DataGridViewContentAlignment.BottomLeft:
				dataGridViewContentAlignment = DataGridViewContentAlignment.BottomRight;
				break;
			case DataGridViewContentAlignment.BottomRight:
				dataGridViewContentAlignment = DataGridViewContentAlignment.BottomLeft;
				break;
			}
		}
		switch (dataGridViewContentAlignment)
		{
		case DataGridViewContentAlignment.TopLeft:
			result.X = cellBounds.X;
			result.Y = cellBounds.Y;
			break;
		case DataGridViewContentAlignment.TopCenter:
			result.X = cellBounds.X + (cellBounds.Width - sizeText.Width) / 2;
			result.Y = cellBounds.Y;
			break;
		case DataGridViewContentAlignment.TopRight:
			result.X = cellBounds.Right - sizeText.Width;
			result.Y = cellBounds.Y;
			break;
		case DataGridViewContentAlignment.MiddleLeft:
			result.X = cellBounds.X;
			result.Y = cellBounds.Y + (cellBounds.Height - sizeText.Height) / 2;
			break;
		case DataGridViewContentAlignment.MiddleCenter:
			result.X = cellBounds.X + (cellBounds.Width - sizeText.Width) / 2;
			result.Y = cellBounds.Y + (cellBounds.Height - sizeText.Height) / 2;
			break;
		case DataGridViewContentAlignment.MiddleRight:
			result.X = cellBounds.Right - sizeText.Width;
			result.Y = cellBounds.Y + (cellBounds.Height - sizeText.Height) / 2;
			break;
		case DataGridViewContentAlignment.BottomLeft:
			result.X = cellBounds.X;
			result.Y = cellBounds.Bottom - sizeText.Height;
			break;
		case DataGridViewContentAlignment.BottomCenter:
			result.X = cellBounds.X + (cellBounds.Width - sizeText.Width) / 2;
			result.Y = cellBounds.Bottom - sizeText.Height;
			break;
		case DataGridViewContentAlignment.BottomRight:
			result.X = cellBounds.Right - sizeText.Width;
			result.Y = cellBounds.Bottom - sizeText.Height;
			break;
		}
		return result;
	}

	internal static RightToLeft GetRightToLeftFromCellCategory(DataGridViewCell cell, BiDiUtils.Category category)
	{
		return category switch
		{
			BiDiUtils.Category.LTR => RightToLeft.No, 
			BiDiUtils.Category.RTL => RightToLeft.Yes, 
			_ => cell.DataGridView.RightToLeft, 
		};
	}
}
