using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.AdomdServer;
using Microsoft.AnalysisServices.Dax.ExtensionInterfaces;

namespace Microsoft.AnalysisServices.Dax.Extensions;

public class PCManagedDaxIterator : IEnumerator<IReadOnlyRow>
{
	protected DaxRow m_mspCurrentRow;

	protected unsafe XLIRowIterator* m_rRowIterator;

	protected unsafe PFVectorPtr_003CPFVariant_0020const_0020_002CPFVectorSupport_003A_003AMinPtrManip_003CPFVariant_0020const_0020_003E_0020_003E* m_prgpvarRowValues;

	protected int m_cColumns;

	protected bool disposed;

	public override IReadOnlyRow Current => (IReadOnlyRow)(object)m_mspCurrentRow;

	public unsafe PCManagedDaxIterator(XLIRowIterator* in_rRowIterator)
	{
		//IL_0024: Expected I, but got I8
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0054: Expected I, but got I8
		//IL_0072: Expected I, but got I8
		m_rRowIterator = in_rRowIterator;
		disposed = false;
		m_mspCurrentRow = new DaxRow(m_cColumns = (int)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)in_rRowIterator + 472)))((nint)in_rRowIterator));
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		XLIRowIterator* rRowIterator = m_rRowIterator;
		int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)rRowIterator + 440)))((nint)rRowIterator);
		if (num < 0)
		{
			throw new AdomdException(num, revertToErrorCount);
		}
		m_prgpvarRowValues = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFVectorPtr_003CPFVariant_0020const_0020_002CPFVectorSupport_003A_003AMinPtrManip_003CPFVariant_0020const_0020_003E_0020_003E*>)(*(ulong*)(*(long*)in_rRowIterator + 464)))((nint)in_rRowIterator);
	}

	protected virtual void Finalize()
	{
		Dispose(disposing: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe virtual bool MoveNext()
	{
		//IL_0015: Expected I, but got I8
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0073: Expected I, but got I8
		XLIRowIterator* rRowIterator = m_rRowIterator;
		int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)rRowIterator + 448)))((nint)rRowIterator);
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		if (num < 0)
		{
			throw new AdomdException(num, revertToErrorCount);
		}
		if (num == 1)
		{
			return false;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFAutoElapsedTimeExecutionStatisticsUpdater pFAutoElapsedTimeExecutionStatisticsUpdater);
		global::_003CModule_003E._003F_003F0PFAutoElapsedTimeExecutionStatisticsUpdater_0040_0040_0024_0024FQEAA_0040W4ExecutionStat_0040_0040_0040Z(&pFAutoElapsedTimeExecutionStatisticsUpdater, 200);
		try
		{
			if (m_mspCurrentRow.Pinned)
			{
				m_mspCurrentRow = new DaxRow(m_cColumns);
			}
			int num2 = 0;
			if (0 < m_cColumns)
			{
				do
				{
					PFVariant* ptr = (PFVariant*)(*(ulong*)global::_003CModule_003E.PFVectorBase_003CPFVariant_0020const_0020_002A_002CPFVectorSupport_003A_003AMinPtrManip_003CPFVariant_0020const_0020_003E_0020_003E_002E_005B_005D((PFVectorBase_003CPFVariant_0020const_0020_002A_002CPFVectorSupport_003A_003AMinPtrManip_003CPFVariant_0020const_0020_003E_0020_003E*)m_prgpvarRowValues, num2));
					if (ptr != null)
					{
						m_mspCurrentRow[num2] = global::_003CModule_003E.MarshallVariant(ptr);
					}
					num2++;
				}
				while (num2 < m_cColumns);
			}
			global::_003CModule_003E._003FUpdate_0040PFExecutionStatistics_0040_0040_0024_0024FSAXW4ExecutionStat_0040_0040_J_0040Z(204, 1L);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAutoElapsedTimeExecutionStatisticsUpdater*, void>)(&global::_003CModule_003E.PFAutoElapsedTimeExecutionStatisticsUpdater_002E_007Bdtor_007D), &pFAutoElapsedTimeExecutionStatisticsUpdater);
			throw;
		}
		global::_003CModule_003E.PFAutoElapsedTimeExecutionStatisticsUpdater_002E_007Bdtor_007D(&pFAutoElapsedTimeExecutionStatisticsUpdater);
		return true;
	}

	public unsafe virtual void Reset()
	{
		//IL_0015: Expected I, but got I8
		XLIRowIterator* rRowIterator = m_rRowIterator;
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)rRowIterator + 440)))((nint)rRowIterator);
	}

	public virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				m_mspCurrentRow = null;
			}
			disposed = true;
		}
	}

	public virtual void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	[SpecialName]
	object IEnumerator.get_Current()
	{
		return m_mspCurrentRow;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
