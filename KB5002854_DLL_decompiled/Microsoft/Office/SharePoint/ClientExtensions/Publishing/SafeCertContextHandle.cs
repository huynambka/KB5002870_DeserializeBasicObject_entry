using System;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class SafeCertContextHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal static SafeCertContextHandle InvalidHandle => new SafeCertContextHandle(IntPtr.Zero);

	private SafeCertContextHandle()
		: base(ownsHandle: true)
	{
	}

	internal SafeCertContextHandle(IntPtr handle)
		: base(ownsHandle: true)
	{
		SetHandle(handle);
	}

	protected override bool ReleaseHandle()
	{
		return NativeMethods.CertFreeCertificateContext(handle);
	}
}
