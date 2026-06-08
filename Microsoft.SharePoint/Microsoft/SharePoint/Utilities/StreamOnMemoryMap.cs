using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002032 RID: 8242
	internal class StreamOnMemoryMap : UnmanagedMemoryStream
	{
		// Token: 0x060144A8 RID: 83112 RVA: 0x007DACC8 File Offset: 0x007D8EC8
		public unsafe StreamOnMemoryMap(SafeFileHandle mappedFileHandle, ulong length)
		{
			if (mappedFileHandle == null)
			{
				throw new ArgumentNullException("mappedFileHandle");
			}
			if (length < 0UL || length > 2147483647UL)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			this.rawMemory = SPKernel32.MapViewOfFile(mappedFileHandle, 4U, 0U, 0U, (UIntPtr)length);
			if (this.rawMemory.IsInvalid)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			base.Initialize((byte*)this.rawMemory.ToPointer(), (long)length, (long)length, FileAccess.Read);
		}

		// Token: 0x060144A9 RID: 83113 RVA: 0x007DAD44 File Offset: 0x007D8F44
		protected override void Dispose(bool disposing)
		{
			try
			{
				using (this.rawMemory)
				{
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060144AA RID: 83114 RVA: 0x007DAD8C File Offset: 0x007D8F8C
		~StreamOnMemoryMap()
		{
			base.Dispose();
		}

		// Token: 0x0400D475 RID: 54389
		private Microsoft.SharePoint.Win32.SafeMemoryMappedViewHandle rawMemory;
	}
}
