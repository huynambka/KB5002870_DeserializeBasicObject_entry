using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("AECCB632-7BA3-4AC4-BB7A-96C81DAE39D2")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebSmartTasksProvider
{
	[return: MarshalAs(UnmanagedType.Bool)]
	bool ActionPanelCannotBeClosed();

	void CloseActionPanel();

	void Destroy();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetControlTypeName();

	[return: MarshalAs(UnmanagedType.Interface)]
	DesignerActionListCollection GetDesignerActionLists();

	[return: MarshalAs(UnmanagedType.Interface)]
	Font GetPanelFont();

	[return: MarshalAs(UnmanagedType.Interface)]
	IServiceProvider GetServiceProvider();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool HasActions();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsInTemplateMode();

	void LaunchActionPanel([In] IntPtr hwndOwner, [In][MarshalAs(UnmanagedType.Struct)] RECT rcAnchor, [In][MarshalAs(UnmanagedType.Bool)] bool rtl, [MarshalAs(UnmanagedType.I4)] out int dockEdge);

	void MoveActionPanel([In][MarshalAs(UnmanagedType.Struct)] RECT rcAnchor, [In][MarshalAs(UnmanagedType.Bool)] bool rtl, [MarshalAs(UnmanagedType.I4)] out int dockEdge);

	void OnBeginSmartTasksAction();

	void OnCloseSmartTasks([In][MarshalAs(UnmanagedType.Interface)] object sender, [In][MarshalAs(UnmanagedType.Interface)] EventArgs e);

	void OnEndSmartTasksAction();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool TranslateAcceleratorAsACmd([In][MarshalAs(UnmanagedType.Struct)] ref MSG msg);
}
