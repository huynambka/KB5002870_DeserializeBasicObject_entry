using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SynonymsEnumerator : IEnumerator
{
	private SynonymCollection synonyms;

	private Dictionary<string, Synonym>.Enumerator enumerator;

	object IEnumerator.Current => enumerator.Current.Value;

	public Synonym Current => enumerator.Current.Value;

	public SynonymsEnumerator(SynonymCollection synonyms)
	{
		this.synonyms = synonyms;
		enumerator = this.synonyms.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = synonyms.GetEnumeratorInternal();
	}
}
