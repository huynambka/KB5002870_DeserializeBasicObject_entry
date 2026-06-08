using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class SafeCryptProvHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal static SafeCryptProvHandle InvalidHandle => new SafeCryptProvHandle(IntPtr.Zero);

	private SafeCryptProvHandle()
		: base(ownsHandle: true)
	{
	}

	internal SafeCryptProvHandle(IntPtr handle)
		: base(ownsHandle: true)
	{
		SetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return NativeMethods.CryptReleaseContext(handle, 0u);
	}
}
