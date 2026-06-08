using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using Mso;
using Mso.OpenXml;

namespace Microsoft.Office.Server.OpenXml;

internal sealed class OfficeRelationship : IDisposable
{
	private OfficeRelationshipSource m_relsrc = null;

	private unsafe IRelationship* m_pir = null;

	private string m_strId = null;

	private string m_strTarget = null;

	public unsafe bool IsExternal
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0012: Expected I, but got I8
			IRelationship* pir = m_pir;
			return (byte)((((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)pir + 112)))((nint)pir) != 0) ? 1u : 0u) != 0;
		}
	}

	public unsafe string Target
	{
		get
		{
			//IL_002c: Expected I, but got I8
			if (m_strTarget == null)
			{
				uint num = 2084u;
				IRelationship* pir = m_pir;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0ICE_0040_W _0024ArrayType_0024_0024_0024BY0ICE_0040_W);
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint*, int>)(*(ulong*)(*(long*)pir + 48)))((nint)pir, (char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W), &num));
				m_strTarget = new string((char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W));
			}
			return m_strTarget;
		}
	}

	public unsafe string Id
	{
		get
		{
			//IL_002c: Expected I, but got I8
			if (m_strId == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MetroRelId metroRelId);
				global::_003CModule_003E.MetroRelId_002E_007Bctor_007D(&metroRelId);
				IRelationship* pir = m_pir;
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MetroRelId*, int>)(*(ulong*)(*(long*)pir + 96)))((nint)pir, &metroRelId));
				char* value = global::_003CModule_003E.MetroRelId_002EGet(&metroRelId);
				m_strId = new string(value);
			}
			return m_strId;
		}
	}

	public OfficeRelationshipSource Source => m_relsrc;

	internal unsafe OfficeRelationship(OfficeRelationshipSource relsrc, IRelationship* pir)
	{
		//IL_000f: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		if (relsrc == null)
		{
			throw new ArgumentNullException("relsrc");
		}
		if (pir == null)
		{
			throw new ArgumentNullException("pir");
		}
		m_relsrc = relsrc;
		m_pir = pir;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pir + 8)))((nint)pir);
	}

	private void _007EOfficeRelationship()
	{
		_0021OfficeRelationship();
	}

	private unsafe void _0021OfficeRelationship()
	{
		//IL_0017: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		IRelationship* pir = m_pir;
		if (pir != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pir + 16)))((nint)pir);
			m_pir = null;
		}
	}

	public unsafe OfficePart GetTargetPart()
	{
		//IL_0020: Expected I, but got I8
		//IL_0029: Expected I, but got I8
		//IL_0064: Expected I, but got I8
		//IL_0064: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
		OfficePart result;
		try
		{
			IRelationship* pir = m_pir;
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPart**, int>)(*(ulong*)(*(long*)pir + 72)))((nint)pir, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E)));
			IPart* piprt = (IPart*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E));
			result = new OfficePart(m_relsrc.Package, piprt);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
		return result;
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EOfficeRelationship();
			return;
		}
		try
		{
			_0021OfficeRelationship();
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

	~OfficeRelationship()
	{
		Dispose(A_0: false);
	}
}
