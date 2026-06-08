using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using Mso;
using Mso.OpenXml;

namespace Microsoft.Office.Server.OpenXml;

internal sealed class OfficePartEnum : IOfficePartEnumerator
{
	private OfficePackage m_package = null;

	private unsafe IPartEnumerator* m_piprtenum = null;

	private OfficePart m_partCurrent = null;

	public unsafe virtual string CurrentPartName
	{
		get
		{
			//IL_001e: Expected I, but got I8
			uint num = 2084u;
			IPartEnumerator* piprtenum = m_piprtenum;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0ICE_0040_W _0024ArrayType_0024_0024_0024BY0ICE_0040_W);
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint*, int>)(*(ulong*)(*(long*)piprtenum + 24)))((nint)piprtenum, (char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W), &num));
			return new string((char*)(&_0024ArrayType_0024_0024_0024BY0ICE_0040_W));
		}
	}

	public unsafe virtual OfficePart CurrentPart
	{
		get
		{
			//IL_0028: Expected I, but got I8
			//IL_003c: Expected I, but got I8
			//IL_006a: Expected I, but got I8
			//IL_006a: Expected I, but got I8
			if (m_partCurrent == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
				*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
				try
				{
					IPartEnumerator* piprtenum = m_piprtenum;
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPart**, int>)(*(ulong*)(*(long*)piprtenum + 32)))((nint)piprtenum, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E)));
					m_partCurrent = new OfficePart(m_package, (IPart*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E)));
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
			}
			return m_partCurrent;
		}
	}

	public virtual object Current => CurrentPart;

	internal unsafe OfficePartEnum(OfficePackage package, IPartEnumerator* piprtenum)
	{
		//IL_000f: Expected I, but got I8
		//IL_0052: Expected I, but got I8
		if (package == null)
		{
			throw new ArgumentNullException("package");
		}
		if (piprtenum == null)
		{
			throw new ArgumentNullException("piprtenum");
		}
		m_package = package;
		m_piprtenum = piprtenum;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)piprtenum + 8)))((nint)piprtenum);
	}

	private void _007EOfficePartEnum()
	{
		_0021OfficePartEnum();
	}

	private unsafe void _0021OfficePartEnum()
	{
		//IL_001d: Expected I, but got I8
		//IL_0026: Expected I, but got I8
		DisposeCurrentPart();
		IPartEnumerator* piprtenum = m_piprtenum;
		if (piprtenum != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)piprtenum + 16)))((nint)piprtenum);
			m_piprtenum = null;
		}
		m_package = null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool MoveNext()
	{
		//IL_0018: Expected I, but got I8
		DisposeCurrentPart();
		IPartEnumerator* piprtenum = m_piprtenum;
		return (byte)((((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)piprtenum + 40)))((nint)piprtenum) != 0) ? 1u : 0u) != 0;
	}

	public unsafe void Reset()
	{
		//IL_0018: Expected I, but got I8
		DisposeCurrentPart();
		IPartEnumerator* piprtenum = m_piprtenum;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)piprtenum + 48)))((nint)piprtenum);
	}

	private void DisposeCurrentPart()
	{
		OfficePart partCurrent = m_partCurrent;
		if (partCurrent != null)
		{
			((IDisposable)partCurrent).Dispose();
			m_partCurrent = null;
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EOfficePartEnum();
			return;
		}
		try
		{
			_0021OfficePartEnum();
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

	~OfficePartEnum()
	{
		Dispose(A_0: false);
	}
}
