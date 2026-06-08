using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("86F33FB2-00C5-481B-903F-26B14471EB45")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteAsyncSoapCallback
{
	void OnComplete([In][MarshalAs(UnmanagedType.LPWStr)] string result);

	void OnTransactionFailed([In][MarshalAs(UnmanagedType.LPWStr)] string errorMessage);
}
