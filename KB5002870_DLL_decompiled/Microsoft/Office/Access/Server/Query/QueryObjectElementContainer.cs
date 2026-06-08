using System;
using System.Collections;

namespace Microsoft.Office.Access.Server.Query;

internal abstract class QueryObjectElementContainer : ICollection, IEnumerable
{
	public abstract int Count { get; }

	public virtual object SyncRoot => null;

	public virtual bool IsSynchronized => false;

	public virtual void CopyTo(Array array, int count)
	{
		throw new NotSupportedException();
	}

	public abstract IEnumerator GetEnumerator();
}
