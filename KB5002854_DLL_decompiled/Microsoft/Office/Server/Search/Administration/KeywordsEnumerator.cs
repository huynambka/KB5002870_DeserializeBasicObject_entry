using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class KeywordsEnumerator : IEnumerator
{
	private KeywordCollection specialTerms;

	private Dictionary<string, Keyword>.Enumerator enumerator;

	object IEnumerator.Current => enumerator.Current.Value;

	public Keyword Current => enumerator.Current.Value;

	public KeywordsEnumerator(KeywordCollection specialTerms)
	{
		this.specialTerms = specialTerms;
		enumerator = this.specialTerms.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = specialTerms.GetEnumeratorInternal();
	}
}
