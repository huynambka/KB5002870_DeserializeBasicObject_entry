using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class SafeCryptKeyHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal SafeCryptKeyHandle()
		: base(ownsHandle: true)
	{
	}

	internal SafeCryptKeyHandle(IntPtr handle)
		: base(ownsHandle: true)
	{
		SetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return CngNative.NCryptFreeObject(handle) == CngNative.ErrorCode.Success;
	}
}
