using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class PropertyCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public Property Current => m_mpInternalEnumerator.Current as Property;

		protected sealed void Finalize()
		{
		}

		public sealed void Reset()
		{
			m_mpInternalEnumerator.Reset();
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public sealed bool MoveNext()
		{
			return m_mpInternalEnumerator.MoveNext();
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return m_mpInternalEnumerator.Current;
		}

		internal Enumerator(IEnumerator mpInternalEnumerator)
		{
			m_mpInternalEnumerator = mpInternalEnumerator;
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal PXMGDOMCollection m_parent;

	public sealed override object SyncRoot => ((ICollection)m_parent).SyncRoot;

	public sealed override bool IsSynchronized
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return ((ICollection)m_parent).IsSynchronized;
		}
	}

	public sealed override int Count => m_parent.Count;

	public Property this[string name] => m_parent.GetItem(name) as Property;

	public Property this[int index] => m_parent.GetItem(index) as Property;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public Property Find(string name)
	{
		return m_parent.GetItem(name) as Property;
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		PXMGDOMCollection parent = m_parent;
		if (null != parent)
		{
			parent.Dispose(fDestruction);
			m_parent = null;
		}
		GC.SuppressFinalize(this);
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_parent.GetEnumerator());
	}

	public void CopyTo(Property[] array, int index)
	{
		CopyTo(array as Array, index);
	}

	public sealed void CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_parent.GetEnumerator());
	}

	internal PropertyCollection()
	{
		m_parent = new PXMGDOMCollection();
	}

	internal void AddProperty(string name, object value)
	{
		Property property = new Property();
		property.name = name;
		property.value = value;
		m_parent.GetInnerList().Add(property);
	}

	internal void AddProperty(Property property)
	{
		m_parent.GetInnerList().Add(property);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
