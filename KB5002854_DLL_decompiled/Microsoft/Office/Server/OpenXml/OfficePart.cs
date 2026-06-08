using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using Microsoft.Office.Server.OpenXml.Internal;
using Mso;
using Mso.OpenXml;

namespace Microsoft.Office.Server.OpenXml;

internal sealed class OfficePart : OfficeRelationshipSource, IDisposable
{
	private OfficePackage m_package = null;

	private unsafe IPart* m_piprt = null;

	private string m_strName = null;

	private string m_strContentType = null;

	public unsafe bool IsRelationshipPart
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0015: Expected I, but got I8
			IPart* piprt = m_piprt;
			return (byte)((((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)piprt + 176)))((nint)piprt) != 0) ? 1u : 0u) != 0;
		}
	}

	public unsafe string ContentType
	{
		get
		{
			//IL_002f: Expected I, but got I8
			if (m_strContentType == null)
			{
				uint num = 2084u;
				IPart* piprt = m_piprt;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0ICE_0040_W _0024ArrayType_0024_0024_0024BY0ICE_0040_W);
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint*, int>)(*(ulong*)(*(long*)piprt + 144)))((nint)piprt, (char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W), &num));
				m_strContentType = new string((char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W));
			}
			return m_strContentType;
		}
	}

	public unsafe string Name
	{
		get
		{
			//IL_002f: Expected I, but got I8
			if (m_strName == null)
			{
				uint num = 2084u;
				IPart* piprt = m_piprt;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0ICE_0040_W _0024ArrayType_0024_0024_0024BY0ICE_0040_W);
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint*, int>)(*(ulong*)(*(long*)piprt + 128)))((nint)piprt, (char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W), &num));
				m_strName = new string((char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W));
			}
			return m_strName;
		}
	}

	public override OfficePackage Package => m_package;

	public override bool IsPackage
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return false;
		}
	}

	internal unsafe OfficePart(OfficePackage package, IPart* piprt)
	{
		//IL_000f: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		if (package == null)
		{
			throw new ArgumentNullException("package");
		}
		if (piprt == null)
		{
			throw new ArgumentNullException("piprt");
		}
		m_package = package;
		m_piprt = piprt;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)piprt + 8)))((nint)piprt);
	}

	private void _007EOfficePart()
	{
		_0021OfficePart();
	}

	private unsafe void _0021OfficePart()
	{
		//IL_0017: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		IPart* piprt = m_piprt;
		if (piprt != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)piprt + 16)))((nint)piprt);
			m_piprt = null;
		}
		m_package = null;
	}

	public unsafe Stream GetStream(FileAccess access, [MarshalAs(UnmanagedType.U1)] bool fForwardOnly)
	{
		//IL_002a: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CIByteStream_003E tCntPtr_003CIByteStream_003E);
		*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
		Stream result;
		try
		{
			IPart* piprt = m_piprt;
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, RAM, IByteStream**, int>)(*(ulong*)(*(long*)piprt + 136)))((nint)piprt, DetermineRAM(access, fForwardOnly), global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002EAddress(&tCntPtr_003CIByteStream_003E)));
			result = new BufferedStream(new ByteStream((IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E)), Name));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CIByteStream_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002E_007Bdtor_007D), &tCntPtr_003CIByteStream_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CIByteStream_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CIByteStream_003E);
			*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
		return result;
	}

	public void Delete()
	{
		m_package.DeletePart(Name);
	}

	private static RAM DetermineRAM(FileAccess access, [MarshalAs(UnmanagedType.U1)] bool fForwardOnly)
	{
		switch (access)
		{
		default:
			throw new ArgumentException("access");
		case FileAccess.ReadWrite:
			if (fForwardOnly)
			{
				throw new ArgumentException("fForwardOnly cannot be combined with r/w access.");
			}
			return (RAM)2u;
		case FileAccess.Write:
			return fForwardOnly ? ((RAM)4u) : ((RAM)2u);
		case FileAccess.Read:
			return (!fForwardOnly) ? ((RAM)1u) : ((RAM)0u);
		}
	}

	internal unsafe sealed override IRelationshipSource* GetRelationshipSource()
	{
		return (IRelationshipSource*)m_piprt;
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EOfficePart();
			return;
		}
		try
		{
			_0021OfficePart();
		}
		finally
		{
			base.Finalize();
		}
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~OfficePart()
	{
		Dispose(A_0: false);
	}
}
