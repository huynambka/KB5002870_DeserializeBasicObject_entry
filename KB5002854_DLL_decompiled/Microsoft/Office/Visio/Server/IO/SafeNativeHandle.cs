using System.Runtime.ConstrainedExecution;
using System.Security.Permissions;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Visio.Server.IO;

[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
[SecurityPermission(SecurityAction.InheritanceDemand, UnmanagedCode = true)]
internal class SafeNativeHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	private SafeNativeHandle()
		: base(ownsHandle: true)
	{
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	protected override bool ReleaseHandle()
	{
		return DomSerializer.UnsafeNativeMethods.MotorDOMDestroy(handle);
	}
}
