using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class SecurityBufferClass
{
	public int offset;

	public int size;

	public int type;

	public byte[] token;

	public SecurityBufferClass(byte[] data, BufferType tokentype)
	{
		offset = 0;
		size = ((data != null) ? data.Length : 0);
		type = (int)tokentype;
		token = data;
	}

	public SecurityBufferClass(int size, BufferType tokentype)
	{
		offset = 0;
		this.size = size;
		type = (int)tokentype;
		token = ((size == 0) ? null : new byte[size]);
	}

	public SecurityBufferClass(IntPtr unmanagedAddress)
	{
		offset = 0;
		size = Marshal.ReadInt32(unmanagedAddress);
		type = Marshal.ReadInt32(unmanagedAddress, 4);
		if (size > 0)
		{
			token = new byte[size];
			IntPtr source = Marshal.ReadIntPtr(unmanagedAddress, 8);
			Marshal.Copy(source, token, 0, size);
		}
		else
		{
			token = null;
		}
	}

	internal void unmanagedCopy(IntPtr unmanagedAddress)
	{
		IntPtr val = ((token == null) ? IntPtr.Zero : Marshal.UnsafeAddrOfPinnedArrayElement(token, offset));
		Marshal.WriteInt32(unmanagedAddress, 0, size);
		Marshal.WriteInt32(unmanagedAddress, 4, type);
		Marshal.WriteIntPtr(unmanagedAddress, 8, val);
	}
}
