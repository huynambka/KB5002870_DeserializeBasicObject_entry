using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class ReadOnlyCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	private ICollection<T> _baseCollection;

	int ICollection<T>.Count
	{
		get
		{
			IsOperationAllowed();
			return _baseCollection.Count;
		}
	}

	bool ICollection<T>.IsReadOnly
	{
		get
		{
			IsOperationAllowed();
			return true;
		}
	}

	internal ReadOnlyCollection(ICollection<T> baseCollection)
	{
		_baseCollection = baseCollection;
	}

	internal void Disconnect()
	{
		_baseCollection = null;
	}

	private void IsOperationAllowed()
	{
		if (_baseCollection == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInvalidOperation)));
		}
	}

	private void GiveCannotModifyError()
	{
		IsOperationAllowed();
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyObjectsInvalidOperation)));
	}

	void ICollection<T>.Add(T item)
	{
		GiveCannotModifyError();
	}

	void ICollection<T>.Clear()
	{
		GiveCannotModifyError();
	}

	bool ICollection<T>.Contains(T item)
	{
		IsOperationAllowed();
		return _baseCollection.Contains(item);
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
		IsOperationAllowed();
		_baseCollection.CopyTo(array, arrayIndex);
	}

	bool ICollection<T>.Remove(T item)
	{
		GiveCannotModifyError();
		return false;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		IsOperationAllowed();
		return _baseCollection.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		IsOperationAllowed();
		return _baseCollection.GetEnumerator();
	}
}
