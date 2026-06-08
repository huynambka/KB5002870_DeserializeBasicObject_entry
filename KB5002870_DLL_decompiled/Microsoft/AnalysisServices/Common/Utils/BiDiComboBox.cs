using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiComboBox : ComboBox
{
	private IntPtr hwndEditControl;

	public bool DrawToRightOnlyWhenRTL { get; set; }

	public BiDiComboBox()
	{
		base.DrawMode = DrawMode.OwnerDrawVariable;
		base.EnabledChanged += BiDiComboBox_EnabledChanged;
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		UpdateHwndEdit();
	}

	protected override void OnDropDownStyleChanged(EventArgs e)
	{
		base.OnDropDownStyleChanged(e);
		UpdateHwndEdit();
	}

	protected override void OnTextChanged(EventArgs e)
	{
		base.OnTextChanged(e);
		UpdateEditLayout();
	}

	protected override void OnDrawItem(DrawItemEventArgs e)
	{
		if (e.Index < 0)
		{
			base.OnDrawItem(e);
		}
		else if (RightToLeft == RightToLeft.Yes && DrawToRightOnlyWhenRTL)
		{
			BiDiListControlUtils.DrawItemToRight(this, base.Items[e.Index], e);
		}
		else
		{
			BiDiListControlUtils.DrawItem(this, base.Items[e.Index], e);
		}
	}

	protected override void OnMeasureItem(MeasureItemEventArgs e)
	{
		if (e.Index < 0)
		{
			base.OnMeasureItem(e);
		}
	}

	private void UpdateHwndEdit()
	{
		hwndEditControl = IntPtr.Zero;
		if (base.DropDownStyle == ComboBoxStyle.DropDown || base.DropDownStyle == ComboBoxStyle.Simple)
		{
			NativeMethods.COMBOBOXINFO pcbi = default(NativeMethods.COMBOBOXINFO);
			pcbi.Size = Marshal.SizeOf(pcbi);
			if (NativeMethods.GetComboBoxInfo(base.Handle, ref pcbi))
			{
				_ = pcbi.HwndEdit == IntPtr.Zero;
				hwndEditControl = pcbi.HwndEdit;
			}
		}
	}

	private void UpdateEditLayout()
	{
		if (!(hwndEditControl == IntPtr.Zero))
		{
			string s = Text;
			BiDiUtils.Category category = BiDiUtils.GetStringBiDiCategory(s);
			if (category == BiDiUtils.Category.Neutral)
			{
				category = ((RightToLeft == RightToLeft.Yes) ? BiDiUtils.Category.RTL : BiDiUtils.Category.LTR);
			}
			IntPtr windowLong = NativeMethods.GetWindowLong(hwndEditControl, -20);
			int num = (int)windowLong;
			int num2 = num;
			num2 &= -12289;
			if (category == BiDiUtils.Category.RTL)
			{
				num2 |= 0x3000;
			}
			if (num != num2)
			{
				NativeMethods.SetWindowLong(hwndEditControl, -20, (IntPtr)num2);
			}
		}
	}

	private void BiDiComboBox_EnabledChanged(object sender, EventArgs e)
	{
		if (base.Enabled)
		{
			BackColor = SystemColors.Window;
			ForeColor = SystemColors.WindowText;
		}
		else
		{
			BackColor = SystemColors.Control;
			ForeColor = SystemColors.ControlText;
		}
	}
}
