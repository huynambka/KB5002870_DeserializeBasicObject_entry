using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("E4F1FD5E-32A3-4DD8-9D38-7B1B8237F893")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebSmartTasksSite
{
	void OnBeginSmartTasksAction();

	void OnCloseSmartTasks();

	void OnEndSmartTasksAction();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool TranslateAcceleratorAsACmd([In][MarshalAs(UnmanagedType.Struct)] ref MSG msg);
}
