using System;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A73 RID: 6771
	[SuppressUnmanagedCodeSecurity]
	[SecurityCritical]
	[SecurityPermission(SecurityAction.InheritanceDemand, UnmanagedCode = true)]
	internal sealed class SafeDirectoryServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06010F33 RID: 69427 RVA: 0x00691B43 File Offset: 0x0068FD43
		private SafeDirectoryServiceHandle()
			: base(true)
		{
		}

		// Token: 0x06010F34 RID: 69428 RVA: 0x00691B4C File Offset: 0x0068FD4C
		public static SafeDirectoryServiceHandle Bind()
		{
			return SafeDirectoryServiceHandle.Bind(null, null);
		}

		// Token: 0x06010F35 RID: 69429 RVA: 0x00691B58 File Offset: 0x0068FD58
		public static SafeDirectoryServiceHandle Bind(string domainControllerName, string dnsDomainName)
		{
			SafeDirectoryServiceHandle safeDirectoryServiceHandle;
			int num = SafeDirectoryServiceHandle.DsBind(domainControllerName, dnsDomainName, out safeDirectoryServiceHandle);
			if (num != 0)
			{
				safeDirectoryServiceHandle.SetHandleAsInvalid();
				throw new Win32Exception(num);
			}
			return safeDirectoryServiceHandle;
		}

		// Token: 0x06010F36 RID: 69430 RVA: 0x00691B80 File Offset: 0x0068FD80
		protected override bool ReleaseHandle()
		{
			return 0 == SafeDirectoryServiceHandle.DsUnBind(this.handle);
		}

		// Token: 0x06010F37 RID: 69431
		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		private static extern int DsBind(string domainControllerName, string dnsDomainName, out SafeDirectoryServiceHandle phDS);

		// Token: 0x06010F38 RID: 69432
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		private static extern int DsUnBind(IntPtr hDS);
	}
}
