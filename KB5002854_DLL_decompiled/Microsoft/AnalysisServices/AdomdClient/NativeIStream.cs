using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class NativeIStream : Stream
{
	private IStream nativeIStream;

	private IntPtr varAddress = IntPtr.Zero;

	public override long Length
	{
		get
		{
			nativeIStream.Stat(out var pstatstg, 1);
			return pstatstg.cbSize;
		}
	}

	public override long Position
	{
		get
		{
			return Seek(0L, SeekOrigin.Current);
		}
		set
		{
			Seek(value, SeekOrigin.Begin);
		}
	}

	public override bool CanRead => true;

	public override bool CanWrite => true;

	public override bool CanSeek => false;

	public NativeIStream(IStream nativeStream)
	{
		if (nativeStream == null)
		{
			throw new ArgumentNullException("nativeStream");
		}
		nativeIStream = nativeStream;
		varAddress = Marshal.AllocCoTaskMem(Marshal.SizeOf(typeof(ulong)));
	}

	~NativeIStream()
	{
		Close();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (offset != 0)
		{
			throw new NotSupportedException(XmlaSR.IXMLAInterop_OnlyZeroOffsetIsSupported);
		}
		nativeIStream.Read(buffer, count, varAddress);
		int result = (int)Marshal.ReadInt64(varAddress);
		GC.KeepAlive(this);
		return result;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (offset != 0)
		{
			throw new NotSupportedException(XmlaSR.IXMLAInterop_OnlyZeroOffsetIsSupported);
		}
		nativeIStream.Write(buffer, count, IntPtr.Zero);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		nativeIStream.Seek(offset, (int)origin, varAddress);
		long result = Marshal.ReadInt64(varAddress);
		GC.KeepAlive(this);
		return result;
	}

	public override void SetLength(long value)
	{
		nativeIStream.SetSize(value);
	}

	public override void Close()
	{
		if (nativeIStream != null)
		{
			nativeIStream.Commit(0);
			Marshal.ReleaseComObject(nativeIStream);
			nativeIStream = null;
			GC.SuppressFinalize(this);
			if (varAddress != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(varAddress);
				varAddress = IntPtr.Zero;
			}
		}
		GC.KeepAlive(this);
	}

	public override void Flush()
	{
		nativeIStream.Commit(0);
	}
}
