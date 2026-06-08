using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class PositionCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private PositionCollection positions;

		public Position Current
		{
			get
			{
				try
				{
					return positions[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(PositionCollection positions)
		{
			this.positions = positions;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= positions.Count)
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

	private Set set;

	private string cubeName;

	private AdomdConnection connection;

	public Position this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			Tuple tuple = new Tuple(connection, set, index, cubeName);
			return new Position(connection, tuple, cubeName);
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

	internal PositionCollection(AdomdConnection connection, Set set, string cubeName)
	{
		this.connection = connection;
		this.set = set;
		this.cubeName = cubeName;
		if (set.AxisDataset.Count > 0)
		{
			internalCollection = set.AxisDataset[0].Rows;
		}
		else
		{
			internalCollection = null;
		}
	}

	public void CopyTo(Position[] array, int index)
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
