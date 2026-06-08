using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Xslt
{
	// Token: 0x02002F4A RID: 12106
	internal static class NativeMethod
	{
		// Token: 0x0601D5BB RID: 120251 RVA: 0x00A1062C File Offset: 0x00A0E82C
		public unsafe static void CheckForSufficientStack()
		{
			void* stackBarrier = NativeMethod.StackBarrier;
			if (NativeMethod.dateTime < DateTime.Now)
			{
				throw new StackOverflowException();
			}
			if ((void*)(&stackBarrier) < stackBarrier)
			{
				throw new StackOverflowException();
			}
		}

		// Token: 0x0601D5BC RID: 120252 RVA: 0x00A10664 File Offset: 0x00A0E864
		public unsafe static long GetAvailableStackSize()
		{
			void* stackBarrier = NativeMethod.StackBarrier;
			return (long)(&stackBarrier - stackBarrier);
		}

		// Token: 0x0601D5BD RID: 120253 RVA: 0x00A10680 File Offset: 0x00A0E880
		public unsafe static void SetStackBarrier()
		{
			void* ptr = (void*)((byte*)(&ptr) - 32768);
			void* minStackBarrier = NativeMethod.GetMinStackBarrier();
			if (ptr < minStackBarrier)
			{
				ptr = minStackBarrier;
			}
			NativeMethod.dateTime = DateTime.Now.AddSeconds((double)SPFarm.Local.XsltTransformTimeOut);
			NativeMethod.StackBarrier = ptr;
			if ((void*)(&ptr) < ptr)
			{
				throw new StackOverflowException();
			}
		}

		// Token: 0x0601D5BE RID: 120254 RVA: 0x00A106D4 File Offset: 0x00A0E8D4
		private unsafe static void* GetMinStackBarrier()
		{
			void* ptr = NativeMethod.MinStackBarrier;
			if (ptr == null)
			{
				NativeMethod.MEMORY_BASIC_INFORMATION memory_BASIC_INFORMATION = default(NativeMethod.MEMORY_BASIC_INFORMATION);
				IntPtr intPtr = new IntPtr(sizeof(NativeMethod.MEMORY_BASIC_INFORMATION));
				if (NativeMethod.VirtualQuery((void*)(&memory_BASIC_INFORMATION), ref memory_BASIC_INFORMATION, intPtr) != intPtr)
				{
					throw new Exception();
				}
				ptr = (NativeMethod.MinStackBarrier = (void*)((byte*)memory_BASIC_INFORMATION.AllocationBase + 131072));
			}
			return ptr;
		}

		// Token: 0x0601D5BF RID: 120255
		[DllImport("kernel32.dll")]
		private unsafe static extern IntPtr VirtualQuery(void* lpAddress, ref NativeMethod.MEMORY_BASIC_INFORMATION lpBuffer, IntPtr dwLength);

		// Token: 0x040189E7 RID: 100839
		private const int ReservedStackSize = 131072;

		// Token: 0x040189E8 RID: 100840
		private const int StackLimitSize = 32768;

		// Token: 0x040189E9 RID: 100841
		[ThreadStatic]
		private unsafe static void* MinStackBarrier;

		// Token: 0x040189EA RID: 100842
		[ThreadStatic]
		private unsafe static void* StackBarrier;

		// Token: 0x040189EB RID: 100843
		[ThreadStatic]
		private static DateTime dateTime;

		// Token: 0x02002F4B RID: 12107
		private struct MEMORY_BASIC_INFORMATION
		{
			// Token: 0x040189EC RID: 100844
			public unsafe void* BaseAddress;

			// Token: 0x040189ED RID: 100845
			public unsafe void* AllocationBase;

			// Token: 0x040189EE RID: 100846
			public uint AllocationProtect;

			// Token: 0x040189EF RID: 100847
			public UIntPtr RegionSize;

			// Token: 0x040189F0 RID: 100848
			public uint State;

			// Token: 0x040189F1 RID: 100849
			public uint Protect;

			// Token: 0x040189F2 RID: 100850
			public uint Type;
		}
	}
}
