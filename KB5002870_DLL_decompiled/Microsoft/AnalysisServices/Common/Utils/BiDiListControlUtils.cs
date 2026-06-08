using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

internal static class BiDiListControlUtils
{
	public static void DrawItem(ListControl listControl, object item, DrawItemEventArgs e)
	{
		e.DrawBackground();
		using (SolidBrush brush = new SolidBrush(e.BackColor))
		{
			e.Graphics.FillRectangle(brush, e.Bounds);
		}
		string itemText = listControl.GetItemText(item);
		TextFormatFlags itemFormatFlags = GetItemFormatFlags(listControl, item);
		TextRenderer.DrawText(e.Graphics, itemText, e.Font, e.Bounds, e.ForeColor, itemFormatFlags);
		e.DrawFocusRectangle();
	}

	public static void DrawItemToRight(ListControl listControl, object item, DrawItemEventArgs e)
	{
		DrawItemToRight(listControl, item, e, e.BackColor, e.ForeColor);
	}

	public static void DrawItemToRight(ListControl listControl, object item, DrawItemEventArgs e, Color backColor, Color foreColor)
	{
		DrawItem(listControl, listControl.GetItemText(item), e, backColor, foreColor, locateAtRight: true);
	}

	public static void DrawItem(ListControl listControl, string text, DrawItemEventArgs e, Color backColor, Color foreColor, bool locateAtRight)
	{
		e.DrawBackground();
		using (SolidBrush brush = new SolidBrush(backColor))
		{
			e.Graphics.FillRectangle(brush, e.Bounds);
		}
		TextFormatFlags flags = (locateAtRight ? TextFormatFlags.Right : TextFormatFlags.Default);
		TextRenderer.DrawText(e.Graphics, text, e.Font, e.Bounds, foreColor, flags);
		e.DrawFocusRectangle();
	}

	public static void MeasureItem(ListControl listControl, object item, MeasureItemEventArgs e)
	{
		string itemText = listControl.GetItemText(item);
		TextFormatFlags itemFormatFlags = GetItemFormatFlags(listControl, item);
		Size size = TextRenderer.MeasureText(e.Graphics, itemText, listControl.Font, Size.Empty, itemFormatFlags);
		e.ItemHeight = size.Height;
		e.ItemWidth = size.Width;
	}

	private static TextFormatFlags GetItemFormatFlags(ListControl listControl, object item)
	{
		if (item == null)
		{
			return TextFormatFlags.Default;
		}
		string itemText = listControl.GetItemText(item);
		TextFormatFlags textFormatFlags = TextFormatFlags.Default;
		BiDiUtils.Category category = BiDiUtils.GetStringBiDiCategory(itemText);
		if (category == BiDiUtils.Category.Neutral)
		{
			category = ((listControl.RightToLeft == RightToLeft.Yes) ? BiDiUtils.Category.RTL : BiDiUtils.Category.LTR);
		}
		if (category == BiDiUtils.Category.RTL)
		{
			textFormatFlags |= TextFormatFlags.RightToLeft;
		}
		if (listControl.RightToLeft == RightToLeft.Yes)
		{
			textFormatFlags |= TextFormatFlags.Right;
		}
		return textFormatFlags;
	}
}
