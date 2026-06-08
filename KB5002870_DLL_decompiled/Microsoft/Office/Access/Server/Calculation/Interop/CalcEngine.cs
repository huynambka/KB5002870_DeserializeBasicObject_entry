using System;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Calculation.Interop;

internal class CalcEngine : IDisposable
{
	private bool m_disposed;

	private EngineInterop m_engineInterop;

	private unsafe void* m_pcalcEngine;

	internal unsafe void* CalcLib => m_pcalcEngine;

	internal unsafe CalcEngine(EngineInterop engineInterop, int lcidLocaleData, int lcidLocaleCollation)
	{
		//IL_000e: Expected I, but got I8
		m_pcalcEngine = null;
		m_engineInterop = engineInterop;
		m_disposed = false;
		m_pcalcEngine = engineInterop.InitCalclib(lcidLocaleData, lcidLocaleCollation);
	}

	internal unsafe void ReleaseCalcEngine()
	{
		//IL_001e: Expected I, but got I8
		void* pcalcEngine = m_pcalcEngine;
		if (pcalcEngine != null)
		{
			m_engineInterop.ReleaseCalclib(pcalcEngine);
			m_pcalcEngine = null;
		}
	}

	private void _007ECalcEngine()
	{
		_0021CalcEngine();
	}

	private void _0021CalcEngine()
	{
		ULS.SendWatsonOnExceptionTag(1684240944u, ULSCat.msoulscat_ACCSRV_Expression, string.Concat(GetType(), ": Error in finalizer."), fRethrowException: false, FinalizeDelegate, null, null);
	}

	private void FinalizeDelegate()
	{
		if (!m_disposed)
		{
			ReleaseCalcEngine();
		}
		m_disposed = true;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_0021CalcEngine();
			return;
		}
		try
		{
			_0021CalcEngine();
		}
		finally
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~CalcEngine()
	{
		Dispose(A_0: false);
	}
}
