using System;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.EmailIntegration;

[SecurityCritical]
[SecurityPermission(SecurityAction.InheritanceDemand, UnmanagedCode = true)]
[SuppressUnmanagedCodeSecurity]
internal sealed class SafeDirectoryServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	private SafeDirectoryServiceHandle()
		: base(ownsHandle: true)
	{
	}

	public static SafeDirectoryServiceHandle Bind()
	{
		return Bind(null, null);
	}

	public static SafeDirectoryServiceHandle Bind(string domainControllerName, string dnsDomainName)
	{
		SafeDirectoryServiceHandle phDS;
		int num = DsBind(domainControllerName, dnsDomainName, out phDS);
		if (num != 0)
		{
			phDS.SetHandleAsInvalid();
			throw new Win32Exception(num);
		}
		return phDS;
	}

	protected override bool ReleaseHandle()
	{
		return 0 == DsUnBind(handle);
	}

	[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
	private static extern int DsBind(string domainControllerName, string dnsDomainName, out SafeDirectoryServiceHandle phDS);

	[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	private static extern int DsUnBind(IntPtr hDS);
}
