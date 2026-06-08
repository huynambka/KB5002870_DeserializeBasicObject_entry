using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("3221FE09-D4E6-49D3-8361-EC8E94E1B30D")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteProxyStateListener
{
	void OnActionPanelStateChanged([MarshalAs(UnmanagedType.Bool)] out bool disconnectListener);

	void OnDestroyingProxyObject([MarshalAs(UnmanagedType.Bool)] out bool disconnectListener);

	void OnTransactionStateChanged([In][MarshalAs(UnmanagedType.Bool)] bool needsUpdate, [In][MarshalAs(UnmanagedType.Bool)] bool updateInProgress, [In][MarshalAs(UnmanagedType.Bool)] bool error, [MarshalAs(UnmanagedType.Bool)] out bool disconnectListener);
}
