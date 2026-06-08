using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoAxisCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private OlapInfoAxisCollection axes;

		public OlapInfoAxis Current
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

		internal Enumerator(OlapInfoAxisCollection axes)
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

	private MDDatasetFormatter formatter;

	private OlapInfoAxis[] axesCach;

	private Hashtable namesHash;

	public OlapInfoAxis this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (axesCach[index] == null)
			{
				axesCach[index] = new OlapInfoAxis(formatter.AxesList[index]);
			}
			return axesCach[index];
		}
	}

	public OlapInfoAxis this[string name]
	{
		get
		{
			OlapInfoAxis olapInfoAxis = Find(name);
			if (olapInfoAxis == null)
			{
				throw new ArgumentException(SR.ICollection_ItemWithThisNameDoesNotExistInTheCollection, "name");
			}
			return olapInfoAxis;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => axesCach.SyncRoot;

	public int Count => axesCach.Length;

	internal OlapInfoAxisCollection(MDDatasetFormatter formatter)
	{
		this.formatter = formatter;
		axesCach = new OlapInfoAxis[formatter.AxesList.Count];
		for (int i = 0; i < axesCach.Length; i++)
		{
			axesCach[i] = null;
		}
	}

	public OlapInfoAxis Find(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (namesHash == null)
		{
			namesHash = new Hashtable(Count);
			for (int i = 0; i < formatter.AxesList.Count; i++)
			{
				string dataSetName = formatter.AxesList[i].DataSetName;
				if (namesHash[dataSetName] == null)
				{
					namesHash[dataSetName] = i;
				}
			}
		}
		if (!namesHash.ContainsKey(name))
		{
			return null;
		}
		int index = (int)namesHash[name];
		return this[index];
	}

	public void CopyTo(OlapInfoAxis[] array, int index)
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
