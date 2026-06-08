using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
internal struct SecurityBufferDescriptor
{
	public int version;

	public int count;

	public IntPtr securityBufferArray;

	public static readonly int Size = Marshal.SizeOf(typeof(SecurityBufferDescriptor));

	public SecurityBufferDescriptor(SecurityBufferClass[] buffers)
	{
		count = buffers.Length;
		version = 0;
		securityBufferArray = Marshal.AllocHGlobal((IntPtr)(SecurityBuffer.Size * count));
		for (int i = 0; i < count; i++)
		{
			buffers[i].unmanagedCopy(IntPtrHelper.Add(securityBufferArray, SecurityBuffer.Size * i));
		}
	}

	public SecurityBufferClass[] marshall()
	{
		SecurityBufferClass[] array = new SecurityBufferClass[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = new SecurityBufferClass(IntPtrHelper.Add(securityBufferArray, SecurityBuffer.Size * i));
		}
		return array;
	}

	public void FreeAllBuffers(int flags)
	{
		if (!(securityBufferArray != IntPtr.Zero))
		{
			return;
		}
		bool flag = 0 != (flags & 0x100);
		for (int i = 0; i < count; i++)
		{
			IntPtr ptr = IntPtrHelper.Add(securityBufferArray, SecurityBuffer.Size * i);
			IntPtr intPtr = Marshal.ReadIntPtr(ptr, 8);
			if (intPtr != IntPtr.Zero && flag)
			{
				int num = UnsafeNclNativeMethods.NativeNTSSPI.FreeContextBuffer(intPtr);
				if (num != 0)
				{
					throw new Win32Exception(num);
				}
			}
		}
		Marshal.FreeHGlobal(securityBufferArray);
		securityBufferArray = IntPtr.Zero;
	}
}
