using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ScopesEnumerator : IEnumerator
{
	private ScopeCollection scopes;

	private IEnumerator<KeyValuePair<int, Scope>> enumerator;

	object IEnumerator.Current => enumerator.Current.Value;

	public Scope Current => enumerator.Current.Value;

	public ScopesEnumerator(ScopeCollection scopes)
	{
		this.scopes = scopes;
		enumerator = this.scopes.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = scopes.GetEnumeratorInternal();
	}
}
