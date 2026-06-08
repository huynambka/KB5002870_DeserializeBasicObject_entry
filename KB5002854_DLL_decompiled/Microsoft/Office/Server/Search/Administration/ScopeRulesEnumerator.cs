using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScopeRulesEnumerator : IEnumerator
{
	private ScopeRuleCollection rules;

	private IEnumerator<KeyValuePair<int, ScopeRule>> enumerator;

	object IEnumerator.Current => enumerator.Current.Value;

	public ScopeRule Current => enumerator.Current.Value;

	public ScopeRulesEnumerator(ScopeRuleCollection rules)
	{
		this.rules = rules;
		enumerator = this.rules.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = rules.GetEnumeratorInternal();
	}
}
