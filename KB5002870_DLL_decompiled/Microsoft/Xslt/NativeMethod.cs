using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Xslt;

internal static class NativeMethod
{
	private struct MEMORY_BASIC_INFORMATION
	{
		public unsafe void* BaseAddress;

		public unsafe void* AllocationBase;

		public uint AllocationProtect;

		public UIntPtr RegionSize;

		public uint State;

		public uint Protect;

		public uint Type;
	}

	private const int ReservedStackSize = 131072;

	private const int StackLimitSize = 32768;

	[ThreadStatic]
	private unsafe static void* MinStackBarrier;

	[ThreadStatic]
	private unsafe static void* StackBarrier;

	[ThreadStatic]
	private static DateTime dateTime;

	public unsafe static void CheckForSufficientStack()
	{
		void* stackBarrier = StackBarrier;
		if (dateTime < DateTime.Now)
		{
			throw new StackOverflowException();
		}
		if (&stackBarrier < stackBarrier)
		{
			throw new StackOverflowException();
		}
	}

	public unsafe static long GetAvailableStackSize()
	{
		void* stackBarrier = StackBarrier;
		return (long)(&stackBarrier) - (long)stackBarrier;
	}

	public unsafe static void SetStackBarrier()
	{
		void* ptr = (byte*)(&ptr) - 32768;
		void* minStackBarrier = GetMinStackBarrier();
		if (ptr < minStackBarrier)
		{
			ptr = minStackBarrier;
		}
		dateTime = DateTime.Now.AddSeconds(SPFarm.Local.XsltTransformTimeOut);
		StackBarrier = ptr;
		if (&ptr < ptr)
		{
			throw new StackOverflowException();
		}
	}

	private unsafe static void* GetMinStackBarrier()
	{
		void* ptr = MinStackBarrier;
		if (ptr == null)
		{
			MEMORY_BASIC_INFORMATION lpBuffer = default(MEMORY_BASIC_INFORMATION);
			IntPtr intPtr = new IntPtr(sizeof(MEMORY_BASIC_INFORMATION));
			if (VirtualQuery(&lpBuffer, ref lpBuffer, intPtr) != intPtr)
			{
				throw new Exception();
			}
			ptr = (MinStackBarrier = (byte*)lpBuffer.AllocationBase + 131072);
		}
		return ptr;
	}

	[DllImport("kernel32.dll")]
	private unsafe static extern IntPtr VirtualQuery(void* lpAddress, ref MEMORY_BASIC_INFORMATION lpBuffer, IntPtr dwLength);
}
