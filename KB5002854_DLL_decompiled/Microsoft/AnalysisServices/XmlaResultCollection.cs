using System;
using System.Collections;

namespace Microsoft.AnalysisServices;

[Serializable]
public sealed class XmlaResultCollection : ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	public int Count => items.Count;

	public XmlaResult this[int index] => (XmlaResult)items[index];

	public bool ContainsErrors
	{
		get
		{
			int i = 0;
			for (int count = items.Count; i < count; i++)
			{
				if (((XmlaResult)items[i]).ContainsErrors)
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool ContainsInvalidSessionError
	{
		get
		{
			int i = 0;
			for (int count = items.Count; i < count; i++)
			{
				if (((XmlaResult)items[i]).ContainsInvalidSessionError)
				{
					return true;
				}
			}
			return false;
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	internal XmlaResultCollection()
	{
	}

	internal void Add(XmlaResult item)
	{
		items.Add(item);
	}

	internal static Exception ExceptionOnError(XmlaResultCollection col)
	{
		OperationException ex = new OperationException(col);
		if (col.ContainsInvalidSessionError)
		{
			return new XmlaStreamException(ex);
		}
		return ex;
	}

	internal static Exception ExceptionOnError(XmlaResult res)
	{
		OperationException ex = new OperationException(res);
		if (res.ContainsInvalidSessionError)
		{
			return new XmlaStreamException(ex);
		}
		return ex;
	}
}
