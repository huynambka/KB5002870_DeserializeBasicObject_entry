using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

internal sealed class LayoutUtils
{
	private LayoutUtils()
	{
	}

	public static int GetPreferredLabelHeight(Label label)
	{
		return GetPreferredLabelHeight(label, label.Width);
	}

	public static int GetPreferredLabelHeight(Label label, int requiredWidth)
	{
		using Graphics graphics = Graphics.FromHwnd(label.Handle);
		if (label.UseCompatibleTextRendering)
		{
			return graphics.MeasureString(label.Text, label.Font, label.Width).ToSize().Height;
		}
		return TextRenderer.MeasureText(graphics, label.Text, label.Font, new Size(requiredWidth, int.MaxValue), TextFormatFlags.WordBreak).Height;
	}

	public static void MirrorControl(Control c)
	{
		c.Left = c.Parent.Right - c.Parent.Padding.Left - c.Margin.Left - c.Width;
		if ((c.Anchor & AnchorStyles.Left) == 0 || (c.Anchor & AnchorStyles.Right) == 0)
		{
			c.Anchor &= ~AnchorStyles.Left;
			c.Anchor |= AnchorStyles.Right;
		}
	}

	public static void MirrorControl(Control c, Control pivot)
	{
		c.Left = pivot.Right - c.Width;
		if ((c.Anchor & AnchorStyles.Left) == 0 || (c.Anchor & AnchorStyles.Right) == 0)
		{
			c.Anchor &= ~AnchorStyles.Left;
			c.Anchor |= AnchorStyles.Right;
		}
	}

	public static void UnmirrorControl(Control c)
	{
		c.Left = c.Parent.Left + c.Parent.Padding.Left + c.Margin.Left;
		if ((c.Anchor & AnchorStyles.Left) == 0 || (c.Anchor & AnchorStyles.Right) == 0)
		{
			c.Anchor &= ~AnchorStyles.Right;
			c.Anchor |= AnchorStyles.Left;
		}
	}

	public static void UnmirrorControl(Control c, Control pivot)
	{
		c.Left = pivot.Left;
		if ((c.Anchor & AnchorStyles.Left) == 0 || (c.Anchor & AnchorStyles.Right) == 0)
		{
			c.Anchor &= ~AnchorStyles.Right;
			c.Anchor |= AnchorStyles.Left;
		}
	}
}
