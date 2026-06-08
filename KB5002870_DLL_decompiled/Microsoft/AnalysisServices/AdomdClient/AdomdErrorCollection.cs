using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

[Serializable]
public sealed class AdomdErrorCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private IEnumerator enumer;

		public AdomdError Current => (AdomdError)enumer.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(AdomdErrorCollection errors)
		{
			enumer = errors.errors.GetEnumerator();
		}

		public bool MoveNext()
		{
			return enumer.MoveNext();
		}

		public void Reset()
		{
			enumer.Reset();
		}
	}

	private ArrayList errors = new ArrayList();

	public AdomdError this[int index] => (AdomdError)errors[index];

	public bool IsSynchronized => false;

	public object SyncRoot => errors.SyncRoot;

	public int Count => errors.Count;

	internal AdomdErrorCollection()
	{
	}

	public void CopyTo(AdomdError[] array, int index)
	{
		errors.CopyTo(array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		errors.CopyTo(array, index);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal void Add(AdomdError error)
	{
		errors.Add(error);
	}
}
