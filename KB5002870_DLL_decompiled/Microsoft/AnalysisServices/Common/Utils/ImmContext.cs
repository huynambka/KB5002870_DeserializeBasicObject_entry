using System;

namespace Microsoft.AnalysisServices.Common.Utils;

public static class ImmContext
{
	private const int GCS_COMPSTR = 8;

	public static bool InComposition(IntPtr handle)
	{
		int dwIndex = 8;
		IntPtr hIMC = IntPtr.Zero;
		try
		{
			hIMC = NativeMethods.ImmGetContext(handle);
			int num = NativeMethods.ImmGetCompositionStringW(hIMC, dwIndex, null, 0);
			return num > 0;
		}
		catch (Exception)
		{
		}
		finally
		{
			NativeMethods.ImmReleaseContext(handle, hIMC);
		}
		return false;
	}
}
