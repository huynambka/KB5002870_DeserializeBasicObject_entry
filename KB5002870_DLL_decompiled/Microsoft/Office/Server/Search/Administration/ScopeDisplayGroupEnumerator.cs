using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScopeDisplayGroupEnumerator : IEnumerator
{
	private ScopeDisplayGroup displayGroup;

	private IEnumerator<int> enumerator;

	object IEnumerator.Current => displayGroup.parentScopes.AllScopes[enumerator.Current];

	public Scope Current => displayGroup.parentScopes.AllScopes[enumerator.Current];

	public ScopeDisplayGroupEnumerator(ScopeDisplayGroup displayGroup)
	{
		this.displayGroup = displayGroup;
		enumerator = this.displayGroup.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = displayGroup.GetEnumeratorInternal();
	}
}
