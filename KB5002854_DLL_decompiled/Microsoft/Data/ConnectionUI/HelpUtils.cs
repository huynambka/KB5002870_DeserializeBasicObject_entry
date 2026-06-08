using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

internal sealed class HelpUtils
{
	private HelpUtils()
	{
	}

	public static bool IsContextHelpMessage(ref Message m)
	{
		if (m.Msg == 274)
		{
			return ((int)m.WParam & 0xFFF0) == 61824;
		}
		return false;
	}

	public static void TranslateContextHelpMessage(Form f, ref Message m)
	{
		Control activeControl = GetActiveControl(f);
		if (activeControl != null)
		{
			m.HWnd = activeControl.Handle;
			m.Msg = 83;
			m.WParam = IntPtr.Zero;
			NativeMethods.HELPINFO hELPINFO = new NativeMethods.HELPINFO();
			hELPINFO.iContextType = 1;
			hELPINFO.iCtrlId = f.Handle.ToInt32();
			hELPINFO.hItemHandle = activeControl.Handle;
			hELPINFO.dwContextId = 0;
			hELPINFO.MousePos.x = NativeMethods.LOWORD((int)m.LParam);
			hELPINFO.MousePos.y = NativeMethods.HIWORD((int)m.LParam);
			m.LParam = Marshal.AllocHGlobal(Marshal.SizeOf(hELPINFO));
			Marshal.StructureToPtr(hELPINFO, m.LParam, fDeleteOld: false);
		}
	}

	public static Control GetActiveControl(Form f)
	{
		Control control = f;
		ContainerControl containerControl = null;
		while (control is ContainerControl { ActiveControl: not null } containerControl2)
		{
			control = containerControl2.ActiveControl;
		}
		return control;
	}
}
