using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Xmla;

internal sealed class LocalServerNativeMethods
{
	private LocalServerNativeMethods()
	{
	}

	[DllImport("msmgdsrv.dll")]
	public static extern void MSMDLocalStreamClose();

	[DllImport("msmgdsrv.dll")]
	public static extern void MSMDLocalStreamCloseBase();

	[DllImport("msmgdsrv.dll")]
	public static extern int MSMDLocalStreamRead([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)][Out] byte[] buffer, [In][MarshalAs(UnmanagedType.I4)] int offset, [In][MarshalAs(UnmanagedType.I4)] int size);

	[DllImport("msmgdsrv.dll")]
	public static extern void MSMDLocalStreamWrite([In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer, [In][MarshalAs(UnmanagedType.I4)] int offset, [In][MarshalAs(UnmanagedType.I4)] int size);

	[DllImport("msmgdsrv.dll")]
	public static extern void MSMDLocalStreamWriteEndOfMessage();

	[DllImport("msmgdsrv.dll")]
	public static extern void MSMDLocalStreamSkip();

	[DllImport("msmgdsrv.dll")]
	public static extern void MSMDLocalStreamFlush();
}
