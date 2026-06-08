using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SynonymCollection : IEnumerable
{
	internal Dictionary<string, Synonym> synonyms;

	private Keyword parentSpecialTerm;

	private bool isPopulated;

	internal SpecialTermDatabase database;

	public Synonym this[string term]
	{
		get
		{
			if (synonyms.ContainsKey(term))
			{
				return synonyms[term];
			}
			Synonym synonym = parentSpecialTerm.parent.searchAdminProxy.GetSynonym(term, parentSpecialTerm);
			synonym.parentSpecialTerm = parentSpecialTerm;
			synonyms.Add(term, synonym);
			return synonym;
		}
	}

	public int Count
	{
		get
		{
			if (!isPopulated)
			{
				return parentSpecialTerm.parent.searchAdminProxy.GetSynonymsCountForSpecialTerm(parentSpecialTerm);
			}
			return synonyms.Count;
		}
	}

	public Synonym Create(string term)
	{
		Synonym synonym = new Synonym(term, parentSpecialTerm);
		parentSpecialTerm.parent.searchAdminProxy.AddSynonym(synonym, parentSpecialTerm);
		ULS.SendTraceTag(1684879215u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "New Synonym created");
		synonyms.Add(synonym.term, synonym);
		return synonym;
	}

	public IEnumerator GetEnumerator()
	{
		return new SynonymsEnumerator(this);
	}

	internal void Remove(Synonym syn)
	{
		synonyms.Remove(syn.term);
	}

	internal SynonymCollection(Keyword parentSpecialTerm)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parentSpecialTerm);
		this.parentSpecialTerm = parentSpecialTerm;
		synonyms = new Dictionary<string, Synonym>();
		isPopulated = false;
	}

	internal Dictionary<string, Synonym>.Enumerator GetEnumeratorInternal()
	{
		EnsurePopulated();
		return synonyms.GetEnumerator();
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		synonyms = parentSpecialTerm.parent.searchAdminProxy.GetSynonymsInfoSpecialTerm(parentSpecialTerm);
		isPopulated = true;
		if (synonyms == null)
		{
			return;
		}
		foreach (Synonym value in synonyms.Values)
		{
			value.parentSpecialTerm = parentSpecialTerm;
		}
	}
}
