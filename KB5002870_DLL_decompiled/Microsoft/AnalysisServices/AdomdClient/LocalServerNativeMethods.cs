using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class LocalServerNativeMethods
{
	private LocalServerNativeMethods()
	{
	}

	[DllImport("msmgdsrv_xl.dll")]
	public static extern void MSMDLocalStreamClose();

	[DllImport("msmgdsrv_xl.dll")]
	public static extern void MSMDLocalStreamCloseBase();

	[DllImport("msmgdsrv_xl.dll")]
	public static extern int MSMDLocalStreamRead([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)][Out] byte[] buffer, [In][MarshalAs(UnmanagedType.I4)] int offset, [In][MarshalAs(UnmanagedType.I4)] int size);

	[DllImport("msmgdsrv_xl.dll")]
	public static extern void MSMDLocalStreamWrite([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer, [In][MarshalAs(UnmanagedType.I4)] int offset, [In][MarshalAs(UnmanagedType.I4)] int size);

	[DllImport("msmgdsrv_xl.dll")]
	public static extern void MSMDLocalStreamWriteEndOfMessage();

	[DllImport("msmgdsrv_xl.dll")]
	public static extern void MSMDLocalStreamSkip();

	[DllImport("msmgdsrv_xl.dll")]
	public static extern void MSMDLocalStreamFlush();
}
