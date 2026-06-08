using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002478 RID: 9336
	internal class SafeMemoryMappedViewHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06016E79 RID: 93817 RVA: 0x008BE300 File Offset: 0x008BC500
		private SafeMemoryMappedViewHandle()
			: base(true)
		{
		}

		// Token: 0x06016E7A RID: 93818 RVA: 0x008BE309 File Offset: 0x008BC509
		protected override bool ReleaseHandle()
		{
			return SafeMemoryMappedViewHandle.UnmapViewOfFile(this.handle);
		}

		// Token: 0x06016E7B RID: 93819
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

		// Token: 0x06016E7C RID: 93820 RVA: 0x008BE316 File Offset: 0x008BC516
		public unsafe void* ToPointer()
		{
			return this.handle.ToPointer();
		}
	}
}
