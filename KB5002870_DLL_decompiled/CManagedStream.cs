using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

public class CManagedStream : System.Runtime.InteropServices.ComTypes.IStream
{
	private Stream m_stream;

	public CManagedStream(Stream A_0)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("stream");
		}
		m_stream = A_0;
	}

	public virtual void Clone(ref System.Runtime.InteropServices.ComTypes.IStream pStm)
	{
		pStm = new CManagedStream(m_stream);
	}

	public virtual void Read(byte[] A_0, int A_1, IntPtr A_2)
	{
		int val = m_stream.Read(A_0, 0, A_1);
		if (A_2 != IntPtr.Zero)
		{
			Marshal.WriteInt32(A_2, val);
		}
	}

	public virtual void Write(byte[] A_0, int A_1, IntPtr A_2)
	{
		m_stream.Write(A_0, 0, A_1);
		if (A_2 != IntPtr.Zero)
		{
			Marshal.WriteInt32(A_2, A_1);
		}
	}

	public virtual void Seek(long A_0, int A_1, IntPtr A_2)
	{
		if ((uint)A_1 <= 2u)
		{
			long val = m_stream.Seek(A_0, (SeekOrigin)A_1);
			if (A_2 != IntPtr.Zero)
			{
				Marshal.WriteInt64(A_2, val);
			}
			return;
		}
		throw new InvalidOperationException();
	}

	public virtual void CopyTo(System.Runtime.InteropServices.ComTypes.IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten)
	{
		long num = 0L;
		long num2 = 0L;
		if (0 < cb)
		{
			int num3;
			do
			{
				byte[] array = new byte[1024];
				num3 = m_stream.Read(array, 0, 1024);
				if (num3 > 0)
				{
					num = num3 + num;
					IntPtr intPtr = Marshal.AllocHGlobal(4);
					pstm.Write(array, num3, intPtr);
					num2 = Marshal.ReadInt32(intPtr) + num2;
					Marshal.FreeHGlobal(intPtr);
				}
			}
			while (num3 >= 1024 && num < cb);
		}
		if (pcbRead != IntPtr.Zero)
		{
			Marshal.WriteInt64(pcbRead, num);
		}
		if (pcbWritten != IntPtr.Zero)
		{
			Marshal.WriteInt64(pcbWritten, num2);
		}
	}

	public virtual void LockRegion(long A_0, long A_1, int A_2)
	{
		throw new InvalidOperationException();
	}

	public virtual void Commit(int grfCommitFlags)
	{
	}

	public virtual void Revert()
	{
	}

	public virtual void SetSize(long A_0)
	{
	}

	public virtual void Stat(ref System.Runtime.InteropServices.ComTypes.STATSTG A_0, int A_1)
	{
		A_0.cbSize = m_stream.Length;
		A_0.type = 2;
	}

	public virtual void UnlockRegion(long A_0, long A_1, int A_2)
	{
	}
}
