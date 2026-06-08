using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Mso;

namespace Microsoft.Office.Server.OpenXml.Internal;

internal sealed class ByteStream : Stream
{
	private unsafe IByteStream* m_pibs = null;

	private string m_strName;

	private unsafe IStream* m_pistm = null;

	public string Name => m_strName;

	public unsafe override long Length
	{
		get
		{
			//IL_0008: Expected I4, but got I8
			//IL_001f: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out tagSTATSTG tagSTATSTG);
			// IL initblk instruction
			System.Runtime.CompilerServices.Unsafe.InitBlock(ref tagSTATSTG, 0, 80);
			IStream* pistm = m_pistm;
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagSTATSTG*, uint, int>)(*(ulong*)(*(long*)pistm + 96)))((nint)pistm, &tagSTATSTG, 1u));
			return System.Runtime.CompilerServices.Unsafe.As<tagSTATSTG, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagSTATSTG, 16));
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

	public override bool CanSeek
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return true;
		}
	}

	public unsafe override bool CanWrite
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0008: Expected I4, but got I8
			//IL_001f: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out tagSTATSTG tagSTATSTG);
			// IL initblk instruction
			System.Runtime.CompilerServices.Unsafe.InitBlock(ref tagSTATSTG, 0, 80);
			IStream* pistm = m_pistm;
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, tagSTATSTG*, uint, int>)(*(ulong*)(*(long*)pistm + 96)))((nint)pistm, &tagSTATSTG, 1u));
			return (byte)((System.Runtime.CompilerServices.Unsafe.As<tagSTATSTG, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tagSTATSTG, 48)) >>> 1) & 1) != 0;
		}
	}

	public override bool CanRead
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return true;
		}
	}

	internal unsafe ByteStream(IByteStream* pibs, string strName)
	{
		//IL_0008: Expected I, but got I8
		//IL_0010: Expected I, but got I8
		try
		{
			Init(pibs, strName);
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(disposing: true);
			throw;
		}
	}

	internal unsafe ByteStream(string strFilePath, FileMode mode, FileAccess access, FileShare share, [MarshalAs(UnmanagedType.U1)] bool fDeleteOnRelease)
	{
		//IL_0008: Expected I, but got I8
		//IL_0010: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_0080: Expected I, but got I8
		//IL_0080: Expected I, but got I8
		try
		{
			uint num = DwDetermineFCM(strFilePath, mode, access, share, fDeleteOnRelease);
			ref byte reference = ref *(byte*)strFilePath;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CIByteStream_003E tCntPtr_003CIByteStream_003E);
				*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
				try
				{
					Marshal.ThrowExceptionForHR(global::_003CModule_003E.MsoHrGetFileByteStream(ptr, num, global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002EAddress(&tCntPtr_003CIByteStream_003E)));
					Init((IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E)), strFilePath);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CIByteStream_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002E_007Bdtor_007D), &tCntPtr_003CIByteStream_003E);
					throw;
				}
				if (*(long*)(&tCntPtr_003CIByteStream_003E) != 0L)
				{
					long num2 = *(long*)(&tCntPtr_003CIByteStream_003E);
					*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num2 + 16)))((nint)num2);
				}
				return;
			}
		}
		catch
		{
			//try-fault
			base.Dispose(disposing: true);
			throw;
		}
	}

	private unsafe void Init(IByteStream* pibs, string strName)
	{
		//IL_0033: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_0057: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		if (pibs == null)
		{
			throw new ArgumentNullException("pibs");
		}
		ref byte reference = ref *(byte*)strName;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CIStream_003E tCntPtr_003CIStream_003E);
			*(long*)(&tCntPtr_003CIStream_003E) = 0L;
			try
			{
				Marshal.ThrowExceptionForHR(global::_003CModule_003E.MsoHrGetIStreamFromIBSEx(pibs, ptr, null, global::_003CModule_003E.Mso_002ETCntPtr_003CIStream_003E_002EAddress(&tCntPtr_003CIStream_003E)));
				m_pibs = pibs;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pibs + 8)))((nint)pibs);
				m_strName = strName;
				IStream* pistm = (IStream*)(*(ulong*)(&tCntPtr_003CIStream_003E));
				*(long*)(&tCntPtr_003CIStream_003E) = 0L;
				m_pistm = pistm;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CIStream_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CIStream_003E_002E_007Bdtor_007D), &tCntPtr_003CIStream_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CIStream_003E) != 0L)
			{
				long num = *(long*)(&tCntPtr_003CIStream_003E);
				*(long*)(&tCntPtr_003CIStream_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
			}
		}
	}

	private void _007EByteStream()
	{
		_0021ByteStream();
	}

	private unsafe void _0021ByteStream()
	{
		//IL_0017: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		//IL_0037: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		IStream* pistm = m_pistm;
		if (pistm != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pistm + 16)))((nint)pistm);
			m_pistm = null;
		}
		IByteStream* pibs = m_pibs;
		if (pibs != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pibs + 16)))((nint)pibs);
			m_pibs = null;
		}
	}

	public unsafe sealed override int Read(byte[] rgb, int offset, int cb)
	{
		//IL_005b: Expected I, but got I8
		if (rgb == null)
		{
			throw new ArgumentNullException("rgb");
		}
		if (offset >= 0)
		{
			int num = rgb.Length;
			if (offset < num)
			{
				if (cb < 0)
				{
					throw new ArgumentOutOfRangeException("cb");
				}
				if (cb > num - offset)
				{
					throw new ArgumentException("offset + cb <= rgb->Length");
				}
				fixed (byte* ptr = &rgb[offset])
				{
					uint result = 0u;
					IStream* pistm = m_pistm;
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, uint, uint*, int>)(*(ulong*)(*(long*)pistm + 24)))((nint)pistm, ptr, (uint)cb, &result));
					return (int)result;
				}
			}
		}
		throw new ArgumentOutOfRangeException("offset");
	}

	public unsafe sealed override void Write(byte[] rgb, int offset, int cb)
	{
		//IL_005b: Expected I, but got I8
		if (rgb == null)
		{
			throw new ArgumentNullException("rgb");
		}
		if (offset >= 0)
		{
			int num = rgb.Length;
			if (offset < num)
			{
				if (cb < 0)
				{
					throw new ArgumentOutOfRangeException("cb");
				}
				if (cb > num - offset)
				{
					throw new ArgumentException("offset + cb <= rgb->Length");
				}
				fixed (byte* ptr = &rgb[offset])
				{
					uint num2 = 0u;
					IStream* pistm = m_pistm;
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, uint, uint*, int>)(*(ulong*)(*(long*)pistm + 32)))((nint)pistm, ptr, (uint)cb, &num2));
					if (num2 != (uint)cb)
					{
						throw new IOException("cb != cbWritten");
					}
					return;
				}
			}
		}
		throw new ArgumentOutOfRangeException("offset");
	}

	public unsafe sealed override long Seek(long llOffset, SeekOrigin origin)
	{
		//IL_0041: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
		*(long*)(&lARGE_INTEGER) = llOffset;
		tagSTREAM_SEEK tagSTREAM_SEEK = origin switch
		{
			SeekOrigin.End => (tagSTREAM_SEEK)2, 
			SeekOrigin.Current => (tagSTREAM_SEEK)1, 
			SeekOrigin.Begin => (tagSTREAM_SEEK)0, 
			_ => throw new NotSupportedException("origin"), 
		};
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _ULARGE_INTEGER uLARGE_INTEGER);
		*(long*)(&uLARGE_INTEGER) = 0L;
		IStream* pistm = m_pistm;
		Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _LARGE_INTEGER, uint, _ULARGE_INTEGER*, int>)(*(ulong*)(*(long*)pistm + 40)))((nint)pistm, lARGE_INTEGER, (uint)tagSTREAM_SEEK, &uLARGE_INTEGER));
		return *(long*)(&uLARGE_INTEGER);
	}

	public unsafe sealed override void SetLength(long llSize)
	{
		//IL_0019: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out _ULARGE_INTEGER uLARGE_INTEGER);
		*(long*)(&uLARGE_INTEGER) = llSize;
		IStream* pistm = m_pistm;
		Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, _ULARGE_INTEGER, int>)(*(ulong*)(*(long*)pistm + 48)))((nint)pistm, uLARGE_INTEGER));
	}

	public unsafe sealed override void Flush()
	{
		//IL_0015: Expected I, but got I8
		IStream* pistm = m_pistm;
		Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, int>)(*(ulong*)(*(long*)pistm + 64)))((nint)pistm, 0u));
	}

	public static uint DwDetermineFCM(string strFilePath, FileMode mode, FileAccess access, FileShare share, [MarshalAs(UnmanagedType.U1)] bool fDeleteOnRelease)
	{
		if (string.IsNullOrEmpty(strFilePath))
		{
			throw new ArgumentNullException("strFilePath");
		}
		uint num;
		if (mode != FileMode.CreateNew)
		{
			if (mode != FileMode.Create)
			{
				switch (mode)
				{
				default:
					throw new NotSupportedException("File mode is not supported.");
				case FileMode.OpenOrCreate:
					switch (access)
					{
					default:
						throw new NotSupportedException("File access is not supported");
					case FileAccess.ReadWrite:
						num = 1u;
						break;
					case FileAccess.Read:
						if (!File.Exists(strFilePath))
						{
							throw new FileNotFoundException(strFilePath);
						}
						num = 0u;
						break;
					}
					break;
				case FileMode.Open:
					num = access switch
					{
						FileAccess.ReadWrite => 3u, 
						FileAccess.Read => 0u, 
						_ => throw new NotSupportedException("File access is not supported"), 
					};
					break;
				}
				goto IL_0088;
			}
		}
		else if (File.Exists(strFilePath))
		{
			throw new IOException("Unable to create file because a file already exists at that location.");
		}
		num = 2u;
		goto IL_0088;
		IL_0088:
		switch (share)
		{
		default:
			throw new NotSupportedException("File share is not supported.");
		case FileShare.None:
			num |= 0x40000;
			break;
		case FileShare.Read:
			break;
		}
		if (fDeleteOnRelease)
		{
			num |= 0x10000;
		}
		return num;
	}

	internal unsafe IByteStream* GetByteStream()
	{
		return m_pibs;
	}

	[HandleProcessCorruptedStateExceptions]
	protected sealed override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				_007EByteStream();
				return;
			}
			finally
			{
				base.Dispose(disposing: true);
			}
		}
		try
		{
			_0021ByteStream();
		}
		finally
		{
			base.Dispose(disposing: false);
		}
	}

	~ByteStream()
	{
		Dispose(A_0: false);
	}
}
