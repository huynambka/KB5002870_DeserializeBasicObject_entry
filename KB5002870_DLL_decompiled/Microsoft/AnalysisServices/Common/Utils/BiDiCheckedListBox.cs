using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiCheckedListBox : CheckedListBox
{
	private int idealCheckSize = 13;

	public override DrawMode DrawMode
	{
		get
		{
			return DrawMode.OwnerDrawVariable;
		}
		set
		{
		}
	}

	protected override void OnDrawItem(DrawItemEventArgs e)
	{
		if (Font.Height < 0)
		{
			Font = Control.DefaultFont;
		}
		if (e.Index < 0 || e.Index >= base.Items.Count)
		{
			return;
		}
		object item = base.Items[e.Index];
		Rectangle bounds = e.Bounds;
		int num = 1;
		int num2 = Font.Height + 2 * num;
		ButtonState buttonState = ButtonState.Normal;
		if (!base.ThreeDCheckBoxes)
		{
			buttonState |= ButtonState.Flat;
		}
		switch (GetItemCheckState(e.Index))
		{
		case CheckState.Checked:
			buttonState |= ButtonState.Checked;
			break;
		case CheckState.Indeterminate:
			buttonState |= ButtonState.Checked | ButtonState.Inactive;
			break;
		}
		if (Application.RenderWithVisualStyles)
		{
			CheckBoxState checkBoxStateFromButtonState = GetCheckBoxStateFromButtonState(buttonState, e.State);
			idealCheckSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, checkBoxStateFromButtonState).Width;
		}
		int num3 = Math.Max((num2 - idealCheckSize) / 2, 0);
		if (num3 + idealCheckSize > bounds.Height)
		{
			num3 = bounds.Height - idealCheckSize;
		}
		Rectangle rectangle = new Rectangle(bounds.X + num, bounds.Y + num3, idealCheckSize, idealCheckSize);
		if (RightToLeft == RightToLeft.Yes)
		{
			rectangle.X = bounds.X + bounds.Width - idealCheckSize - num;
		}
		if (Application.RenderWithVisualStyles)
		{
			CheckBoxState checkBoxStateFromButtonState2 = GetCheckBoxStateFromButtonState(buttonState, e.State);
			CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(rectangle.X, rectangle.Y), checkBoxStateFromButtonState2);
		}
		else
		{
			ControlPaint.DrawCheckBox(e.Graphics, rectangle, buttonState);
		}
		Rectangle rectangle2 = new Rectangle(bounds.X + idealCheckSize + num * 2, bounds.Y, bounds.Width - (idealCheckSize + num * 2), bounds.Height);
		if (RightToLeft == RightToLeft.Yes)
		{
			rectangle2.X = bounds.X;
		}
		string text = "";
		Color color = ((SelectionMode != SelectionMode.None) ? e.BackColor : BackColor);
		Color foreColor = ((SelectionMode != SelectionMode.None) ? e.ForeColor : ForeColor);
		if (!base.Enabled)
		{
			foreColor = SystemColors.GrayText;
		}
		Font font = Font;
		text = GetItemText(item);
		if (SelectionMode != SelectionMode.None && (e.State & DrawItemState.Selected) == DrawItemState.Selected)
		{
			if (base.Enabled)
			{
				color = SystemColors.Highlight;
				foreColor = SystemColors.HighlightText;
			}
			else
			{
				color = SystemColors.InactiveBorder;
				foreColor = SystemColors.GrayText;
			}
		}
		using (Brush brush = new SolidBrush(color))
		{
			e.Graphics.FillRectangle(brush, rectangle2);
		}
		Rectangle bounds2 = new Rectangle(rectangle2.X + 1, rectangle2.Y, rectangle2.Width - 1, rectangle2.Height - num * 2);
		TextFormatFlags textFormatFlags = TextFormatFlags.Default;
		textFormatFlags |= TextFormatFlags.NoPrefix;
		if (RightToLeft == RightToLeft.Yes)
		{
			textFormatFlags |= TextFormatFlags.Right;
		}
		BiDiUtils.Category stringBiDiCategory = BiDiUtils.GetStringBiDiCategory(text);
		if (stringBiDiCategory == BiDiUtils.Category.RTL || (stringBiDiCategory == BiDiUtils.Category.Neutral && RightToLeft == RightToLeft.Yes))
		{
			textFormatFlags |= TextFormatFlags.RightToLeft;
		}
		TextRenderer.DrawText(e.Graphics, text, font, bounds2, foreColor, textFormatFlags);
		if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
		{
			ControlPaint.DrawFocusRectangle(e.Graphics, rectangle2, foreColor, color);
		}
	}

	private CheckBoxState GetCheckBoxStateFromButtonState(ButtonState buttonState, DrawItemState itemState)
	{
		bool flag = (itemState & DrawItemState.HotLight) == DrawItemState.HotLight;
		if ((buttonState & ButtonState.Checked) == ButtonState.Checked)
		{
			if ((buttonState & ButtonState.Pushed) == ButtonState.Pushed)
			{
				return CheckBoxState.CheckedPressed;
			}
			if ((buttonState & ButtonState.Inactive) == ButtonState.Inactive)
			{
				return CheckBoxState.CheckedDisabled;
			}
			if (flag)
			{
				return CheckBoxState.CheckedHot;
			}
			return CheckBoxState.CheckedNormal;
		}
		if ((buttonState & ButtonState.Pushed) == ButtonState.Pushed)
		{
			return CheckBoxState.UncheckedPressed;
		}
		if ((buttonState & ButtonState.Inactive) == ButtonState.Inactive)
		{
			return CheckBoxState.UncheckedDisabled;
		}
		if (flag)
		{
			return CheckBoxState.UncheckedHot;
		}
		return CheckBoxState.UncheckedNormal;
	}
}
