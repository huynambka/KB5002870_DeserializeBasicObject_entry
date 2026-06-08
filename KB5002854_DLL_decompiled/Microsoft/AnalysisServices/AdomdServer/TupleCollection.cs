using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class TupleCollection : IEnumerable, IDisposable
{
	public sealed class Enumerator : IEnumerator, IDisposable
	{
		internal PXMGDOMSetBasedEnumerator m_parent;

		public Tuple Current => m_parent.GetCurrent() as Tuple;

		protected sealed void Finalize()
		{
			Dispose(fDestruction: true);
		}

		internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
		{
			if (!fDestruction)
			{
				PXMGDOMSetBasedEnumerator parent = m_parent;
				if (null != parent)
				{
					parent.Dispose(fDestruction: false);
					m_parent = null;
				}
				GC.SuppressFinalize(this);
			}
		}

		public sealed void Dispose()
		{
			Dispose(fDestruction: false);
		}

		public sealed void Reset()
		{
			m_parent.Reset();
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public sealed bool MoveNext()
		{
			return m_parent.MoveNext();
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return m_parent.GetCurrent();
		}

		internal Enumerator(TupleCollection parentCollection)
		{
			m_parent = new PXMGDOMSetBasedEnumerator(parentCollection.m_parent);
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal PXMGDOMSetBasedCollection m_parent;

	public int Count => m_parent.GetCount();

	public Tuple this[int index] => m_parent.GetItem(index) as Tuple;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			PXMGDOMSetBasedCollection parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	internal TupleCollection()
	{
		m_parent = new PXMGDOMSetBasedCollection();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
