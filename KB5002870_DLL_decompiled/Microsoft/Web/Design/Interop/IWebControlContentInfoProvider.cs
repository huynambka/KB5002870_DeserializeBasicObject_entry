using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("5D278DB4-ED11-41E1-B3A2-3DFB64F00380")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IWebControlContentInfoProvider
{
	void Initialize([In][MarshalAs(UnmanagedType.Interface)] IWebRegisterDirectiveManager registerDirectiveManager, [In][MarshalAs(UnmanagedType.Interface)] IRemoteAuthoringService remoteAuthoringService);

	void Dispose();

	void Reset();

	void ResetRegisterDirectiveManager([In][MarshalAs(UnmanagedType.Interface)] IWebRegisterDirectiveManager registerDirectiveManager);

	[return: MarshalAs(UnmanagedType.I4)]
	ControlContentType PushTag([MarshalAs(UnmanagedType.LPWStr)] string tagName);

	[return: MarshalAs(UnmanagedType.I4)]
	ControlContentType PopTag();

	[return: MarshalAs(UnmanagedType.BStr)]
	string PeekCurrentTagName();
}
