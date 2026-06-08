using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002477 RID: 9335
	internal class SafeKernelObjectHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x17006DB9 RID: 28089
		// (get) Token: 0x06016E73 RID: 93811 RVA: 0x008BE2B2 File Offset: 0x008BC4B2
		internal DateTime CreationTime
		{
			get
			{
				return this.m_creationTime;
			}
		}

		// Token: 0x06016E74 RID: 93812 RVA: 0x008BE2BA File Offset: 0x008BC4BA
		public SafeKernelObjectHandle()
			: base(true)
		{
		}

		// Token: 0x06016E75 RID: 93813 RVA: 0x008BE2CE File Offset: 0x008BC4CE
		public SafeKernelObjectHandle(IntPtr handle)
			: this(handle, true)
		{
		}

		// Token: 0x06016E76 RID: 93814 RVA: 0x008BE2D8 File Offset: 0x008BC4D8
		public SafeKernelObjectHandle(IntPtr handle, bool takeOwnership)
			: base(takeOwnership)
		{
			base.SetHandle(handle);
		}

		// Token: 0x06016E77 RID: 93815 RVA: 0x008BE2F3 File Offset: 0x008BC4F3
		protected override bool ReleaseHandle()
		{
			return SafeKernelObjectHandle.CloseHandle(this.handle);
		}

		// Token: 0x06016E78 RID: 93816
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool CloseHandle(IntPtr handle);

		// Token: 0x0400EB25 RID: 60197
		internal DateTime m_creationTime = DateTime.UtcNow;
	}
}
