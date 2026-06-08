using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal sealed class StandardEnumerator : IEnumerator
{
	private const int IndexResetValue = -1;

	private int index;

	private int validVersion;

	private CollectionBase collection;

	public object Current
	{
		get
		{
			if (index < 0 || index >= collection.Count)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorOutsideBounds"));
			}
			return collection.GetItem(index);
		}
	}

	private bool isValid => validVersion == collection.Version;

	internal StandardEnumerator(CollectionBase collection)
	{
		index = -1;
		validVersion = collection.Version;
		this.collection = collection;
	}

	public bool MoveNext()
	{
		if (!isValid)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorStale"));
		}
		checked
		{
			index++;
			return index < collection.Count;
		}
	}

	public void Reset()
	{
		if (!isValid)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorStale"));
		}
		index = -1;
	}
}
internal sealed class StandardEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator where T : class
{
	private const int IndexResetValue = -1;

	private int index;

	private int validVersion;

	private CollectionBase<T> collection;

	public T Current
	{
		get
		{
			if (index < 0 || index >= collection.Count)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorOutsideBounds"));
			}
			return collection.GetItem(index);
		}
	}

	object IEnumerator.Current => Current;

	private bool isValid => validVersion == collection.Version;

	internal StandardEnumerator(CollectionBase<T> collection)
	{
		index = -1;
		validVersion = collection.Version;
		this.collection = collection;
	}

	public bool MoveNext()
	{
		if (!isValid)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorStale"));
		}
		checked
		{
			index++;
			return index < collection.Count;
		}
	}

	public void Reset()
	{
		if (!isValid)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorStale"));
		}
		index = -1;
	}

	public void Dispose()
	{
	}
}
