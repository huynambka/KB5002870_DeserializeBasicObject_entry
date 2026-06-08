using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Mso;
using Mso.OpenXml;

namespace Microsoft.Office.Server.OpenXml;

internal sealed class OfficeRelationshipEnum : IOfficeRelationshipEnumerator
{
	private OfficeRelationshipSource m_relsrc = null;

	private unsafe IRelationshipEnumerator* m_pirenum = null;

	private OfficeRelationship m_relCurrent = null;

	public OfficeRelationshipSource Source => m_relsrc;

	public unsafe virtual OfficeRelationship CurrentRelationship
	{
		get
		{
			//IL_0028: Expected I, but got I8
			//IL_003c: Expected I, but got I8
			//IL_006a: Expected I, but got I8
			//IL_006a: Expected I, but got I8
			if (m_relCurrent == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
				*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) = 0L;
				try
				{
					IRelationshipEnumerator* pirenum = m_pirenum;
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationship**, int>)(*(ulong*)(*(long*)pirenum + 24)))((nint)pirenum, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E)));
					m_relCurrent = new OfficeRelationship(m_relsrc, (IRelationship*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
					throw;
				}
				if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) != 0L)
				{
					long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
					*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) = 0L;
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
				}
			}
			return m_relCurrent;
		}
	}

	public virtual object Current => CurrentRelationship;

	internal unsafe OfficeRelationshipEnum(OfficeRelationshipSource relsrc, IRelationshipEnumerator* pirenum)
	{
		//IL_000f: Expected I, but got I8
		//IL_0052: Expected I, but got I8
		if (relsrc == null)
		{
			throw new ArgumentNullException("relsrc");
		}
		if (pirenum == null)
		{
			throw new ArgumentNullException("pirenum");
		}
		m_relsrc = relsrc;
		m_pirenum = pirenum;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pirenum + 8)))((nint)pirenum);
	}

	private void _007EOfficeRelationshipEnum()
	{
		_0021OfficeRelationshipEnum();
	}

	private unsafe void _0021OfficeRelationshipEnum()
	{
		//IL_001d: Expected I, but got I8
		//IL_0026: Expected I, but got I8
		DisposeCurrentRelationship();
		IRelationshipEnumerator* pirenum = m_pirenum;
		if (pirenum != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pirenum + 16)))((nint)pirenum);
			m_pirenum = null;
		}
		m_relsrc = null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool MoveNext()
	{
		//IL_0018: Expected I, but got I8
		DisposeCurrentRelationship();
		IRelationshipEnumerator* pirenum = m_pirenum;
		return (byte)((((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)pirenum + 40)))((nint)pirenum) != 0) ? 1u : 0u) != 0;
	}

	public unsafe void Reset()
	{
		//IL_0018: Expected I, but got I8
		DisposeCurrentRelationship();
		IRelationshipEnumerator* pirenum = m_pirenum;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)pirenum + 48)))((nint)pirenum);
	}

	private void DisposeCurrentRelationship()
	{
		OfficeRelationship relCurrent = m_relCurrent;
		if (relCurrent != null)
		{
			((IDisposable)relCurrent).Dispose();
			m_relCurrent = null;
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EOfficeRelationshipEnum();
			return;
		}
		try
		{
			_0021OfficeRelationshipEnum();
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

	~OfficeRelationshipEnum()
	{
		Dispose(A_0: false);
	}
}
