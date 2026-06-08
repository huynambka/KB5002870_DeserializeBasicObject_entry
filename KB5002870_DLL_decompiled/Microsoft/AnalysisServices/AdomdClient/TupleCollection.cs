using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class TupleCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private TupleCollection tuples;

		public Tuple Current
		{
			get
			{
				try
				{
					return tuples[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(TupleCollection tuples)
		{
			this.tuples = tuples;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= tuples.Count)
			{
				return false;
			}
			return true;
		}

		public void Reset()
		{
			currentIndex = -1;
		}
	}

	private DataRowCollection internalCollection;

	private Set axis;

	private string cubeName;

	private AdomdConnection connection;

	public Tuple this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new Tuple(connection, axis, index, cubeName);
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => internalCollection.SyncRoot;

	public int Count
	{
		get
		{
			if (internalCollection != null)
			{
				return internalCollection.Count;
			}
			return 0;
		}
	}

	internal TupleCollection(AdomdConnection connection, Set axis, string cubeName)
	{
		this.connection = connection;
		this.axis = axis;
		this.cubeName = cubeName;
		if (axis.AxisDataset.Count > 0)
		{
			internalCollection = axis.AxisDataset[0].Rows;
		}
		else
		{
			internalCollection = null;
		}
	}

	public void CopyTo(Tuple[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		AdomdUtils.CheckCopyToParameters(array, index, Count);
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
