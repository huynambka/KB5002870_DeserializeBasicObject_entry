using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Tuple : IDisposable
{
	internal InternalObject m_MDFTuple;

	internal InternalObject m_set;

	internal MemberCollection m_members;

	public MemberCollection Members
	{
		get
		{
			if (m_members == null)
			{
				m_members = new MemberCollection(this);
			}
			return m_members;
		}
	}

	public int TupleOrdinal => 0;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject mDFTuple = m_MDFTuple;
			if (null != mDFTuple)
			{
				mDFTuple.Dispose(fDestruction: false);
				m_MDFTuple = null;
				m_members = null;
				m_set = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal unsafe Tuple(MDFTuple* in_pTuple)
	{
		m_MDFTuple = new InternalObject((global::IUnknown*)in_pTuple);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
