using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningParameterCollectionInternal : ICollection, IEnumerable
{
	private ArrayList internalObjectCollection;

	public MiningParameter this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return (MiningParameter)internalObjectCollection[index];
		}
	}

	public int Count => internalObjectCollection.Count;

	public bool IsSynchronized => false;

	public object SyncRoot => internalObjectCollection.SyncRoot;

	internal MiningParameterCollectionInternal(string parameters)
	{
		internalObjectCollection = new ArrayList();
		ArrayList arrayList = new ArrayList();
		int i = 0;
		char c = ' ';
		char c2 = ' ';
		for (; i < parameters.Length; i++)
		{
			if (parameters[i] != '=' && parameters[i] != ',')
			{
				continue;
			}
			if (c == parameters[i])
			{
				if (parameters[i] == ',')
				{
					arrayList[arrayList.Count - 1] = i;
				}
				continue;
			}
			if (arrayList.Count == 0)
			{
				c2 = parameters[i];
			}
			arrayList.Add(i);
			c = parameters[i];
		}
		if (c2 == ',')
		{
			arrayList.RemoveAt(0);
		}
		if (arrayList.Count % 2 == 1)
		{
			arrayList.Add(parameters.Length);
		}
		int num = 0;
		i = 0;
		for (num = 0; num < arrayList.Count; num += 2)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			int num2 = Convert.ToInt32(arrayList[num], CultureInfo.InvariantCulture);
			int num3 = Convert.ToInt32(arrayList[num + 1], CultureInfo.InvariantCulture);
			empty = parameters.Substring(i, num2 - i);
			empty2 = parameters.Substring(num2 + 1, num3 - num2 - 1);
			i = num3 + 1;
			if (!string.IsNullOrEmpty(empty))
			{
				internalObjectCollection.Add(new MiningParameter(empty.Trim(), empty2.Trim()));
			}
		}
	}

	public IEnumerator GetEnumerator()
	{
		return new MiningParametersEnumerator(this);
	}

	public void CopyTo(Array array, int index)
	{
		internalObjectCollection.CopyTo(array, index);
	}
}
