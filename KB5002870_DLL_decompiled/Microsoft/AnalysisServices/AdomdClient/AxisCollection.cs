using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AxisCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private AxisCollection axes;

		public Axis Current
		{
			get
			{
				try
				{
					return axes[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(AxisCollection axes)
		{
			this.axes = axes;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= axes.Count)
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

	private IDSFAxisCollection internalCollection;

	private AdomdConnection connection;

	private CellSet cellset;

	private string cubeName;

	public Axis this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			IDSFDataSet dataset = internalCollection[index];
			return new Axis(connection, dataset, cubeName, cellset, index);
		}
	}

	public Axis this[string index]
	{
		get
		{
			Axis axis = Find(index);
			if (null == axis)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return axis;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => internalCollection.SyncRoot;

	public int Count => internalCollection.Count;

	internal AxisCollection(AdomdConnection connection, CellSet cellset, string cubeName)
	{
		this.connection = connection;
		this.cellset = cellset;
		this.cubeName = cubeName;
		internalCollection = cellset.Formatter.AxesList;
	}

	public Axis Find(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		int num = 0;
		foreach (IDSFDataSet item in internalCollection)
		{
			if (item.DataSetName == name)
			{
				return new Axis(connection, item, cubeName, cellset, num);
			}
			num++;
		}
		return null;
	}

	public void CopyTo(Axis[] array, int index)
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

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}
}
