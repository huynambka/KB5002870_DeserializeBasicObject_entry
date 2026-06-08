using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class StandardEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator where T : class
{
	private const int IndexResetValue = -1;

	private int index;

	private int validVersion;

	private GenericCollection<T> collection;

	public T Current
	{
		get
		{
			if (index < 0 || index >= collection.Count)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorOutsideBounds"));
			}
			return collection[index];
		}
	}

	object IEnumerator.Current => Current;

	private bool IsValid => validVersion == collection.Version;

	internal StandardEnumerator(GenericCollection<T> collection)
	{
		index = -1;
		validVersion = collection.Version;
		this.collection = collection;
	}

	public void Dispose()
	{
	}

	public bool MoveNext()
	{
		if (!IsValid)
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
		if (!IsValid)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorEnumeratorStale"));
		}
		index = -1;
	}
}
