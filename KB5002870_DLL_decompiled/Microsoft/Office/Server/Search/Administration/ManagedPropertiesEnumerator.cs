using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ManagedPropertiesEnumerator : IEnumerator<ManagedProperty>, IDisposable, IEnumerator
{
	private readonly ManagedPropertyCollection managedProperties;

	private IEnumerator<KeyValuePair<string, ManagedProperty>> enumerator;

	object IEnumerator.Current => enumerator.Current.Value;

	public ManagedProperty Current => enumerator.Current.Value;

	public ManagedPropertiesEnumerator(ManagedPropertyCollection managedProperties)
	{
		this.managedProperties = managedProperties;
		enumerator = this.managedProperties.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = managedProperties.GetEnumeratorInternal();
	}

	public void Dispose()
	{
		enumerator.Dispose();
	}
}
