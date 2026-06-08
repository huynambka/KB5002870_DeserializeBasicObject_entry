using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class KeywordCollection : IEnumerable
{
	internal Dictionary<string, Keyword> specialTerms;

	internal Keywords parent;

	private BestBet parentBestBet;

	private bool isPopulated;

	private KeywordView view;

	private KeywordFilter filter;

	private string filterValue;

	public Keyword this[string term]
	{
		get
		{
			if (specialTerms.ContainsKey(term))
			{
				return specialTerms[term];
			}
			Keyword specialTerm = parent.searchAdminProxy.GetSpecialTerm(term, parent.SiteID.ToString());
			if (specialTerm != null)
			{
				specialTerm.parent = parent;
				specialTerms.Add(term, specialTerm);
			}
			return specialTerm;
		}
	}

	public int Count
	{
		get
		{
			if (!isPopulated)
			{
				if (parentBestBet != null)
				{
					return parent.searchAdminProxy.GetSpecialTermsCountForBestBet(parentBestBet);
				}
				return parent.searchAdminProxy.GetSpecialTermsCount(view, filter, filterValue, parent.SiteID.ToString());
			}
			return specialTerms.Count;
		}
	}

	public Keyword Create(string term, DateTime startDate)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		Keyword term2 = new Keyword(term, startDate, parent);
		parent.searchAdminProxy.AddSpecialTerm(ref term2, parent.SiteID.ToString());
		term2.parent = parent;
		ULS.SendTraceTag(1684878964u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "New Special Term [{0}] created", term2.id);
		specialTerms.Add(term2.Term, term2);
		return term2;
	}

	public IEnumerator GetEnumerator()
	{
		return new KeywordsEnumerator(this);
	}

	internal KeywordCollection(Keywords parent)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		this.parent = parent;
		parentBestBet = null;
		specialTerms = new Dictionary<string, Keyword>();
		view = KeywordView.AllKeywords;
		filter = KeywordFilter.None;
		filterValue = null;
	}

	internal KeywordCollection(BestBet parentBestBet)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parentBestBet);
		this.parentBestBet = parentBestBet;
		parent = parentBestBet.Parent;
		specialTerms = new Dictionary<string, Keyword>();
		view = KeywordView.AllKeywords;
		filter = KeywordFilter.None;
		filterValue = null;
	}

	internal KeywordCollection(Keywords parent, KeywordView view, KeywordFilter filter, string value)
	{
		specialTerms = new Dictionary<string, Keyword>();
		this.parent = parent;
		this.view = view;
		this.filter = filter;
		filterValue = value;
	}

	internal Dictionary<string, Keyword>.Enumerator GetEnumeratorInternal()
	{
		EnsurePopulated();
		return specialTerms.GetEnumerator();
	}

	internal void Remove(Keyword specialTerm)
	{
		SpecialTermsCommon.ThrowIfParentIsNull(parent);
		specialTerms.Remove(specialTerm.Term);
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
		if (parentBestBet != null)
		{
			specialTerms = parent.searchAdminProxy.GetSpecialTermsInfoForBestBet(parentBestBet);
		}
		else
		{
			specialTerms = parent.searchAdminProxy.GetSpecialTermsInfo(view, filter, filterValue, parent.SiteID.ToString());
		}
		foreach (Keyword value in specialTerms.Values)
		{
			value.parent = parent;
		}
		isPopulated = true;
	}
}
