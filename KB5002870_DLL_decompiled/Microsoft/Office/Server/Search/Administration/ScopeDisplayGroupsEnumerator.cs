using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScopeDisplayGroupsEnumerator : IEnumerator
{
	private ScopeDisplayGroupCollection displayGroups;

	private IEnumerator<KeyValuePair<int, ScopeDisplayGroup>> enumerator;

	object IEnumerator.Current => enumerator.Current.Value;

	public ScopeDisplayGroup Current => enumerator.Current.Value;

	public ScopeDisplayGroupsEnumerator(ScopeDisplayGroupCollection displayGroups)
	{
		this.displayGroups = displayGroups;
		enumerator = this.displayGroups.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = displayGroups.GetEnumeratorInternal();
	}
}
