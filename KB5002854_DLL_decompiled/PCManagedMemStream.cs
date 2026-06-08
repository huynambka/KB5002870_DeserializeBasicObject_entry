using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.AdomdServer;

internal sealed class PCManagedMemStream : Stream
{
	private unsafe PFMemStream* m_pStream;

	public unsafe sealed override long Position
	{
		get
		{
			//IL_001e: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
			*(long*)(&lARGE_INTEGER) = 0L;
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _ULARGE_INTEGER uLARGE_INTEGER);
			int num = global::_003CModule_003E.PFStream_MemStore_002ESeek((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL), lARGE_INTEGER, 1u, &uLARGE_INTEGER);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			if ((ulong)(*(long*)(&uLARGE_INTEGER)) > 9223372036854775807uL)
			{
				throw new ArgumentException();
			}
			return *(long*)(&uLARGE_INTEGER);
		}
		set
		{
			//IL_001d: Expected I, but got I8
			//IL_001d: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
			*(long*)(&lARGE_INTEGER) = value;
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFStream_MemStore_002ESeek((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL), lARGE_INTEGER, 0u, null);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
		}
	}

	public unsafe sealed override long Length
	{
		get
		{
			//IL_0018: Expected I, but got I8
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out tagSTATSTG tagSTATSTG2);
			int num = global::_003CModule_003E.PFStream_MemStore_002EStat((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL), &tagSTATSTG2, 0u);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			if ((ulong)System.Runtime.CompilerServices.Unsafe.As<tagSTATSTG, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagSTATSTG2, 16)) > 9223372036854775807uL)
			{
				throw new ArgumentException();
			}
			return System.Runtime.CompilerServices.Unsafe.As<tagSTATSTG, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagSTATSTG2, 16));
		}
	}

	public sealed override bool CanWrite
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return false;
		}
	}

	public sealed override bool CanSeek
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return true;
		}
	}

	public sealed override bool CanRead
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return true;
		}
	}

	public unsafe PCManagedMemStream(PFMemStream* in_rStream)
	{
		//IL_0019: Expected I, but got I8
		m_pStream = in_rStream;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)in_rStream + 8)))((nint)in_rStream);
	}

	protected sealed void Finalize()
	{
		try
		{
			Dispose(fDisposing: false);
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Finalize();
	}

	public unsafe sealed override int Read(byte[] buffer, int offset, int count)
	{
		//IL_0070: Expected I, but got I8
		if (buffer == null)
		{
			throw new ArgumentNullException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_06HOHPNJLC_0040buffer_003F_0024AA_0040)));
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_06KLHHMIGM_0040offset_003F_0024AA_0040)));
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_05IOMEMJEC_0040count_003F_0024AA_0040)));
		}
		if (buffer.Length - offset < count)
		{
			throw new ArgumentException();
		}
		fixed (byte* ptr = &buffer[0])
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
			int num = global::_003CModule_003E.PFStream_MemStore_002ERead((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL), System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.Add(ref *ptr, offset)), (uint)count, &num2);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			if (num2 > (uint)count)
			{
				throw new ArgumentException();
			}
			return (int)num2;
		}
	}

	public unsafe sealed override void Flush()
	{
		//IL_0015: Expected I, but got I8
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		int num = global::_003CModule_003E.PFStream_MemStore_002EFlush((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL));
		if (num < 0)
		{
			throw new AdomdException(num, revertToErrorCount);
		}
	}

	public unsafe sealed override long Seek(long offset, SeekOrigin origin)
	{
		//IL_0083: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		//IL_002f: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
		*(long*)(&lARGE_INTEGER) = offset;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _ULARGE_INTEGER uLARGE_INTEGER);
		switch (origin)
		{
		default:
			throw new ArgumentException();
		case SeekOrigin.End:
		{
			long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
			int num2 = global::_003CModule_003E.PFStream_MemStore_002ESeek((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL), lARGE_INTEGER, 2u, &uLARGE_INTEGER);
			if (num2 < 0)
			{
				throw new AdomdException(num2, revertToErrorCount2);
			}
			break;
		}
		case SeekOrigin.Current:
		{
			long revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
			int num3 = global::_003CModule_003E.PFStream_MemStore_002ESeek((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL), lARGE_INTEGER, 1u, &uLARGE_INTEGER);
			if (num3 < 0)
			{
				throw new AdomdException(num3, revertToErrorCount3);
			}
			break;
		}
		case SeekOrigin.Begin:
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFStream_MemStore_002ESeek((PFStream_MemStore*)((ulong)(nint)m_pStream + 32uL), lARGE_INTEGER, 0u, &uLARGE_INTEGER);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			break;
		}
		}
		if ((ulong)(*(long*)(&uLARGE_INTEGER)) > 9223372036854775807uL)
		{
			throw new ArgumentException();
		}
		return *(long*)(&uLARGE_INTEGER);
	}

	public sealed override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public sealed override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected unsafe sealed override void Dispose([MarshalAs(UnmanagedType.U1)] bool fDisposing)
	{
		//IL_0019: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		PFMemStream* pStream = m_pStream;
		if (0L != (nint)pStream)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pStream + 16)))((nint)pStream);
			m_pStream = null;
		}
		base.Dispose(fDisposing);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
