using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.AnalysisServices.AdomdClient;

[ClassInterface(ClassInterfaceType.None)]
internal class ManagedIStream : IStream, IDisposable
{
	private Stream managedStream;

	public ManagedIStream(Stream managedStream)
	{
		if (managedStream == null)
		{
			throw new ArgumentNullException("managedStream");
		}
		this.managedStream = managedStream;
	}

	~ManagedIStream()
	{
		Close();
	}

	public virtual void Dispose()
	{
		Close();
	}

	public void Read(byte[] pv, int cb, IntPtr pcbRead)
	{
		if (pcbRead == IntPtr.Zero)
		{
			managedStream.Read(pv, 0, cb);
		}
		else
		{
			Marshal.WriteInt32(pcbRead, managedStream.Read(pv, 0, cb));
		}
	}

	public void Write(byte[] pv, int cb, IntPtr pcbWritten)
	{
		if (pcbWritten == IntPtr.Zero)
		{
			managedStream.Write(pv, 0, cb);
			return;
		}
		long position = managedStream.Position;
		managedStream.Write(pv, 0, cb);
		Marshal.WriteInt32(pcbWritten, (int)(managedStream.Position - position));
	}

	public void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition)
	{
		if (plibNewPosition == IntPtr.Zero)
		{
			managedStream.Seek(dlibMove, (SeekOrigin)dwOrigin);
		}
		else
		{
			Marshal.WriteInt64(plibNewPosition, managedStream.Seek(dlibMove, (SeekOrigin)dwOrigin));
		}
	}

	public void SetSize(long libNewSize)
	{
		managedStream.SetLength(libNewSize);
	}

	public void CopyTo(IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten)
	{
		byte[] buffer = new byte[cb];
		int num = 0;
		int i;
		for (i = 0; i < cb; i += num)
		{
			num = managedStream.Read(buffer, 0, (int)(cb - i));
			if (num == 0)
			{
				break;
			}
			managedStream.Write(buffer, 0, num);
		}
		if (pcbRead != IntPtr.Zero)
		{
			Marshal.WriteInt64(pcbRead, i);
		}
		if (pcbWritten != IntPtr.Zero)
		{
			Marshal.WriteInt64(pcbWritten, i);
		}
	}

	public void Commit(int grfCommitFlags)
	{
		managedStream.Flush();
	}

	public void Revert()
	{
		throw new NotSupportedException(XmlaSR.IXMLAInterop_StreamDoesNotSupportReverting);
	}

	public void LockRegion(long libOffset, long cb, int dwLockType)
	{
		throw new NotSupportedException(XmlaSR.IXMLAInterop_StreamDoesNotSupportLocking);
	}

	public void UnlockRegion(long libOffset, long cb, int dwLockType)
	{
		throw new NotSupportedException(XmlaSR.IXMLAInterop_StreamDoesNotSupportUnlocking);
	}

	public void Stat(out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg, int grfStatFlag)
	{
		pstatstg = default(System.Runtime.InteropServices.ComTypes.STATSTG);
		pstatstg.type = 2;
		pstatstg.cbSize = managedStream.Length;
		pstatstg.grfMode = 2;
		pstatstg.grfLocksSupported = 2;
	}

	public void Clone(out IStream ppstm)
	{
		throw new NotSupportedException(XmlaSR.IXMLAInterop_StreamCannotBeCloned);
	}

	public void Close()
	{
		if (managedStream != null)
		{
			managedStream.Close();
			managedStream = null;
			GC.SuppressFinalize(this);
		}
	}
}
