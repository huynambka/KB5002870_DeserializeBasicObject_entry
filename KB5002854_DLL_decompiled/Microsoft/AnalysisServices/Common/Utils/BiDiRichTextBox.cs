using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiRichTextBox : RichTextBox
{
	private bool isControlRightToLeft;

	private bool isInternalRtlChange;

	private bool isRtlSettingChanging;

	public override RightToLeft RightToLeft
	{
		get
		{
			return base.RightToLeft;
		}
		set
		{
			try
			{
				isRtlSettingChanging = true;
				base.RightToLeft = value;
			}
			finally
			{
				isRtlSettingChanging = false;
			}
			if (!isInternalRtlChange)
			{
				isControlRightToLeft = base.RightToLeft == RightToLeft.Yes;
			}
		}
	}

	protected override CreateParams CreateParams
	{
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		get
		{
			CreateParams createParams = base.CreateParams;
			if (isControlRightToLeft)
			{
				createParams.ExStyle |= 16384;
			}
			else
			{
				createParams.ExStyle &= -16385;
			}
			return createParams;
		}
	}

	public bool InComposition => ImmContext.InComposition(base.Handle);

	protected override void OnTextChanged(EventArgs e)
	{
		base.OnTextChanged(e);
		BiDiUtils.Category stringBiDiCategory = BiDiUtils.GetStringBiDiCategory(Text);
		if (!BiDiUtils.DoesCategoryMatchRTL(stringBiDiCategory, RightToLeft))
		{
			try
			{
				SetRedraw(this, redraw: false);
				isInternalRtlChange = true;
				int start = base.SelectionStart;
				int length = SelectionLength;
				RightToLeft = BiDiUtils.CategoryToRTL(stringBiDiCategory);
				Select(start, length);
				ScrollToCaret();
			}
			finally
			{
				isInternalRtlChange = false;
				SetRedraw(this, redraw: true);
				Refresh();
			}
		}
	}

	protected override void OnValidating(CancelEventArgs e)
	{
		if (!isRtlSettingChanging)
		{
			base.OnValidating(e);
		}
	}

	protected override void OnLostFocus(EventArgs e)
	{
		if (!isRtlSettingChanging)
		{
			base.OnLostFocus(e);
		}
	}

	internal static void SetRedraw(Control control, bool redraw)
	{
		if (control.Handle != IntPtr.Zero)
		{
			NativeMethods.SendMessage(control.Handle, 11u, redraw ? ((IntPtr)1) : IntPtr.Zero, IntPtr.Zero);
		}
	}
}
