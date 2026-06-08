using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Script.Services;
using System.Web.Services;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.OM.CodeBehind;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[ScriptService]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/taxonomy/soap/", Name = "Taxonomy internal web service", Description = "This web service is designed for Term Store Manager")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class TaxonomyInternalService : WebService
{
	private const int SUGGESTIONS_LIMIT = 20;

	private const char PathSeperator = ':';

	private IContainer components;

	public TaxonomyInternalService()
	{
		InitializeComponent();
		base.Context.Response.AppendHeader("X-Content-Type-Options", "nosniff");
	}

	[WebMethod]
	public MatchesReturnObject GetMatches(string terms, int lcid, string SSPList, string termSetList, Guid anchorId, bool isSpanTermSets, bool isSpanTermStores, bool isIncludeDeprecated, bool isIncludeUnavailable, bool isAddTerms, bool isIncludeTermSetName, bool isIncludePathData, bool isUseCommaAsDelimiter)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(SSPList, "SSPList");
		CommonUtilities.ConfirmNotNull(termSetList, "termSetList");
		terms = TaxonomyItem.NormalizeName(terms);
		SetThreadLcid(lcid);
		MatchesReturnObject matchesReturnObject = new MatchesReturnObject();
		List<MatchReturnObject> list = new List<MatchReturnObject>();
		checked
		{
			if (!string.IsNullOrEmpty(terms))
			{
				TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
				TermStore termStore = null;
				string[] array = SSPList.Split(';');
				string[] array2 = termSetList.Split(';');
				List<TermSet> list2 = new List<TermSet>();
				for (int i = 0; i < array2.Length; i++)
				{
					try
					{
						TermSet termSet = null;
						if (isSpanTermStores)
						{
							foreach (TermStore termStore2 in taxonomySession.TermStores)
							{
								termSet = termStore2.GetTermSet(new Guid(array2[i].Trim()));
								if (termSet != null)
								{
									list2.Add(termSet);
									break;
								}
							}
						}
						else if (array.Length != 0)
						{
							if (array.Length == 1)
							{
								termStore = taxonomySession.TermStores[new Guid(array[0])];
								goto IL_0136;
							}
							if (array.Length == array2.Length)
							{
								termStore = taxonomySession.TermStores[new Guid(array[i])];
								goto IL_0136;
							}
						}
						goto end_IL_008e;
						IL_0136:
						if (termStore != null)
						{
							termSet = termStore.GetTermSet(new Guid(array2[i].Trim()));
							if (termSet != null)
							{
								list2.Add(termSet);
							}
						}
						end_IL_008e:;
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(1635153209u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "GetMatch() - Term set guid is invalid.");
					}
				}
				Term term = null;
				if (list2 != null && anchorId != Guid.Empty && term == null)
				{
					foreach (TermSet item in list2)
					{
						term = item.GetTerm(anchorId);
						if (term != null)
						{
							break;
						}
					}
				}
				bool flag = true;
				string[] terms2 = null;
				if (isSpanTermSets && !isSpanTermStores && !isAddTerms)
				{
					string[] array3 = terms.Split('|');
					if (array3.Length < 2 || string.IsNullOrEmpty(array3[0]))
					{
						ULS.SendTraceTag(1718444594u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Missing delimiter or empty term in result string: " + terms);
					}
					else
					{
						terms2 = new string[1] { array3[0] + '|' + array3[array3.Length - 1] };
					}
				}
				else
				{
					flag = CommonUtilities.SplitTermsString(terms, isUseCommaAsDelimiter, out terms2);
				}
				if (flag && terms2 != null)
				{
					string[] array4 = terms2;
					foreach (string text in array4)
					{
						ResolveTerm(taxonomySession, termStore, lcid, text, list2, term, isSpanTermSets, isSpanTermStores, isIncludeUnavailable, isIncludeDeprecated, isAddTerms, isIncludeTermSetName, isIncludePathData, list);
					}
				}
			}
			if (list.Count > 0)
			{
				matchesReturnObject.ApplyMatches(list);
			}
			return matchesReturnObject;
		}
	}

	private static void ResolveTermWithId(Guid termId, TermStore termStore, TaxonomySession session, string name, string[] nameGuidArray, List<TermSet> termSets, Term anchorTerm, bool isAddTerms, bool isSpanTermSets, bool isSpanTermStores, bool isIncludeUnavailable, List<MatchReturnObject> matches)
	{
		bool flag = true;
		if (termId == new Guid("22222222-2222-2222-2222-222222222222") && isAddTerms)
		{
			flag = true;
		}
		else if (isSpanTermStores)
		{
			if (session.OfflineTermStoreNames.Count == 0)
			{
				Term term = session.GetTerm(termId);
				flag = IsTermValid(term, isIncludeUnavailable);
			}
			else
			{
				flag = true;
			}
		}
		else if (isSpanTermSets && termStore != null)
		{
			Term term2 = termStore.GetTerm(termId);
			flag = IsTermValid(term2, isIncludeUnavailable);
		}
		else if (termSets != null)
		{
			Term term3 = null;
			foreach (TermSet termSet in termSets)
			{
				term3 = termSet.GetTerm(termId);
				if (term3 != null)
				{
					break;
				}
			}
			if (term3 != null)
			{
				flag = anchorTerm == null || term3.GetIsDescendantOf(anchorTerm) || anchorTerm.Id == term3.Id;
				if (!term3.IsAvailableForTagging && !isIncludeUnavailable)
				{
					flag = false;
				}
			}
			else
			{
				flag = false;
			}
		}
		MatchReturnObject matchReturnObject = new MatchReturnObject();
		matchReturnObject.DefaultLabel = name;
		string text = string.Empty;
		for (int i = 1; i < nameGuidArray.Length; i = checked(i + 1))
		{
			if (i > 1)
			{
				text += '|';
			}
			text += nameGuidArray[i];
		}
		if (flag)
		{
			matchReturnObject.Id = text;
		}
		else
		{
			matchReturnObject.Id = Guid.Empty.ToString();
		}
		matchReturnObject.IsAmbiguous = false;
		matches.Add(matchReturnObject);
	}

	private static bool IsTermValid(Term term, bool isIncludeUnavailable)
	{
		if ((term != null && term.IsAvailableForTagging) || isIncludeUnavailable)
		{
			return true;
		}
		return false;
	}

	private static void ResolveTermSetIndependant(TaxonomySession session, TermStore termStore, int lcid, string name, bool isSpanTermSets, bool isSpanTermStores, bool isIncludeUnavailable, bool isIncludeDeprecated, bool isAddTerms, bool isIncludeTermSetName, bool isIncludePathData, List<MatchReturnObject> matches)
	{
		TermCollection termCollection = null;
		bool flag = false;
		try
		{
			termCollection = ((!isSpanTermStores) ? termStore.GetTerms(name, lcid, defaultLabelOnly: false, StringMatchOption.ExactMatch, 1000, !isIncludeUnavailable, !isIncludeDeprecated, excludeKeyword: false) : session.GetTerms(name, lcid, defaultLabelOnly: false, StringMatchOption.ExactMatch, 1000, !isIncludeUnavailable, !isIncludeDeprecated));
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		bool flag2 = false;
		if (termCollection == null || termCollection.Count == 0)
		{
			if (!flag && isAddTerms)
			{
				if (session.DefaultKeywordsTermStore != null)
				{
					MatchReturnObject matchReturnObject = new MatchReturnObject();
					matchReturnObject.DefaultLabel = name;
					matchReturnObject.Id = "22222222-2222-2222-2222-222222222222";
					matchReturnObject.IsAmbiguous = false;
					matches.Add(matchReturnObject);
					flag2 = true;
				}
				else
				{
					MatchReturnObject matchReturnObject2 = new MatchReturnObject();
					matchReturnObject2.DefaultLabel = name;
					matchReturnObject2.Id = Guid.Empty.ToString();
					matchReturnObject2.IsAmbiguous = false;
					matches.Add(matchReturnObject2);
					flag2 = true;
				}
			}
			else if (isIncludeTermSetName && !flag)
			{
				TermSetCollection termSets = session.GetTermSets(name, lcid);
				if (termSets != null && termSets.Count != 0)
				{
					MatchReturnObject matchReturnObject3 = new MatchReturnObject();
					matchReturnObject3.DefaultLabel = termSets[0].Name;
					matchReturnObject3.Id = BuildTermSetPath(termSets[0], '|');
					matchReturnObject3.IsAmbiguous = false;
					matches.Add(matchReturnObject3);
					flag2 = true;
				}
				else
				{
					MatchReturnObject matchReturnObject4 = new MatchReturnObject();
					matchReturnObject4.DefaultLabel = name;
					matchReturnObject4.Id = Guid.Empty.ToString();
					matchReturnObject4.IsAmbiguous = false;
					matches.Add(matchReturnObject4);
					flag2 = true;
				}
			}
			else
			{
				MatchReturnObject matchReturnObject5 = new MatchReturnObject();
				matchReturnObject5.DefaultLabel = name;
				matchReturnObject5.Id = Guid.Empty.ToString();
				matchReturnObject5.IsAmbiguous = false;
				matches.Add(matchReturnObject5);
				flag2 = true;
			}
		}
		else if (termCollection.Count == 1)
		{
			MatchReturnObject matchReturnObject6 = new MatchReturnObject();
			matchReturnObject6.DefaultLabel = name;
			if (isIncludePathData)
			{
				matchReturnObject6.Id = BuildTermPath(termCollection[0], '|');
			}
			else
			{
				matchReturnObject6.Id = termCollection[0].Id.ToString();
			}
			matchReturnObject6.IsAmbiguous = false;
			matches.Add(matchReturnObject6);
			flag2 = true;
		}
		if (!flag && !flag2)
		{
			ResolveAmbiguousTerm(lcid, name, termCollection, isAddTerms, isSpanTermSets, isIncludePathData, matches, session);
		}
	}

	private static void ResolveAmbiguousTerm(int lcid, string name, TermCollection taxTerms, bool isAddTerms, bool isSpanTermSets, bool isIncludePathData, List<MatchReturnObject> matches, TaxonomySession session)
	{
		bool flag = false;
		List<DisambiguationInstanceReturnObject> list = new List<DisambiguationInstanceReturnObject>();
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		SortedDictionary<string, DisambiguationInstanceReturnObject> sortedDictionary = new SortedDictionary<string, DisambiguationInstanceReturnObject>();
		foreach (Term taxTerm in taxTerms)
		{
			if (dictionary.ContainsKey(taxTerm.Id))
			{
				continue;
			}
			dictionary.Add(taxTerm.Id, value: true);
			DisambiguationInstanceReturnObject disambiguationInstanceReturnObject = new DisambiguationInstanceReturnObject();
			if (isIncludePathData)
			{
				disambiguationInstanceReturnObject.Id = BuildTermPath(taxTerm, '|');
			}
			else
			{
				disambiguationInstanceReturnObject.Id = taxTerm.Id.ToString();
			}
			disambiguationInstanceReturnObject.DefaultLabel = taxTerm.Name;
			disambiguationInstanceReturnObject.Description = taxTerm.GetDescription();
			if (taxTerm.TermStore.Languages.Contains(lcid))
			{
				string text = string.Empty;
				bool flag2 = true;
				foreach (Label allLabel in taxTerm.GetAllLabels(lcid))
				{
					if (!allLabel.IsDefaultForLanguage)
					{
						if (flag2)
						{
							flag2 = false;
						}
						else
						{
							text += " ;";
						}
						text += allLabel.Value;
					}
				}
				disambiguationInstanceReturnObject.Synonyms = text;
			}
			if (session.DefaultKeywordsTermStore != null && taxTerm.TermSet == session.DefaultKeywordsTermStore.KeywordsTermSet)
			{
				flag = true;
			}
			int length = disambiguationInstanceReturnObject.DefaultLabel.Length;
			List<string> list2 = new List<string>();
			string formattedPath = GetFormattedPath(taxTerm, lcid, isSpanTermSets, length);
			list2.Add(formattedPath);
			foreach (Term reusedTerm in taxTerm.ReusedTerms)
			{
				formattedPath = GetFormattedPath(reusedTerm, lcid, isSpanTermSets, length);
				list2.Add(formattedPath);
			}
			list2.Sort();
			disambiguationInstanceReturnObject.ApplyTermsetAndPaths(list2);
			sortedDictionary.Add(list2[0] + ';' + disambiguationInstanceReturnObject.DefaultLabel + disambiguationInstanceReturnObject.Id, disambiguationInstanceReturnObject);
		}
		foreach (DisambiguationInstanceReturnObject value in sortedDictionary.Values)
		{
			list.Add(value);
		}
		if (!flag && isAddTerms && session.DefaultKeywordsTermStore != null)
		{
			DisambiguationInstanceReturnObject disambiguationInstanceReturnObject2 = new DisambiguationInstanceReturnObject();
			disambiguationInstanceReturnObject2.DefaultLabel = name;
			disambiguationInstanceReturnObject2.Id = "22222222-2222-2222-2222-222222222222";
			disambiguationInstanceReturnObject2.ApplyTermsetAndPaths(new List<string>(new string[1] { Resources.GetString("DisambiguationNoneOfAbove") }));
			disambiguationInstanceReturnObject2.Synonyms = "";
			disambiguationInstanceReturnObject2.Description = "";
			list.Add(disambiguationInstanceReturnObject2);
		}
		MatchReturnObject matchReturnObject = new MatchReturnObject();
		matchReturnObject.IsAmbiguous = true;
		matchReturnObject.DefaultLabel = name;
		matchReturnObject.ApplyDisambiguationData(list);
		matches.Add(matchReturnObject);
	}

	private static string GetFormattedPath(Term term, int lcid, bool isSpanTermSets, int disambiguationTermLength)
	{
		string path = term.GetPath(lcid);
		checked
		{
			string text = path.Substring(0, path.Length - disambiguationTermLength);
			if (text.EndsWith(';'.ToString(), StringComparison.Ordinal))
			{
				text = text.Substring(0, text.Length - 1);
			}
			text = text.Replace(';', ':');
			if (isSpanTermSets)
			{
				string effectiveName = term.TermSet.GetEffectiveName(lcid);
				text = (string.IsNullOrEmpty(text) ? effectiveName : (effectiveName + ':' + text));
			}
			return text;
		}
	}

	private static void ResolveTermSetDependant(List<TermSet> termSets, Term anchorTerm, int lcid, string name, bool isAddTerms, bool isIncludePathData, List<MatchReturnObject> matches, TaxonomySession session)
	{
		TermCollection termCollection = null;
		try
		{
			if (termSets != null)
			{
				foreach (TermSet termSet in termSets)
				{
					int num = lcid;
					if (!termSet.TermStore.Languages.Contains(num))
					{
						num = termSet.TermStore.DefaultLanguage;
					}
					if (termCollection == null)
					{
						termCollection = termSet.GetTerms(name, num, defaultLabelOnly: false, StringMatchOption.ExactMatch, 1000, trimUnavailable: true);
					}
					else
					{
						termCollection.InternalCollection.AddRange(termSet.GetTerms(name, num, defaultLabelOnly: false, StringMatchOption.ExactMatch, 1000, trimUnavailable: true));
					}
				}
				if (termCollection != null && termCollection.Count != 0 && anchorTerm != null)
				{
					termCollection = TrimTermsFromAnchor(termCollection, anchorTerm);
				}
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1702047854u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Argument exception occured while resolving, returning invalid term.");
		}
		if (termCollection == null || termCollection.Count == 0)
		{
			string id = TaxonomyField.INVALID_GUID.ToString();
			if (isAddTerms && termSets.Count == 1)
			{
				id = "22222222-2222-2222-2222-222222222222";
			}
			MatchReturnObject matchReturnObject = new MatchReturnObject();
			matchReturnObject.DefaultLabel = name;
			matchReturnObject.Id = id;
			matchReturnObject.IsAmbiguous = false;
			matches.Add(matchReturnObject);
		}
		else if (termCollection.Count == 1)
		{
			MatchReturnObject matchReturnObject2 = new MatchReturnObject();
			matchReturnObject2.DefaultLabel = name;
			matchReturnObject2.Id = termCollection[0].Id.ToString();
			matchReturnObject2.IsAmbiguous = false;
			matches.Add(matchReturnObject2);
		}
		else
		{
			ResolveAmbiguousTerm(lcid, name, termCollection, isAddTerms, isSpanTermSets: false, isIncludePathData, matches, session);
		}
	}

	private static void ResolveTerm(TaxonomySession session, TermStore termStore, int lcid, string text, List<TermSet> termSets, Term anchorTerm, bool isSpanTermSets, bool isSpanTermStores, bool isIncludeUnavailable, bool isIncludeDeprecated, bool isAddTerms, bool isIncludeTermSetName, bool isIncludePathData, List<MatchReturnObject> matches)
	{
		string[] array = text.Split(TaxonomyField.TaxonomyGuidLabelDelimiter);
		if (array.Length >= 2)
		{
			string name = array[0];
			Guid guid = new Guid(array[checked(array.Length - 1)]);
			if (guid != Guid.Empty && guid != new Guid("11111111-1111-1111-1111-111111111111"))
			{
				ResolveTermWithId(guid, termStore, session, name, array, termSets, anchorTerm, isAddTerms, isSpanTermSets, isSpanTermStores, isIncludeUnavailable, matches);
			}
			else if (isSpanTermSets)
			{
				ResolveTermSetIndependant(session, termStore, lcid, name, isSpanTermSets, isSpanTermStores, isIncludeUnavailable, isIncludeDeprecated, isAddTerms, isIncludeTermSetName, isIncludePathData, matches);
			}
			else
			{
				ResolveTermSetDependant(termSets, anchorTerm, lcid, name, isAddTerms, isIncludePathData, matches, session);
			}
		}
	}

	private static TermCollection TrimTermsFromAnchor(TermCollection taxTerms, Term anchorTerm)
	{
		Collection<Term> collection = new Collection<Term>();
		if (anchorTerm != null && taxTerms != null)
		{
			foreach (Term taxTerm in taxTerms)
			{
				if (taxTerm.GetIsDescendantOf(anchorTerm))
				{
					collection.Add(taxTerm);
				}
			}
		}
		return new TermCollection(collection);
	}

	private static void GetSuggestionsFromTermStore(List<SuggestionReturnObject> suggestions, Dictionary<Guid, bool> foundItems, TermStore termStore, string start, int lcid, Guid termSetId, Guid anchorId, bool isSynonym, bool isSpanTermSets, bool isIncludeUnavailable, bool isIncludeDeprecated, bool isAddTerms, bool isIncludePathData, bool excludeKeyword, bool isDefaultKeywordsTermStore, Guid excludedTermset, out bool foundKeywordTerm)
	{
		lcid = TaxonomyField.GetEffectiveLcid(lcid, termStore);
		foundKeywordTerm = false;
		string text = string.Empty;
		int resultCollectionSize = checked(20 + foundItems.Count);
		int searchResultSize = 20;
		if (!isIncludeUnavailable || !isIncludeDeprecated || excludeKeyword)
		{
			searchResultSize = 40;
		}
		TermSet termSet = null;
		if (isSpanTermSets)
		{
			text = termStore.SearchTermsByLabelAsXml(start, lcid, !isSynonym, isIncludePathData, StringMatchOption.StartsWith, searchResultSize);
		}
		else
		{
			termSet = termStore.GetTermSet(termSetId);
			if (termSet != null)
			{
				try
				{
					if (anchorId != Guid.Empty)
					{
						Term term = termSet.GetTerm(anchorId);
						text = term.SearchTermsByLabelAsXml(start, lcid, !isSynonym, isIncludePathData, StringMatchOption.StartsWith, searchResultSize, termStore.DefaultLanguage);
					}
					else
					{
						text = termSet.SearchTermsByLabelAsXml(start, lcid, !isSynonym, isIncludePathData, StringMatchOption.StartsWith, searchResultSize, termStore.DefaultLanguage);
					}
				}
				catch (ArgumentException)
				{
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			GetSuggestionsFromXml(termStore, suggestions, foundItems, out foundKeywordTerm, text, lcid, start, isSpanTermSets, termSet, isIncludePathData, isSynonym, !isIncludeUnavailable, !isIncludeDeprecated, excludeKeyword, isDefaultKeywordsTermStore, isAddTerms, excludedTermset, resultCollectionSize);
		}
	}

	[WebMethod]
	public string GetNextFilteringHierarchy(Guid listId, Guid fieldId, Guid termId, Guid currentFilteredId, bool isIncludeDescendants)
	{
		SPWeb web = SPContext.Current.Web;
		SPList val = web.Lists[listId];
		TaxonomyField taxonomyField = val.Fields[fieldId] as TaxonomyField;
		return taxonomyField.GetFilteringHtml(termId, currentFilteredId, isIncludeDescendants);
	}

	[WebMethod]
	public string GetRestOfFilteringHierarchy(Guid listId, Guid fieldId, Guid termId, Guid currentFilteredId, bool isIncludeDescendants)
	{
		SPWeb web = SPContext.Current.Web;
		SPList val = web.Lists[listId];
		TaxonomyField taxonomyField = val.Fields[fieldId] as TaxonomyField;
		return taxonomyField.GetNextPageFilteringHtml(termId, currentFilteredId, isIncludeDescendants);
	}

	private static bool GetSuggestionsFromStore(TaxonomySession session, TermStoreCollection termStores, int lcid, string start, Guid anchorId, bool isSynonym, bool isSpanTermSets, bool isIncludeUnavailable, bool isIncludeDeprecated, bool isAddTerms, bool isIncludePathData, bool excludeKeyword, Dictionary<Guid, bool> foundItems, List<Guid> tsGuidList, bool foundMatchingKeyword, Guid excludedTermset, List<SuggestionGroupReturnObject> groups)
	{
		List<SuggestionReturnObject> list = new List<SuggestionReturnObject>();
		foreach (TermStore termStore in termStores)
		{
			foreach (Guid tsGuid in tsGuidList)
			{
				bool foundKeywordTerm = false;
				GetSuggestionsFromTermStore(list, foundItems, termStore, start, lcid, tsGuid, anchorId, isSynonym, isSpanTermSets, isIncludeUnavailable, isIncludeDeprecated, isAddTerms, isIncludePathData, excludeKeyword, termStore == session.DefaultKeywordsTermStore, excludedTermset, out foundKeywordTerm);
				foundMatchingKeyword = foundMatchingKeyword || foundKeywordTerm;
			}
		}
		if (list.Count > 0)
		{
			list.Sort();
			if (list.Count > 20)
			{
				list.RemoveRange(20, checked(list.Count - 20));
			}
			SuggestionGroupReturnObject suggestionGroupReturnObject = new SuggestionGroupReturnObject();
			suggestionGroupReturnObject.Header = Resources.GetString("SuggestionsHeader");
			suggestionGroupReturnObject.ApplySuggestions(list);
			groups.Add(suggestionGroupReturnObject);
		}
		return foundMatchingKeyword;
	}

	[WebMethod]
	public SuggestionsReturnObject GetSuggestions(string start, int lcid, string sspList, string termSetList, Guid anchorId, bool isSpanTermStores, bool isSpanTermSets, bool isIncludeUnavailable, bool isIncludeDeprecated, bool isAddTerms, bool isIncludePathData, bool excludeKeyword, Guid excludedTermset)
	{
		if (!string.IsNullOrEmpty(start))
		{
			start = start.Trim('"');
		}
		return GetSuggestionsInternal(start, lcid, sspList, termSetList, anchorId, isSpanTermStores, isSpanTermSets, isIncludeUnavailable, isIncludeDeprecated, isAddTerms, isIncludePathData, excludeKeyword, excludedTermset);
	}

	internal static SuggestionsReturnObject GetSuggestionsInternal(string start, int lcid, string sspList, string termSetList, Guid anchorId, bool isSpanTermStores, bool isSpanTermSets, bool isIncludeUnavailable, bool isIncludeDeprecated, bool isAddTerms, bool isIncludePathData, bool excludeKeyword, Guid excludedTermset)
	{
		start = TaxonomyItem.NormalizeName(start);
		SetThreadLcid(lcid);
		List<SuggestionGroupReturnObject> list = new List<SuggestionGroupReturnObject>();
		Dictionary<Guid, bool> foundItems = new Dictionary<Guid, bool>();
		bool foundMatchingKeyword = false;
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site, updateCache: false);
		checked
		{
			TermStoreCollection termStoreCollection;
			if (isSpanTermStores)
			{
				termStoreCollection = taxonomySession.TermStores;
			}
			else
			{
				Collection<TermStore> collection = new Collection<TermStore>();
				string[] array = sspList.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					try
					{
						Guid guid = new Guid(array[i]);
						if (guid != Guid.Empty)
						{
							collection.Add(taxonomySession.TermStores[guid]);
						}
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(1651716150u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "GetSuggestion contain malformed term store id.");
					}
					catch (ArgumentOutOfRangeException)
					{
						ULS.SendTraceTag(1651716151u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "GetSuggestion session does not contain the term store id.");
					}
				}
				termStoreCollection = new TermStoreCollection(collection);
			}
			string[] array2 = termSetList.Split(';');
			List<Guid> list2 = new List<Guid>();
			for (int j = 0; j < array2.Length; j++)
			{
				try
				{
					Guid guid2 = new Guid(array2[j].Trim());
					if (guid2 == SharedTermStore.HashTagsTermSetId)
					{
						termStoreCollection.InternalCollection.Add(taxonomySession.DefaultKeywordsTermStore);
					}
					list2.Add(guid2);
				}
				catch (FormatException)
				{
				}
			}
			foundMatchingKeyword = GetSuggestionsFromStore(taxonomySession, termStoreCollection, lcid, start, anchorId, isSynonym: true, isSpanTermSets, isIncludeUnavailable, isIncludeDeprecated, isAddTerms, isIncludePathData, excludeKeyword, foundItems, list2, foundMatchingKeyword, excludedTermset, list);
			if (isAddTerms && (isSpanTermSets || list2.Count == 1) && list.Count > 0 && taxonomySession.DefaultKeywordsTermStore != null)
			{
				List<SuggestionReturnObject> list3 = new List<SuggestionReturnObject>();
				SuggestionReturnObject suggestionReturnObject = new SuggestionReturnObject();
				suggestionReturnObject.DefaultLabel = start;
				suggestionReturnObject.Lcid = lcid;
				suggestionReturnObject.IsSynonym = false;
				suggestionReturnObject.Starts.Add(string.Empty);
				suggestionReturnObject.Completions.Add(Resources.GetString("CreateNewKeyword"));
				suggestionReturnObject.Id = "22222222-2222-2222-2222-222222222222";
				suggestionReturnObject.ApplyPaths(new List<string>());
				suggestionReturnObject.Description = Resources.GetString("CreateNewKeywordDescription");
				suggestionReturnObject.Synonyms = string.Empty;
				list3.Add(suggestionReturnObject);
				SuggestionGroupReturnObject suggestionGroupReturnObject = new SuggestionGroupReturnObject();
				suggestionGroupReturnObject.Header = Resources.GetString("DisambiguationNoneOfAbove");
				suggestionGroupReturnObject.ApplySuggestions(list3);
				suggestionGroupReturnObject.IsNewKeyword = true;
				list.Add(suggestionGroupReturnObject);
			}
			SuggestionsReturnObject suggestionsReturnObject = new SuggestionsReturnObject();
			suggestionsReturnObject.ApplyGroups(list);
			return suggestionsReturnObject;
		}
	}

	[WebMethod]
	public string ValidateTerms(string termData, string sspId, string termSetId, string anchorId, bool isSpanTermStores, int lcid)
	{
		termData = TaxonomyItem.NormalizeName(termData);
		SetThreadLcid(lcid);
		if (string.IsNullOrEmpty(sspId))
		{
			ULS.SendTraceTag(1630681451u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "sspId is invalid for tagging control bound to mutliple term sets.");
			return string.Empty;
		}
		if (string.IsNullOrEmpty(termSetId))
		{
			ULS.SendTraceTag(1650668389u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Term set Id is invalid for tagging control bound to mutliple term sets.");
			return string.Empty;
		}
		if (string.IsNullOrEmpty(anchorId))
		{
			ULS.SendTraceTag(1650668390u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Anchor term Id is invalid for tagging control bound to mutliple term sets.");
			return string.Empty;
		}
		if (!sspId.Contains(";") || isSpanTermStores)
		{
			return ValidateTermsHelper(termData, sspId, new Guid(termSetId), new Guid(anchorId), isSpanTermStores);
		}
		char[] separator = new char[1] { ';' };
		string[] array = sspId.Split(separator);
		string[] array2 = termSetId.Split(separator);
		string[] array3 = anchorId.Split(separator);
		if (array.Length != array2.Length)
		{
			ULS.SendTraceTag(1630681452u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Term set or anchor term list is malformed for tagging control bound to mutliple term sets.");
			return string.Empty;
		}
		List<string> list = new List<string>();
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					Guid anchorId2 = Guid.Empty;
					if (array3.Length > i)
					{
						anchorId2 = new Guid(array3[i]);
					}
					string text = ValidateTermsHelper(termData, array[i], new Guid(array2[i]), anchorId2, isSpanTermStores: false);
					string[] array4 = text.Split('|');
					if (list.Count <= 0)
					{
						list.Add(array4[i]);
					}
					else if (list[i] == Guid.Empty.ToString() && array4[i] != list[i])
					{
						list[i] = array4[i];
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1651980152u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The {0} ssp/termset/anchor ID for tagging control bound to mutliple term sets.", i);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < list.Count; j++)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append('|');
				}
				stringBuilder.Append(list[j]);
			}
			return stringBuilder.ToString();
		}
	}

	private static string ValidateTermsHelper(string termData, string sspId, Guid termSetId, Guid anchorId, bool isSpanTermStores)
	{
		if (!string.IsNullOrEmpty(termData))
		{
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
			TermSet termSet = null;
			bool termSetValid = true;
			Term term = null;
			TermStore termStore = null;
			if (!isSpanTermStores)
			{
				try
				{
					termStore = taxonomySession.TermStores[new Guid(sspId)];
					termSet = termStore.GetTermSet(termSetId);
					if (termSet == null || (!termSet.IsAvailableForTagging && !IsSpecialCaseForNavigationTermSet(termSet)))
					{
						termSetValid = false;
					}
					else if (anchorId != Guid.Empty)
					{
						term = termSet.GetTerm(anchorId);
						if (term == null)
						{
							termSetValid = false;
						}
					}
				}
				catch (ArgumentException)
				{
					termSetValid = false;
				}
			}
			List<string> list = SplitTermData(termData);
			Guid[] array = new Guid[list.Count];
			List<Guid> list2 = new List<Guid>();
			string[] array2 = new string[list.Count];
			int num = 0;
			Guid guid = new Guid("11111111-1111-1111-1111-111111111111");
			Guid guid2 = new Guid("22222222-2222-2222-2222-222222222222");
			foreach (string item in list)
			{
				try
				{
					string[] array3 = item.Split(TaxonomyField.TaxonomyGuidLabelDelimiter);
					if (array3.Length == 2)
					{
						array2[num] = array3[0];
						Guid guid3 = new Guid(array3[1]);
						array[num] = guid3;
						if (guid3 != guid && guid3 != Guid.Empty && guid3 != guid2)
						{
							list2.Add(guid3);
						}
					}
					else
					{
						array2[num] = string.Empty;
						ref Guid reference = ref array[num];
						reference = Guid.Empty;
						ULS.SendTraceTag(845511022u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Poorly formatted data was sent to ValidateTerms web service");
					}
				}
				catch (FormatException)
				{
					ref Guid reference2 = ref array[num];
					reference2 = Guid.Empty;
				}
				num = checked(num + 1);
			}
			TermCollection validatedTerms;
			if (isSpanTermStores)
			{
				if (taxonomySession.OfflineTermStoreNames.Count > 0)
				{
					return termData;
				}
				validatedTerms = taxonomySession.GetTerms(list2.ToArray());
			}
			else if (termSet != null)
			{
				Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
				dictionary[termSet.Id] = list2;
				List<TermCollection> terms = termStore.GetTerms(dictionary);
				validatedTerms = ((terms.Count != 1) ? new TermCollection(new Collection<Term>()) : terms[0]);
			}
			else if (termSetId == Guid.Empty && termStore != null && anchorId == Guid.Empty)
			{
				validatedTerms = termStore.GetTerms(list2.ToArray());
				termSetValid = true;
			}
			else
			{
				validatedTerms = new TermCollection(new Collection<Term>());
			}
			return GetValidatedString(taxonomySession, isSpanTermStores, list, validatedTerms, array, termSetValid, term, array2, guid, guid2);
		}
		return string.Empty;
	}

	private static bool IsSpecialCaseForNavigationTermSet(TermSet termSet)
	{
		if (termSet.CustomProperties.TryGetValue("_Sys_Nav_IsNavigationTermSet", out var value) && bool.TryParse(value, out var result))
		{
			return result;
		}
		return false;
	}

	private static string GetValidatedString(TaxonomySession session, bool isSpanTermStores, List<string> terms, TermCollection validatedTerms, Guid[] termGuids, bool termSetValid, Term anchorTerm, string[] labels, Guid unvalidatedGuid, Guid newTermGuid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<Guid> list = new List<Guid>();
		for (int i = 0; i < terms.Count; i = checked(i + 1))
		{
			try
			{
				Term term = validatedTerms[termGuids[i]];
				if (!list.Contains(term.Id))
				{
					list.Add(term.Id);
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(term.Name);
					stringBuilder.Append('|');
					if (term.IsAvailableForTagging && !term.IsDeprecated && termSetValid && (anchorTerm == null || term.GetIsDescendantOf(anchorTerm)))
					{
						stringBuilder.Append(term.Id.ToString());
					}
					else
					{
						stringBuilder.Append(Guid.Empty.ToString());
					}
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(labels[i]);
				stringBuilder.Append('|');
				if (termGuids[i] == unvalidatedGuid && isSpanTermStores)
				{
					if (session.DefaultKeywordsTermStore != null)
					{
						stringBuilder.Append("11111111-1111-1111-1111-111111111111");
					}
					else
					{
						stringBuilder.Append(TaxonomyField.INVALID_GUID);
					}
				}
				else if (termGuids[i] == newTermGuid)
				{
					stringBuilder.Append("22222222-2222-2222-2222-222222222222");
				}
				else
				{
					stringBuilder.Append(TaxonomyField.INVALID_GUID);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static List<string> SplitTermData(string termData)
	{
		List<string> list = new List<string>();
		checked
		{
			while (!string.IsNullOrEmpty(termData))
			{
				int num = termData.IndexOf(TaxonomyField.TaxonomyGuidLabelDelimiter);
				if (num != -1)
				{
					string text = termData.Substring(0, num);
					int num2 = text.LastIndexOf(';');
					if (num2 != -1)
					{
						text = text.Substring(num2 + 1);
					}
					termData = termData.Substring(num + 1);
					int num3 = termData.IndexOf(';');
					string text2;
					if (num3 != -1)
					{
						text2 = termData.Substring(0, num3);
						termData = termData.Substring(num3 + 1);
					}
					else
					{
						text2 = termData;
						termData = string.Empty;
					}
					list.Add(text + "|" + text2);
					continue;
				}
				ULS.SendTraceTag(1718969143u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Malformed data passed in to SplitTermData. Data was {0}.", termData);
				break;
			}
			return list;
		}
	}

	[WebMethod]
	public TSMTReturnObject FindTermSet(string searchTerms, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (string.IsNullOrEmpty(searchTerms))
		{
			tSMTReturnObject.Error = Resources.GetString("FindingEmptyStrings");
			return tSMTReturnObject;
		}
		SPSite val = SPContext.Current.Site;
		if (val != null)
		{
			string[] array = searchTerms.Split(';');
			List<string> list = new List<string>();
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				string text = array[i].Trim();
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
			if (list.Count == 0)
			{
				tSMTReturnObject.Error = Resources.GetString("FindingEmptyStrings");
				return tSMTReturnObject;
			}
			array = list.ToArray();
			TermSetCollection termSetCollection = null;
			string text2 = string.Empty;
			TaxonomySession taxonomySession = new TaxonomySession(val);
			List<TermStoreGenericObject> list2 = new List<TermStoreGenericObject>();
			try
			{
				termSetCollection = taxonomySession.GetTermSets(array);
			}
			catch (ArgumentException)
			{
				text2 = Resources.GetFormattedString("ErrorInvalidName", searchTerms);
			}
			if (string.IsNullOrEmpty(text2) && termSetCollection != null && array.Length == 1)
			{
				TermSetCollection termSets = taxonomySession.GetTermSets(array[0], lcid);
				foreach (TermSet item in termSets)
				{
					termSetCollection.Insert(item);
				}
			}
			if (string.IsNullOrEmpty(text2) && termSetCollection != null && termSetCollection.Count != 0)
			{
				Dictionary<TermStore, Dictionary<Group, List<TermSet>>> dictionary = new Dictionary<TermStore, Dictionary<Group, List<TermSet>>>();
				foreach (TermSet item2 in termSetCollection)
				{
					if (item2 != item2.TermStore.KeywordsTermSet)
					{
						if (!dictionary.ContainsKey(item2.TermStore))
						{
							dictionary.Add(item2.TermStore, new Dictionary<Group, List<TermSet>>());
							dictionary[item2.TermStore].Add(item2.Group, new List<TermSet>());
						}
						else if (!dictionary[item2.TermStore].ContainsKey(item2.Group))
						{
							dictionary[item2.TermStore].Add(item2.Group, new List<TermSet>());
						}
						dictionary[item2.TermStore][item2.Group].Add(item2);
					}
				}
				foreach (TermStore key in dictionary.Keys)
				{
					list2.Add(new TermStoreGenericObject(key));
					foreach (Group key2 in dictionary[key].Keys)
					{
						list2.Add(new TermStoreGenericObject(key2));
						foreach (TermSet item3 in dictionary[key][key2])
						{
							list2.Add(new TermStoreGenericObject(item3));
						}
					}
				}
			}
			if (list2.Count == 0)
			{
				text2 = Resources.GetFormattedString("NoMatchesFound", searchTerms);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				tSMTReturnObject.Error = text2;
			}
			tSMTReturnObject.Content = list2;
		}
		return tSMTReturnObject;
	}

	private void InitializeComponent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[WebMethod]
	public TSMTReturnObject CheckPermission(Guid sspId, Guid webId, Guid listId)
	{
		ULS.SendTraceTag(830040624u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Check root permission and get taxonomy root.");
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			TermStoreGenericObject termStoreGenericObject = new TermStoreGenericObject();
			if (sspId == Guid.Empty)
			{
				tSMTReturnObject.Content = termStoreGenericObject;
				return tSMTReturnObject;
			}
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
			termStoreGenericObject.Nm = termStore.Name;
			termStoreGenericObject.Dw = 0;
			if (termStore.DoesUserHavePermissions(TaxonomyRights.AddManageTermStorePermissions))
			{
				termStoreGenericObject.Dw = 32;
			}
			if (termStore.DoesUserHavePermissions(TaxonomyRights.TermStoreAdministrator))
			{
				termStoreGenericObject.Dw |= 256;
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TaxonomyTermStoreImprovedPeoplePicker))
			{
				if (termStore.DoesUserHavePermissions(TaxonomyRights.AddManageTermStorePermissions) || termStore.DoesUserHavePermissions(TaxonomyRights.TermStoreAdministrator))
				{
					termStoreGenericObject.Gm = TermStoreManager15.CreateEntitiesXml(termStore.TermStoreAdministrators);
				}
				else
				{
					termStoreGenericObject.Gm = string.Empty;
				}
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (termStore.DoesUserHavePermissions(TaxonomyRights.AddManageTermStorePermissions) || termStore.DoesUserHavePermissions(TaxonomyRights.TermStoreAdministrator))
				{
					SPAcl<TaxonomyRights> termStoreAdministrators = termStore.TermStoreAdministrators;
					foreach (SPAce<TaxonomyRights> item in termStoreAdministrators)
					{
						stringBuilder.Append(TermStoreManager.GetValidPeoplePickerValue(item.PrincipalName, item.DisplayName));
						stringBuilder.Append("; ");
					}
				}
				termStoreGenericObject.Gm = stringBuilder.ToString();
			}
			PopulateLanguages(termStoreGenericObject, termStore);
			tSMTReturnObject.Content = termStoreGenericObject;
			ULS.SendTraceTag(2476107u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, termStore.HashTagsTermSet.Id.ToString());
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	private static void PopulateLanguages(TermStoreGenericObject root, TermStore termStore)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		Collection<int> termStoreLcids = termStore.Languages;
		StringBuilder sb = new StringBuilder();
		StringBuilder systemLanguageBuildler = new StringBuilder();
		StringBuilder olaBuilder = new StringBuilder();
		StringBuilder oslBuilder = new StringBuilder();
		Guid siteID = SPContext.Current.Site.ID;
		List<int> foundLanguages = new List<int>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected O, but got Unknown
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				if (val != null)
				{
					SPWeb rootWeb = val.RootWeb;
					try
					{
						SPLanguageCollection installedLanguages = rootWeb.RegionalSettings.InstalledLanguages;
						List<int> list = new List<int>();
						foreach (SPLanguage item in (SPBaseCollection)installedLanguages)
						{
							SPLanguage val2 = item;
							list.Add(val2.LCID);
							bool flag = false;
							foreach (int item2 in termStoreLcids)
							{
								if (val2.LCID == item2)
								{
									PopulateLanguage(sb, item2, val2.DisplayName);
									flag = true;
									if (item2 == termStore.DefaultLanguage)
									{
										root.Dl = item2.ToString(CultureInfo.CurrentCulture.NumberFormat);
										root.Di = item2.ToString(CultureInfo.CurrentCulture.NumberFormat);
									}
									foundLanguages.Add(val2.LCID);
									break;
								}
							}
							if (!flag)
							{
								PopulateLanguage(systemLanguageBuildler, val2.LCID, val2.DisplayName);
							}
						}
						SPLocaleCollection locales = rootWeb.RegionalSettings.Locales;
						foreach (SPLocale item3 in (SPBaseCollection)locales)
						{
							SPLocale val3 = item3;
							bool flag2 = false;
							foreach (int item4 in termStoreLcids)
							{
								if (val3.LCID == item4 && !foundLanguages.Contains(item4))
								{
									PopulateLanguage(olaBuilder, item4, val3.DisplayName);
									flag2 = true;
									if (item4 == termStore.DefaultLanguage)
									{
										root.Dl = item4.ToString(CultureInfo.CurrentCulture.NumberFormat);
										root.Di = item4.ToString(CultureInfo.CurrentCulture.NumberFormat);
									}
									foundLanguages.Add(item4);
									break;
								}
							}
							if (!flag2 && !list.Contains(val3.LCID))
							{
								PopulateLanguage(oslBuilder, val3.LCID, val3.DisplayName);
							}
						}
						root.Rl = rootWeb.RegionalSettings.IsRightToLeft;
						return;
					}
					finally
					{
						((IDisposable)rootWeb)?.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		foreach (int item5 in termStoreLcids)
		{
			if (!foundLanguages.Contains(item5))
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(item5);
				PopulateLanguage(sb, item5, cultureInfo.DisplayName);
			}
		}
		root.La = sb.ToString();
		root.Sh = systemLanguageBuildler.ToString();
		root.OLa = olaBuilder.ToString();
		root.OWL = oslBuilder.ToString();
	}

	private static void PopulateLanguage(StringBuilder sb, int lcid, string displayName)
	{
		sb.Append(lcid);
		sb.Append(';');
		sb.Append(displayName);
		sb.Append('|');
	}

	[WebMethod]
	public TSMTReturnObject GetGroups(Guid sspId, Guid webId, Guid listId, bool includeSystemGroup, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
			GroupCollection trimmedGroups = termStore.TrimmedGroups;
			List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
			Group obj = null;
			List<Group> list2 = new List<Group>();
			List<Group> list3 = new List<Group>();
			if (trimmedGroups != null)
			{
				foreach (Group item in trimmedGroups)
				{
					if (item.IsSystemGroup)
					{
						obj = item;
					}
					else if (item.IsReadOnlySiteCollectionGroup)
					{
						list3.Add(item);
					}
					else if (item.IsSiteCollectionGroup)
					{
						list2.Add(item);
					}
					else
					{
						list.Add(new TermStoreGenericObject(item));
					}
				}
				if (includeSystemGroup && obj != null)
				{
					list.Add(new TermStoreGenericObject(obj));
				}
				if (list2.Count > 0)
				{
					foreach (Group item2 in list2)
					{
						list.Add(new TermStoreGenericObject(item2));
					}
				}
				if (list3.Count > 0)
				{
					foreach (Group item3 in list3)
					{
						list.Add(new TermStoreGenericObject(item3));
					}
				}
			}
			tSMTReturnObject.Content = list;
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject GetTermSets(Guid sspId, Guid guid, bool includeNoneTaggableTermset, Guid webId, Guid listId, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
			termStore.WorkingLanguage = lcid;
			Group obj = termStore.GetGroup(guid);
			TermStoreManager.IfNullRaiseStoreChangeExp(obj);
			TermSetCollection termSets = obj.TermSets;
			List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
			if (termSets != null)
			{
				foreach (TermSet item in termSets)
				{
					if (includeNoneTaggableTermset || item.IsAvailableForTagging)
					{
						list.Add(new TermStoreGenericObject(item));
					}
				}
			}
			tSMTReturnObject.Content = list;
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject GetChildTermsInTermSetWithPaging(Guid sspId, int lcid, Guid guid, bool includeDeprecated, int pageLimit, bool pagingForward, bool includeCurrentChild, Guid currentChildId, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (guid == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "guid");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				TermSet termSet = termStore.GetTermSet(guid);
				TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
				tSMTReturnObject.Content = GetTerms(termSet, pageLimit, includeCurrentChild, currentChildId, pagingForward, includeDeprecated);
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject PreloadTermSetsInRoot(Guid sspId, bool includeNoneTaggableTermset, Guid webId, Guid listId, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
			GroupCollection trimmedGroups = termStore.TrimmedGroups;
			List<TermStoreGenericParent> list = new List<TermStoreGenericParent>();
			if (trimmedGroups != null)
			{
				foreach (Group item in trimmedGroups)
				{
					if (item.TermSetsCount <= 0 || item.TermSetsCount >= 100000)
					{
						continue;
					}
					TermSetCollection termSets = item.TermSets;
					TermStoreGenericParent termStoreGenericParent = new TermStoreGenericParent();
					termStoreGenericParent.PId = item.Id.ToString();
					foreach (TermSet item2 in termSets)
					{
						if (includeNoneTaggableTermset || item2.IsAvailableForTagging)
						{
							termStoreGenericParent.Ch.Add(new TermStoreGenericObject(item2));
						}
					}
					list.Add(termStoreGenericParent);
				}
			}
			tSMTReturnObject.Content = list;
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject PreloadTermsInGroupWithPaging(Guid sspId, int lcid, Guid guid, bool includeDeprecated, bool includeNoneTaggableTermset, int pageLimit, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
			termStore.WorkingLanguage = lcid;
			Group obj = termStore.GetGroup(guid);
			TermStoreManager.IfNullRaiseStoreChangeExp(obj);
			List<TermStoreGenericParent> list = new List<TermStoreGenericParent>();
			TermSetCollection termSets = obj.TermSets;
			if (termSets != null)
			{
				foreach (TermSet item in termSets)
				{
					if (includeNoneTaggableTermset)
					{
						TermStoreGenericParent termStoreGenericParent = new TermStoreGenericParent();
						termStoreGenericParent.PId = item.Id.ToString();
						termStoreGenericParent.AddChildCollection(GetTerms(item, pageLimit, includeCurrentChild: true, Guid.Empty, pagingForward: true, includeDeprecated));
						list.Add(termStoreGenericParent);
					}
				}
			}
			tSMTReturnObject.Content = list;
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject PreloadTermsForTermSetWithPaging(Guid sspId, int lcid, Guid guid, bool includeDeprecated, bool includeNoneTaggableTermset, int pageLimit, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (guid == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "guid");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				TermSet termSet = termStore.GetTermSet(guid);
				TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
				List<TermStoreGenericParent> list = new List<TermStoreGenericParent>();
				TermCollection terms = termSet.Terms;
				if (terms != null)
				{
					foreach (Term item in terms)
					{
						if (includeNoneTaggableTermset)
						{
							TermStoreGenericParent termStoreGenericParent = new TermStoreGenericParent();
							termStoreGenericParent.PId = item.Id.ToString();
							termStoreGenericParent.AddChildCollection(GetTerms(item, pageLimit, includeCurrentChild: true, Guid.Empty, pagingForward: true, includeDeprecated));
							list.Add(termStoreGenericParent);
						}
					}
				}
				tSMTReturnObject.Content = list;
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject PreloadTermsForTermWithPaging(Guid sspId, int lcid, Guid guid, Guid termsetId, bool includeDeprecated, int pageLimit, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (guid == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "guid");
		}
		else if (termsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termsetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				Term term = termStore.GetTerm(termsetId, guid);
				TermStoreManager.IfNullRaiseStoreChangeExp(term);
				TermCollection terms = term.Terms;
				List<TermStoreGenericParent> list = new List<TermStoreGenericParent>();
				if (terms != null)
				{
					foreach (Term item in terms)
					{
						TermStoreGenericParent termStoreGenericParent = new TermStoreGenericParent();
						termStoreGenericParent.PId = item.Id.ToString();
						termStoreGenericParent.AddChildCollection(GetTerms(item, pageLimit, includeCurrentChild: true, Guid.Empty, pagingForward: true, includeDeprecated));
						list.Add(termStoreGenericParent);
					}
				}
				tSMTReturnObject.Content = list;
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject PickSsps(Guid webId, Guid listId, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
			foreach (TermStore termStore in session.TermStores)
			{
				list.Add(new TermStoreGenericObject(termStore));
			}
			tSMTReturnObject.Content = list;
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject PickTermSets(string sspIds, string termsetGuids, Guid webId, Guid listId, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (string.IsNullOrEmpty(sspIds))
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "sspIds");
		}
		else if (string.IsNullOrEmpty(termsetGuids))
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termsetGuids");
		}
		else
		{
			string[] array = sspIds.Split(';');
			string[] array2 = termsetGuids.Split(';');
			if (array.Length != array2.Length)
			{
				tSMTReturnObject.Error = Resources.GetFormattedString("TermSetIdInvalid", "termsetGuids");
				return tSMTReturnObject;
			}
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
				for (int i = 0; i < array2.Length; i = checked(i + 1))
				{
					TermStore termStore = TermStoreManager.GetTermStore(session, new Guid(array[i].Trim()));
					Guid guid = new Guid(array2[i].Trim());
					if (guid != Guid.Empty)
					{
						TermSet termSet = termStore.GetTermSet(guid);
						if (termSet == null)
						{
							throw new InvalidOperationException(Resources.GetFormattedString("TermSetIdInvalid", "termsetGuids"));
						}
						if (termSet.IsAvailableForTagging || IsSpecialCaseForNavigationTermSet(termSet))
						{
							list.Add(new TermStoreGenericObject(termSet, includeLanguages: true));
						}
					}
				}
				tSMTReturnObject.Content = list;
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject GetTermSetWAnchorTerm(Guid sspId, int lcid, Guid termSetId, Guid anchorId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (sspId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "sspId");
		}
		else if (termSetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termSetId");
		}
		else if (anchorId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "anchorId");
		}
		else
		{
			try
			{
				TaxonomySession session = new TaxonomySession(SPContext.Current.Site, updateCache: true);
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				TermSet termSet = termStore.GetTermSet(termSetId);
				TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
				List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
				if (termSet != null && termSet.IsAvailableForTagging)
				{
					list.Add(new TermStoreGenericObject(termSet));
					Term term = termSet.GetTerm(anchorId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					list.Add(new TermStoreGenericObject(term, isOrphane: false));
				}
				tSMTReturnObject.Content = list;
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject ChangeTaxonomyItemName(Guid sspId, int lcid, int itemType, Guid itemId, Guid parentId, string newName, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		bool flag = false;
		if (sspId == Guid.Empty)
		{
			flag = true;
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "sspId");
		}
		else if (itemId == Guid.Empty)
		{
			flag = true;
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemId");
		}
		if (!flag)
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				switch (itemType)
				{
				case 1:
				{
					Group obj = termStore.GetGroup(itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(obj);
					if (obj.Name != newName)
					{
						obj.Name = newName;
						termStore.CommitAll();
					}
					break;
				}
				case 3:
				case 12:
				{
					TermSet termSet = termStore.GetTermSet(itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
					if (termSet.Name != newName)
					{
						termSet.Name = newName;
						termStore.CommitAll();
					}
					break;
				}
				case 4:
				case 7:
				case 10:
				{
					if (parentId == Guid.Empty && itemType != 10)
					{
						tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentId");
						break;
					}
					Term term = ((!(parentId == Guid.Empty)) ? termStore.GetTerm(parentId, itemId) : termStore.GetTerm(itemId));
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					if (term.Name != newName && itemType != 10)
					{
						term.Name = newName;
						termStore.CommitAll();
					}
					List<string> list = new List<string>();
					if (term.ReusedTerms != null)
					{
						foreach (Term reusedTerm in term.ReusedTerms)
						{
							list.Add(BuildTermPath(reusedTerm));
						}
					}
					if (itemType == 10)
					{
						list.Add(BuildTermPath(term));
					}
					tSMTReturnObject.Content = list;
					break;
				}
				default:
					flag = true;
					tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemType");
					break;
				}
			}
			catch (Exception exp)
			{
				flag = true;
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(3541059u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully changed taxonomy item name for {0}.", itemId);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject CreateSiteCollectionTermSet(Guid webId, Guid listId, string newName, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			SPSite val = SPContext.Current.Site;
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(val, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore defaultSiteCollectionTermStore = session.DefaultSiteCollectionTermStore;
			if (defaultSiteCollectionTermStore != null)
			{
				defaultSiteCollectionTermStore.WorkingLanguage = lcid;
				Group siteCollectionGroup = defaultSiteCollectionTermStore.GetSiteCollectionGroup(val);
				TermSet termSet = siteCollectionGroup.CreateSiteCollectionTermSet(newName);
				termSet.IsOpenForTermCreation = true;
				defaultSiteCollectionTermStore.CommitAll();
				tSMTReturnObject.Content = termSet.Id;
				ULS.SendTraceTag(3541060u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully created term set for site collection {0}.", val.Url);
			}
			else
			{
				tSMTReturnObject.Error = Resources.GetString("TermStoreDefaultNotSet");
			}
		}
		catch (FileNotFoundException)
		{
			tSMTReturnObject.Error = Resources.GetString("SiteNotFound");
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject CreateTaxonomyItemInSiteGroup(int parentType, Guid parentId, Guid termsetId, string newName, Guid webId, Guid listId, int lcid)
	{
		_ = SPContext.Current.Site;
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		try
		{
			SPSite currentSite = SPContext.Current.Site;
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(currentSite, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore defaultSiteCollectionTermStore = session.DefaultSiteCollectionTermStore;
			if (defaultSiteCollectionTermStore != null)
			{
				Group siteCollectionGroup = defaultSiteCollectionTermStore.GetSiteCollectionGroup(currentSite);
				if (parentType == 3 || parentType == 4)
				{
					try
					{
						if (siteCollectionGroup.TermSets[termsetId] != null)
						{
							tSMTReturnObject = CreateTaxonomyItem(defaultSiteCollectionTermStore.Id, defaultSiteCollectionTermStore.WorkingLanguage, parentType, parentId, termsetId, newName, session);
						}
					}
					catch (ArgumentException)
					{
						tSMTReturnObject.Error = Resources.GetString("TermSetNotInTermStore");
					}
				}
			}
			else
			{
				tSMTReturnObject.Error = Resources.GetString("TermStoreDefaultNotSet");
			}
		}
		catch (FileNotFoundException)
		{
			tSMTReturnObject.Error = Resources.GetString("SiteNotFound");
		}
		catch (Exception exp)
		{
			tSMTReturnObject.Error = HandleException(exp);
		}
		return tSMTReturnObject;
	}

	private static void SetThreadLcid(int lcid)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(string.Empty);
		}
		if (SPContext.Current != null)
		{
			CultureInfo currentUICulture = new CultureInfo(lcid);
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
	}

	private static TSMTReturnObject CreateTaxonomyItem(Guid sspId, int lcid, int parentType, Guid parentId, Guid termsetId, string newName, TaxonomySession taxSession)
	{
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (newName != null)
		{
			newName = newName.Trim();
		}
		if (sspId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "sspId");
		}
		if (parentId == Guid.Empty && parentType != 0)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentId");
		}
		else if (parentType == 4 && termsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termsetId");
		}
		else if (string.IsNullOrEmpty(newName))
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "newName");
		}
		else if (taxSession == null)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "taxSession");
		}
		else
		{
			try
			{
				TermStore termStore = TermStoreManager.GetTermStore(taxSession, sspId);
				try
				{
					termStore.ValidateLanguage(lcid);
				}
				catch (ArgumentOutOfRangeException ex)
				{
					ULS.SendTraceTag(1714893156u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, ex.Message + ex.StackTrace);
					lcid = termStore.DefaultLanguage;
				}
				termStore.WorkingLanguage = lcid;
				switch (parentType)
				{
				case 0:
				{
					Group obj2 = termStore.CreateGroup(newName);
					termStore.CommitAll();
					tSMTReturnObject.Content = new TermStoreGenericObject(obj2);
					break;
				}
				case 1:
				{
					Group obj = termStore.GetGroup(parentId);
					TermStoreManager.IfNullRaiseStoreChangeExp(obj);
					TermSet termSet2 = obj.CreateTermSet(newName);
					termStore.CommitAll();
					tSMTReturnObject.Content = new TermStoreGenericObject(termSet2);
					break;
				}
				case 3:
				case 6:
				case 12:
				{
					TermSet termSet = termStore.GetTermSet(parentId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
					Term term3 = termSet.CreateTerm(newName, lcid);
					termStore.CommitAll();
					tSMTReturnObject.Content = new TermStoreGenericObject(term3, isOrphane: false);
					break;
				}
				case 4:
				{
					Term term = termStore.GetTerm(termsetId, parentId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					Term term2 = term.CreateTerm(newName, lcid);
					termStore.CommitAll();
					tSMTReturnObject.Content = new TermStoreGenericObject(term2, isOrphane: false);
					List<Term> reusedPinnedTerms = term.ReusedPinnedTerms;
					if (reusedPinnedTerms.Count <= 0)
					{
						break;
					}
					List<string> list = new List<string>();
					foreach (Term item in reusedPinnedTerms)
					{
						list.Add(BuildTermPath(item));
					}
					if (list.Count > 0)
					{
						tSMTReturnObject.PinData = list;
					}
					break;
				}
				default:
					tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentType");
					break;
				}
			}
			catch (Exception ex2)
			{
				if (ex2 is ArgumentException && !(ex2 is ArgumentNullException) && !(ex2 is ArgumentOutOfRangeException))
				{
					tSMTReturnObject.Error = ex2.Message;
				}
				else
				{
					tSMTReturnObject.Error = HandleException(ex2);
				}
			}
		}
		if (tSMTReturnObject.Content is TermStoreGenericObject termStoreGenericObject)
		{
			ULS.SendTraceTag(3541061u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Term store item of type \"" + termStoreGenericObject.Tp + "\" was succesfully created.");
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject CreateTaxonomyItem(Guid sspId, int lcid, int parentType, Guid parentId, Guid termsetId, string newName, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		return CreateTaxonomyItem(sspId, lcid, parentType, parentId, termsetId, newName, session);
	}

	[WebMethod]
	public TSMTReturnObject DeleteTaxonomyItem(Guid sspId, int lcid, int itemType, Guid itemId, Guid termsetId, bool refillPage, int pageLimit, bool includeDeprecated, Guid firstItemIdInPage, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (sspId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "sspId");
		}
		else if (itemId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemId");
		}
		else if (itemType == 4 && termsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termsetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				switch (itemType)
				{
				case 1:
				{
					Group obj = termStore.GetGroup(itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(obj);
					obj.Delete();
					termStore.CommitAll();
					break;
				}
				case 3:
				{
					TermSet termSet2 = termStore.GetTermSet(itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet2);
					termSet2.Delete();
					termStore.CommitAll();
					break;
				}
				case 4:
				case 7:
				{
					Term term = termStore.GetTerm(termsetId, itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					if (term.ReusedTerms.Count > 0)
					{
						List<string> list = new List<string>();
						List<string> list2 = new List<string>();
						if (term.ReusedTerms != null)
						{
							foreach (Term reusedTerm in term.ReusedTerms)
							{
								if (reusedTerm.PinSourceTermSet != null && reusedTerm.PinSourceTermSet.Id == term.TermSet.Id)
								{
									if (reusedTerm.Parent != null)
									{
										list2.Add(BuildTermPath(reusedTerm.Parent));
									}
									else
									{
										list2.Add(BuildTermSetPath(reusedTerm.TermSet));
									}
								}
								else
								{
									list.Add(BuildTermPath(reusedTerm));
								}
							}
						}
						tSMTReturnObject.OtherData = list;
						tSMTReturnObject.PinData = list2;
					}
					if (refillPage)
					{
						if (firstItemIdInPage != Guid.Empty)
						{
							TermSet termSet = null;
							Term parent = term.Parent;
							if (parent == null)
							{
								termSet = term.TermSet;
								TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
							}
							term.Delete();
							termStore.CommitAll();
							if (parent != null)
							{
								tSMTReturnObject.Content = GetTerms(parent, pageLimit, includeCurrentChild: true, firstItemIdInPage, pagingForward: true, includeDeprecated);
							}
							else
							{
								tSMTReturnObject.Content = GetTerms(termSet, pageLimit, includeCurrentChild: true, firstItemIdInPage, pagingForward: true, includeDeprecated);
							}
						}
						else
						{
							tSMTReturnObject.Content = GetNextDisplayPageItems(term, pageLimit, includeDeprecated);
							term.Delete();
							termStore.CommitAll();
						}
					}
					else
					{
						term.Delete();
						termStore.CommitAll();
					}
					break;
				}
				default:
					tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemType");
					break;
				}
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		if (string.IsNullOrWhiteSpace(tSMTReturnObject.Error))
		{
			ULS.SendTraceTag(3541062u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully deleted taxonomy item {0}.", itemId);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject DeprecateTerm(Guid sspId, Guid termId, bool toDeprecate, Guid webId, Guid listId, int lcid)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (termId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				Term term = termStore.GetTerm(termId);
				TermStoreManager.IfNullRaiseStoreChangeExp(term);
				term.Deprecate(toDeprecate);
				termStore.CommitAll();
				List<string> list = new List<string>();
				list.Add(BuildTermPath(term));
				if (term.ReusedTerms != null)
				{
					foreach (Term reusedTerm in term.ReusedTerms)
					{
						list.Add(BuildTermPath(reusedTerm));
					}
				}
				tSMTReturnObject.Content = list;
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		if (string.IsNullOrWhiteSpace(tSMTReturnObject.Error))
		{
			ULS.SendTraceTag(3541063u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully deprecated term {0}.", termId);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject GetChildTermsInTermWithPaging(Guid sspId, int lcid, Guid guid, Guid termsetId, bool includeDeprecated, int pageLimit, bool pagingForward, bool includeCurrentChild, Guid currentChildId, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (guid == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "guid");
		}
		else if (termsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termsetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				Term term = termStore.GetTerm(termsetId, guid);
				TermStoreManager.IfNullRaiseStoreChangeExp(term);
				tSMTReturnObject.Content = GetTerms(term, pageLimit, includeCurrentChild, currentChildId, pagingForward, includeDeprecated);
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	internal static DisposableTaxonomySessionWrapper GetTaxonomySession(SPSite site, Guid webId, Guid listId, bool resetCache)
	{
		TaxonomySession taxonomySession = null;
		SPWeb val = null;
		if (webId != Guid.Empty)
		{
			val = site.OpenWeb(webId);
			SPList val2 = null;
			if (listId != Guid.Empty)
			{
				val2 = val.Lists[listId];
				taxonomySession = new TaxonomySession(val2, resetCache);
			}
			else
			{
				taxonomySession = new TaxonomySession(val, resetCache);
			}
		}
		else
		{
			taxonomySession = new TaxonomySession(site, resetCache);
		}
		return new DisposableTaxonomySessionWrapper(taxonomySession);
	}

	internal static string HandleException(Exception exp)
	{
		string empty = string.Empty;
		if (exp is TermStoreOperationException || exp is UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1651259751u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, exp.Message + exp.StackTrace);
			return exp.Message;
		}
		ULS.SendTraceTag(1651259752u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, exp.Message + exp.StackTrace);
		return Resources.GetFormattedString("TMTGenericException");
	}

	private static string BuildTermPath(Term term)
	{
		return BuildTermPath(term, ':');
	}

	private static string BuildTermPath(Term term, TreeNodeType root)
	{
		return BuildTermPath(term, ':', root);
	}

	private static string BuildTermPath(Term term, char delimiter, TreeNodeType root)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (term != null)
		{
			for (Term term2 = term; term2 != null; term2 = term2.Parent)
			{
				stringBuilder.Insert(0, term2.Id);
				stringBuilder.Insert(0, delimiter);
			}
			stringBuilder.Insert(0, term.TermSet.Id);
			if (TreeNodeType.TermSet != root)
			{
				stringBuilder.Insert(0, delimiter);
				stringBuilder.Insert(0, term.TermSet.Group.Id);
			}
		}
		return stringBuilder.ToString();
	}

	private static string BuildTermPath(Term term, char delimiter)
	{
		return BuildTermPath(term, delimiter, TreeNodeType.Root);
	}

	private static string BuildTermSetPath(TermSet termset)
	{
		return BuildTermSetPath(termset, ':');
	}

	private static string BuildTermSetPath(TermSet termset, char delimiter)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (termset != null)
		{
			stringBuilder.Insert(0, termset.Id);
			stringBuilder.Insert(0, delimiter);
			stringBuilder.Insert(0, termset.Group.Id);
		}
		return stringBuilder.ToString();
	}

	private static string BuildGroupPath(Group group)
	{
		return group.Id.ToString();
	}

	private static List<TermStoreGenericObject> GetNextDisplayPageItems(Term term, int pageLimit, bool includeDeprecated)
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
		if (term.Parent == null)
		{
			list = GetTerms(term.TermSet, pageLimit, includeCurrentChild: false, term.Id, pagingForward: true, includeDeprecated);
			if (list == null || list.Count == 1)
			{
				list = GetTerms(term.TermSet, pageLimit, includeCurrentChild: false, term.Id, pagingForward: false, includeDeprecated);
				if (list == null || list.Count == 1)
				{
					list = null;
				}
				else
				{
					list[0].Cb = null;
				}
			}
		}
		else
		{
			list = GetTerms(term.Parent, pageLimit, includeCurrentChild: false, term.Id, pagingForward: true, includeDeprecated);
			if (list == null || list.Count == 1)
			{
				list = GetTerms(term.Parent, pageLimit, includeCurrentChild: false, term.Id, pagingForward: false, includeDeprecated);
				if (list == null || list.Count == 1)
				{
					list = null;
				}
				else
				{
					list[0].Cb = null;
				}
			}
		}
		return list;
	}

	[WebMethod]
	public TSMTReturnObject ReuseTerm(Guid sspId, Guid parentId, int parentType, Guid termsetId, Guid reuseTermId, Guid reuseTermsetId, Guid webId, Guid listId, int lcid)
	{
		return ReuseTerm15(sspId, parentId, parentType, termsetId, reuseTermId, reuseTermsetId, webId, listId, lcid, withPinning: false, reuseBranch: false);
	}

	[WebMethod]
	public TSMTReturnObject ReuseTerm15(Guid sspId, Guid parentId, int parentType, Guid termsetId, Guid reuseTermId, Guid reuseTermsetId, Guid webId, Guid listId, int lcid, bool withPinning, bool reuseBranch)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (parentId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentId");
		}
		else if (reuseTermId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "reuseTermId");
		}
		else if (parentType == 4 && termsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termsetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				Term term = ((!(reuseTermsetId == Guid.Empty)) ? termStore.GetTerm(reuseTermsetId, reuseTermId) : termStore.GetTerm(reuseTermId));
				TermStoreManager.IfNullRaiseStoreChangeExp(term);
				if (term.ParentGroup.IsReadOnlySiteCollectionGroup)
				{
					withPinning = true;
				}
				switch (parentType)
				{
				case 3:
				{
					TermSet termSet = termStore.GetTermSet(parentId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
					if (withPinning)
					{
						termSet.ReuseTermWithPinning(term);
					}
					else
					{
						termSet.ReuseTerm(term, reuseBranch);
					}
					tSMTReturnObject.Content = BuildTermPath(term);
					termStore.CommitAll();
					break;
				}
				case 4:
				{
					Term term2 = termStore.GetTerm(termsetId, parentId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term2);
					if (withPinning)
					{
						term2.ReuseTermWithPinning(term);
					}
					else
					{
						term2.ReuseTerm(term, reuseBranch);
					}
					tSMTReturnObject.Content = BuildTermPath(term);
					GeneratePinData(tSMTReturnObject, term2);
					termStore.CommitAll();
					break;
				}
				default:
					tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemType");
					break;
				}
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		if (string.IsNullOrWhiteSpace(tSMTReturnObject.Error))
		{
			ULS.SendTraceTag(3541064u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully reused term {0}.", reuseTermId);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject MoveTaxonomyItem(Guid sspId, int itemType, Guid itemId, Guid itemTermsetId, int parentType, Guid parentId, Guid parentTermsetId, int rootNodeType, bool refillPage, int pageLimit, bool includeDeprecated, Guid firstItemIdInPage, Guid webId, Guid listId, int lcid)
	{
		return MoveTaxonomyItem15(sspId, itemType, itemId, itemTermsetId, parentType, parentId, parentTermsetId, rootNodeType, refillPage, pageLimit, includeDeprecated, firstItemIdInPage, webId, listId, lcid, blocksKeyword: false);
	}

	[WebMethod]
	public TSMTReturnObject MoveTaxonomyItem15(Guid sspId, int itemType, Guid itemId, Guid itemTermsetId, int parentType, Guid parentId, Guid parentTermsetId, int rootNodeType, bool refillPage, int pageLimit, bool includeDeprecated, Guid firstItemIdInPage, Guid webId, Guid listId, int lcid, bool blocksKeyword)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (itemId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemId");
		}
		else if (parentId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentId");
		}
		else if (itemType == 4 && itemTermsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemTermsetId");
		}
		else if (parentType == 4 && parentTermsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentTermsetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				switch (itemType)
				{
				case 4:
				case 7:
				{
					Term term = termStore.GetTerm(itemTermsetId, itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					if (refillPage && firstItemIdInPage == Guid.Empty)
					{
						tSMTReturnObject.Content = GetNextDisplayPageItems(term, pageLimit, includeDeprecated);
					}
					TermSet termSet2 = null;
					Term parent = term.Parent;
					if (parent == null)
					{
						termSet2 = term.TermSet;
						TermStoreManager.IfNullRaiseStoreChangeExp(termSet2);
					}
					switch (parentType)
					{
					case 4:
						MoveNotRootTerm(termStore, parentId, parentTermsetId, term, rootNodeType, tSMTReturnObject);
						break;
					case 3:
					case 12:
						MoveRootTerm(termStore, parentId, term, blocksKeyword, tSMTReturnObject);
						break;
					default:
						tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentType");
						break;
					}
					if (refillPage && firstItemIdInPage != Guid.Empty)
					{
						if (parent != null)
						{
							tSMTReturnObject.Content = GetTerms(parent, pageLimit, includeCurrentChild: true, firstItemIdInPage, pagingForward: true, includeDeprecated);
						}
						else
						{
							tSMTReturnObject.Content = GetTerms(termSet2, pageLimit, includeCurrentChild: true, firstItemIdInPage, pagingForward: true, includeDeprecated);
						}
					}
					break;
				}
				case 3:
				{
					TermSet termSet = termStore.GetTermSet(itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
					if (parentType == 1)
					{
						Group obj = termStore.GetGroup(parentId);
						TermStoreManager.IfNullRaiseStoreChangeExp(obj);
						termSet.Move(obj);
						termStore.CommitAll();
						tSMTReturnObject.OtherData = BuildGroupPath(obj);
					}
					else
					{
						tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "parentType");
					}
					break;
				}
				default:
					tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemType");
					break;
				}
			}
			catch (Exception ex)
			{
				if (ex is ArgumentException && !(ex is ArgumentNullException) && !(ex is ArgumentOutOfRangeException))
				{
					tSMTReturnObject.Error = ex.Message;
				}
				tSMTReturnObject.Error = HandleException(ex);
			}
		}
		if (string.IsNullOrWhiteSpace(tSMTReturnObject.Error))
		{
			ULS.SendTraceTag(3541065u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully moved taxonomy item {0}.", itemId);
		}
		return tSMTReturnObject;
	}

	private static void MoveRootTerm(TermStore termStore, Guid parentId, Term term, bool blocksKeyword, TSMTReturnObject returnVal)
	{
		TermSet termSet = termStore.GetTermSet(parentId);
		if (termSet != null)
		{
			List<string> list = new List<string>();
			foreach (Term reusedPinnedTerm in term.ReusedPinnedTerms)
			{
				list.Add(BuildTermSetPath(reusedPinnedTerm.TermSet));
			}
			returnVal.PinData = list;
			bool isKeyword = term.IsKeyword;
			term.Move(termSet);
			BlockFutureKeyword(termStore, term, isKeyword, blocksKeyword, returnVal);
			termStore.CommitAll();
			List<string> list2 = new List<string>();
			list2.Add(BuildTermSetPath(termSet));
			returnVal.OtherData = list2;
		}
		else
		{
			returnVal.Error = Resources.GetFormattedString("TSMTGuidNotExist", "parentId");
		}
	}

	private static void BlockFutureKeyword(TermStore termStore, Term term, bool isKeyword, bool blocksKeyword, TSMTReturnObject returnVal)
	{
		if (isKeyword && blocksKeyword)
		{
			Term term2 = termStore.KeywordsTermSet.CreateTerm(term.Name, termStore.WorkingLanguage);
			term2.IsAvailableForTagging = false;
			returnVal.NewKeywordId = term2.Id;
		}
	}

	private static void MoveNotRootTerm(TermStore termStore, Guid parentId, Guid parentTermsetId, Term term, int rootNodeType, TSMTReturnObject returnVal)
	{
		Term term2 = termStore.GetTerm(parentTermsetId, parentId);
		if (term2 != null)
		{
			List<string> list = new List<string>();
			foreach (Term reusedPinnedTerm in term.ReusedPinnedTerms)
			{
				list.Add(BuildTermSetPath(reusedPinnedTerm.TermSet));
			}
			returnVal.PinData = list;
			term.Move(term2);
			termStore.CommitAll();
			List<string> list2 = new List<string>();
			list2.Add(BuildTermPath(term2, (TreeNodeType)rootNodeType));
			foreach (Term reusedPinnedTerm2 in term2.ReusedPinnedTerms)
			{
				list2.Add(BuildTermPath(reusedPinnedTerm2, (TreeNodeType)rootNodeType));
			}
			returnVal.OtherData = list2;
		}
		else
		{
			returnVal.Error = Resources.GetFormattedString("TSMTGuidNotExist", "parentId");
		}
	}

	[WebMethod]
	public TSMTReturnObject MergeTaxonomyItem(Guid sspId, int lcid, Guid mergeSourceId, Guid mergeSourceTermsetId, Guid mergeTargetId, Guid mergeTargetTermsetId, int pageLimit, bool includeDeprecated, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (mergeSourceId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "mergeSourceId");
		}
		else if (mergeSourceTermsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "mergeSourceTermsetId");
		}
		else if (mergeTargetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "mergeTargetId");
		}
		else if (mergeTargetTermsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "mergeTargetTermsetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				Term term = termStore.GetTerm(mergeSourceTermsetId, mergeSourceId);
				TermStoreManager.IfNullRaiseStoreChangeExp(term);
				Term term2 = termStore.GetTerm(mergeTargetTermsetId, mergeTargetId);
				TermStoreManager.IfNullRaiseStoreChangeExp(term2);
				List<TermStoreGenericParent> list = new List<TermStoreGenericParent>();
				Term term3 = term.Merge(term2);
				termStore.CommitAll();
				TermStoreGenericParent termStoreGenericParent = new TermStoreGenericParent();
				Term parent = term3.Parent;
				if (parent == null)
				{
					TermSet termSet = term3.TermSet;
					termStoreGenericParent.PId = BuildTermSetPath(termSet);
					termStoreGenericParent.AddChildCollection(GetTerms(termSet, pageLimit, includeCurrentChild: true, Guid.Empty, pagingForward: true, includeDeprecated));
					list.Add(termStoreGenericParent);
				}
				else
				{
					termStoreGenericParent.PId = BuildTermPath(parent);
					termStoreGenericParent.AddChildCollection(GetTerms(parent, pageLimit, includeCurrentChild: true, Guid.Empty, pagingForward: true, includeDeprecated));
					list.Add(termStoreGenericParent);
				}
				if (term3.ReusedTerms != null)
				{
					foreach (Term reusedTerm in term3.ReusedTerms)
					{
						termStoreGenericParent = new TermStoreGenericParent();
						parent = reusedTerm.Parent;
						if (parent == null)
						{
							TermSet termSet2 = reusedTerm.TermSet;
							termStoreGenericParent.PId = BuildTermSetPath(termSet2);
							termStoreGenericParent.AddChildCollection(GetTerms(termSet2, pageLimit, includeCurrentChild: true, Guid.Empty, pagingForward: true, includeDeprecated));
							list.Add(termStoreGenericParent);
						}
						else
						{
							termStoreGenericParent.PId = BuildTermPath(parent);
							termStoreGenericParent.AddChildCollection(GetTerms(parent, pageLimit, includeCurrentChild: true, Guid.Empty, pagingForward: true, includeDeprecated));
							list.Add(termStoreGenericParent);
						}
					}
				}
				tSMTReturnObject.Content = list;
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		if (string.IsNullOrWhiteSpace(tSMTReturnObject.Error))
		{
			ULS.SendTraceTag(3541066u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully merged taxonomy items {0} and {1}.", mergeSourceId, mergeTargetId);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject CopyTaxonomyItem(Guid sspId, int lcid, int itemType, Guid itemId, Guid termsetId, bool isCopyWChildren, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (itemId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemId");
		}
		else if (itemType == 4 && termsetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termsetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				switch (itemType)
				{
				case 4:
				case 7:
				{
					Term term = termStore.GetTerm(termsetId, itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					Term term2 = term.Copy(isCopyWChildren);
					termStore.CommitAll();
					tSMTReturnObject.Content = new TermStoreGenericObject(term2, isOrphane: false);
					GeneratePinData(tSMTReturnObject, term);
					break;
				}
				case 3:
				{
					TermSet termSet = termStore.GetTermSet(itemId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
					TermSet termSet2 = termSet.Copy();
					termStore.CommitAll();
					tSMTReturnObject.Content = new TermStoreGenericObject(termSet2);
					break;
				}
				default:
					tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "itemType");
					break;
				}
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		if (string.IsNullOrWhiteSpace(tSMTReturnObject.Error))
		{
			ULS.SendTraceTag(3541067u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "FeatureUsageEvent: Successfully copied taxonomy item {0}.", itemId);
		}
		return tSMTReturnObject;
	}

	private static void GeneratePinData(TSMTReturnObject returnVal, Term term)
	{
		List<string> list = new List<string>();
		foreach (Term reusedPinnedTerm in term.ReusedPinnedTerms)
		{
			if (reusedPinnedTerm.Parent != null)
			{
				list.Add(BuildTermPath(reusedPinnedTerm.Parent));
			}
			else
			{
				list.Add(BuildTermSetPath(reusedPinnedTerm.TermSet));
			}
		}
		if (list.Count > 0)
		{
			returnVal.PinData = list;
		}
	}

	[WebMethod]
	public TSMTReturnObject ExpandToNodeByPath(Guid sspId, int lcid, int parentType, Guid termSetId, string childPathFromParent, int pageLimit, bool includeDeprecated, bool includeNoneTaggableTermset, Guid webId, Guid listId, bool includeSystemGroup)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (string.IsNullOrEmpty(childPathFromParent))
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "childPathFromParent");
		}
		else if (parentType == 4 && termSetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termSetId");
		}
		else
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
			termStore.WorkingLanguage = lcid;
			tSMTReturnObject.Content = GetSubTreeFromPath(termStore, parentType, termSetId, childPathFromParent, pageLimit, includeDeprecated, includeNoneTaggableTermset, includeSystemGroup);
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject ExpandToNodeById(Guid sspId, int parentType, Guid termSetId, Guid parentId, Guid childId, int pageLimit, bool includeDeprecated, bool includeNoneTaggableTermset, Guid webId, Guid listId, int lcid, bool includeSystemGroup)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (sspId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "sspId");
		}
		if (termSetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termSetId");
		}
		else if (childId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidTermId");
		}
		else
		{
			using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
			TaxonomySession session = disposableTaxonomySessionWrapper.Session;
			TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
			termStore.WorkingLanguage = lcid;
			TermSet termSet = termStore.GetTermSet(termSetId);
			TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
			Term term = null;
			if (parentType == 4)
			{
				term = termSet.GetTerm(parentId);
				TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
			}
			StringBuilder stringBuilder = new StringBuilder();
			Term term2 = termSet.GetTerm(childId);
			TermStoreManager.IfNullRaiseStoreChangeExp(term2);
			while (term2 != null && term2 != term)
			{
				stringBuilder.Insert(0, term2.Id.ToString());
				stringBuilder.Insert(0, '|');
				term2 = term2.Parent;
			}
			if (term2 == null)
			{
				stringBuilder.Insert(0, termSetId);
			}
			else
			{
				stringBuilder.Insert(0, parentId);
			}
			tSMTReturnObject.Content = GetSubTreeFromPath(termStore, parentType, termSetId, stringBuilder.ToString(), pageLimit, includeDeprecated, includeNoneTaggableTermset, includeSystemGroup);
		}
		return tSMTReturnObject;
	}

	private static List<TermStoreGenericParent> GetSubTreeFromPath(TermStore termStore, int parentType, Guid termSetId, string childPathFromParent, int pageLimit, bool includeDeprecated, bool includeNoneTaggableTermset, bool includeSystemGroup)
	{
		if (termStore == null)
		{
			return null;
		}
		string[] array = childPathFromParent.Split('|');
		List<TermStoreGenericParent> list = new List<TermStoreGenericParent>();
		List<TermStoreGenericObject> list2 = null;
		TermStoreGenericParent termStoreGenericParent = null;
		int i = 0;
		checked
		{
			switch (parentType)
			{
			case 0:
			case 11:
			{
				GroupCollection trimmedGroups = termStore.TrimmedGroups;
				list2 = new List<TermStoreGenericObject>();
				foreach (Group item in trimmedGroups)
				{
					if (!item.IsSystemGroup || includeSystemGroup)
					{
						list2.Add(new TermStoreGenericObject(item));
					}
				}
				termStoreGenericParent = new TermStoreGenericParent();
				termStoreGenericParent.AddChildCollection(list2);
				list.Add(termStoreGenericParent);
				i++;
				goto case 1;
			}
			case 1:
			case 8:
			{
				if (array.Length <= i + 1 || !(array[i] != Guid.Empty.ToString()))
				{
					break;
				}
				Group obj = termStore.GetGroup(new Guid(array[i]));
				TermSetCollection termSets = obj.TermSets;
				TermStoreManager.IfNullRaiseStoreChangeExp(obj);
				list2 = new List<TermStoreGenericObject>();
				foreach (TermSet item2 in termSets)
				{
					if (includeNoneTaggableTermset || item2.IsAvailableForTagging)
					{
						list2.Add(new TermStoreGenericObject(item2));
					}
				}
				termStoreGenericParent = new TermStoreGenericParent();
				termStoreGenericParent.PId = obj.Id.ToString();
				termStoreGenericParent.AddChildCollection(list2);
				list.Add(termStoreGenericParent);
				i++;
				goto case 3;
			}
			case 3:
			case 6:
			case 12:
			{
				if (array.Length <= i + 1 || !(array[i] != Guid.Empty.ToString()))
				{
					break;
				}
				TermSet termSet = termStore.GetTermSet(new Guid(array[i]));
				termSetId = termSet.Id;
				TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
				termStoreGenericParent = new TermStoreGenericParent();
				termStoreGenericParent.PId = termSet.Id.ToString();
				termStoreGenericParent.AddChildCollection(GetTerms(termSet, pageLimit, includeCurrentChild: true, new Guid(array[i + 1]), pagingForward: true, includeDeprecated));
				list.Add(termStoreGenericParent);
				i++;
				goto case 4;
			}
			case 4:
				for (; i < array.Length - 1; i++)
				{
					Term term = termStore.GetTerm(termSetId, new Guid(array[i]));
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					termStoreGenericParent = new TermStoreGenericParent();
					termStoreGenericParent.PId = term.Id.ToString();
					termStoreGenericParent.AddChildCollection(GetTerms(term, pageLimit, includeCurrentChild: true, new Guid(array[i + 1]), pagingForward: true, includeDeprecated));
					list.Add(termStoreGenericParent);
				}
				break;
			default:
				ULS.SendTraceTag(879715123u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, Resources.GetFormattedString("TSMTUnknownType", parentType));
				throw new InvalidOperationException(Resources.GetFormattedString("TSMTUnknownType", parentType));
			}
			list[0].PId = array[i];
			return list;
		}
	}

	[WebMethod]
	public TSMTReturnObject GetTermMembership(Guid sspId, int lcid, Guid termGuid, Guid webId, Guid listId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (termGuid == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termGuid");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				Term term = termStore.GetTerm(termGuid);
				TermStoreManager.IfNullRaiseStoreChangeExp(term);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(BuildReusedTermMembershipInfo(term, Guid.Empty));
				TermCollection reusedTerms = term.ReusedTerms;
				if (reusedTerms != null)
				{
					foreach (Term item in reusedTerms)
					{
						stringBuilder.Append(";|;");
						stringBuilder.Append(BuildReusedTermMembershipInfo(item, Guid.Empty));
					}
				}
				tSMTReturnObject.Content = stringBuilder.ToString();
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject GetTermMembership15(Guid sspId, int lcid, Guid termId, Guid webId, Guid listId, Guid termsetId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (termId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termGuid");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				Term term = termStore.GetTerm(termsetId, termId);
				TermStoreManager.IfNullRaiseStoreChangeExp(term);
				Guid pinSourceTermSetId = Guid.Empty;
				if (term.PinSourceTermSet != null)
				{
					pinSourceTermSetId = term.PinSourceTermSet.Id;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(BuildReusedTermMembershipInfo(term, pinSourceTermSetId));
				TermCollection reusedTerms = term.ReusedTerms;
				if (reusedTerms != null)
				{
					foreach (Term item in reusedTerms)
					{
						stringBuilder.Append(";|;");
						stringBuilder.Append(BuildReusedTermMembershipInfo(item, pinSourceTermSetId));
					}
				}
				tSMTReturnObject.Content = stringBuilder.ToString();
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject GetSortOrderList(Guid sspId, int lcid, Guid webId, Guid listId, Guid termSetId, Guid termId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (termSetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termSetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				List<Guid> list = null;
				TermCollection termCollection = null;
				if (termId == Guid.Empty)
				{
					TermSet termSet = termStore.GetTermSet(termSetId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
					list = termSet.GetSortedChildUniqueIds(lcid);
					termCollection = termSet.Terms;
				}
				else
				{
					Term term = termStore.GetTerm(termSetId, termId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					list = term.GetSortedChildUniqueIds(lcid);
					termCollection = term.Terms;
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				if (list == null || list.Count == 0)
				{
					foreach (Term item in termCollection)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(':');
							stringBuilder2.Append(';');
						}
						stringBuilder.Append(item.Id);
						stringBuilder2.Append(item.Name);
					}
				}
				else
				{
					foreach (Guid item2 in list)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(':');
							stringBuilder2.Append(';');
						}
						stringBuilder.Append(item2);
						stringBuilder2.Append(termCollection[item2].Name);
					}
				}
				tSMTReturnObject.Content = stringBuilder.ToString() + '|' + stringBuilder2.ToString();
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	[WebMethod]
	public TSMTReturnObject GetCustomProperties(Guid sspId, int lcid, Guid webId, Guid listId, Guid termSetId, Guid termId)
	{
		SetThreadLcid(lcid);
		TSMTReturnObject tSMTReturnObject = new TSMTReturnObject();
		if (termSetId == Guid.Empty)
		{
			tSMTReturnObject.Error = Resources.GetFormattedString("TSMTWebServiceInvalidParam", "termSetId");
		}
		else
		{
			try
			{
				using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
				TaxonomySession session = disposableTaxonomySessionWrapper.Session;
				TermStore termStore = TermStoreManager.GetTermStore(session, sspId);
				termStore.WorkingLanguage = lcid;
				List<string> list = new List<string>();
				if (termId == Guid.Empty)
				{
					TermSet termSet = termStore.GetTermSet(termSetId);
					TermStoreManager.IfNullRaiseStoreChangeExp(termSet);
					list.Add(TermStoreGenericObject.SerializeCustomProperties(termSet.CustomProperties));
					list.Add(string.Empty);
				}
				else
				{
					Term term = termStore.GetTerm(termSetId, termId);
					TermStoreManager.IfNullRaiseStoreChangeExp(term);
					list.Add(TermStoreGenericObject.SerializeCustomProperties(term.CustomProperties));
					list.Add(TermStoreGenericObject.SerializeCustomProperties(term.LocalCustomProperties));
				}
				tSMTReturnObject.Content = list;
			}
			catch (Exception exp)
			{
				tSMTReturnObject.Error = HandleException(exp);
			}
		}
		return tSMTReturnObject;
	}

	internal static Uri GetWebServiceUrl(SPWeb web)
	{
		return new Uri(web.Url + "/_vti_bin/TaxonomyInternalService.json");
	}

	private static string BuildReusedTermMembershipInfo(Term term, Guid pinSourceTermSetId)
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		StringBuilder stringBuilder = new StringBuilder();
		TermSet termSet = term.TermSet;
		stringBuilder.Append(termSet.Name);
		stringBuilder.Append(';');
		stringBuilder.Append(termSet.Description);
		stringBuilder.Append(';');
		Term parent = term.Parent;
		if (parent == null)
		{
			stringBuilder.Append(termSet.Name);
		}
		else
		{
			stringBuilder.Append(parent.Name);
		}
		stringBuilder.Append(';');
		stringBuilder.Append(term.IsSourceTerm);
		stringBuilder.Append(';');
		stringBuilder.Append(termSet.Owner);
		stringBuilder.Append(';');
		stringBuilder.Append(term.TermSet.Id == pinSourceTermSetId);
		stringBuilder.Append(';');
		stringBuilder.Append(term.PinSourceTermSetId != 0);
		stringBuilder.Append(';');
		stringBuilder.Append(BuildTermPath(term, '|'));
		stringBuilder.Append(';');
		stringBuilder.Append(termSet.Id.ToString());
		return stringBuilder.ToString();
	}

	private static List<TermStoreGenericObject> GetTerms(TermSetItem termSetItem, int pageLimit, bool includeCurrentChild, Guid currentChildGuid, bool pagingForward, bool includeDeprecated)
	{
		CommonUtilities.ConfirmNotNull(termSetItem, "termSetItem");
		List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
		bool hasMoreItemsBefore = false;
		bool hasMoreItemsAfter = false;
		TermCollection terms = termSetItem.GetTerms(currentChildGuid, pageLimit, includeCurrentChild, pagingForward, out hasMoreItemsBefore, out hasMoreItemsAfter);
		checked
		{
			if (terms.Count < pageLimit && hasMoreItemsAfter)
			{
				terms = termSetItem.GetTerms(Guid.Empty, pageLimit, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
			}
			else if (terms.Count < pageLimit && pagingForward && hasMoreItemsBefore)
			{
				TermCollection terms2 = termSetItem.GetTerms(currentChildGuid, pageLimit - terms.Count, !includeCurrentChild, pagingforward: false, out hasMoreItemsBefore, out hasMoreItemsAfter);
				terms.InternalCollection.InsertRange(0, terms2);
				hasMoreItemsAfter = false;
			}
			list = BuildTermList(terms, includeDeprecated, hasMoreItemsBefore, hasMoreItemsAfter);
			Guid empty = Guid.Empty;
			bool flag = false;
			while (terms.Count > 0 && list.Count == 1)
			{
				empty = terms[terms.Count - 1].Id;
				if (!pagingForward && !hasMoreItemsBefore)
				{
					if (flag)
					{
						break;
					}
					pagingForward = true;
					flag = true;
				}
				else if (pagingForward && !hasMoreItemsAfter)
				{
					if (flag)
					{
						break;
					}
					pagingForward = false;
					flag = true;
					empty = terms[0].Id;
				}
				terms = termSetItem.GetTerms(empty, pageLimit, includingCurrentNode: false, pagingForward, out hasMoreItemsBefore, out hasMoreItemsAfter);
				if (flag)
				{
					if (pagingForward)
					{
						hasMoreItemsBefore = false;
					}
					else
					{
						hasMoreItemsAfter = false;
					}
				}
				else if (pagingForward && currentChildGuid == Guid.Empty)
				{
					hasMoreItemsBefore = false;
				}
				list = BuildTermList(terms, includeDeprecated, hasMoreItemsBefore, hasMoreItemsAfter);
			}
			return list;
		}
	}

	private static List<TermStoreGenericObject> BuildTermList(TermCollection terms, bool includeDeprecated, bool hasMoreItemBefore, bool hasMoreItemAfter)
	{
		List<TermStoreGenericObject> list = new List<TermStoreGenericObject>();
		TermStoreGenericObject termStoreGenericObject = new TermStoreGenericObject();
		termStoreGenericObject.Hb = hasMoreItemBefore;
		termStoreGenericObject.Ha = hasMoreItemAfter;
		list.Add(termStoreGenericObject);
		foreach (Term term in terms)
		{
			if (includeDeprecated || !term.IsDeprecated)
			{
				list.Add(new TermStoreGenericObject(term, isOrphane: false));
			}
		}
		return list;
	}

	private static void GetSuggestionsFromXmlForTerm(IDataReader dataReader, int lcid, Dictionary<Guid, bool> foundItems, Dictionary<int, SuggestionReturnObject> suggestionDictionary, bool isIncludePathData, bool trimDeprecated)
	{
		Guid guid = dataReader.GetGuid("a9");
		if (!foundItems.ContainsKey(guid) && (!dataReader.GetBoolean("a21") || !trimDeprecated))
		{
			SuggestionReturnObject suggestionReturnObject = new SuggestionReturnObject();
			suggestionReturnObject.IsSynonym = false;
			suggestionReturnObject.InternalId = dataReader.GetInt("a6");
			suggestionReturnObject.UniqueId = guid;
			suggestionReturnObject.Lcid = lcid;
			if (!isIncludePathData)
			{
				suggestionReturnObject.Id = guid.ToString();
			}
			if (!suggestionDictionary.ContainsKey(suggestionReturnObject.InternalId))
			{
				suggestionDictionary.Add(suggestionReturnObject.InternalId, suggestionReturnObject);
			}
		}
	}

	private static void GetSuggestionsFromXmlForTermDescription(IDataReader dataReader, Dictionary<int, SuggestionReturnObject> suggestionDictionary, int lcid)
	{
		int key = dataReader.GetInt("a34");
		SuggestionReturnObject value = null;
		suggestionDictionary.TryGetValue(key, out value);
		if (value != null)
		{
			int num = dataReader.GetInt("a33");
			if (num == lcid && !dataReader.IsNull("a11"))
			{
				value.Description = dataReader.GetString("a11");
			}
		}
	}

	private static void GetSuggestionsFromXmlForTermLabel(IDataReader dataReader, Dictionary<int, SuggestionReturnObject> suggestionDictionary, List<int> termIdOrder, string start, bool isSynonym, int lcid, int defaultLcid)
	{
		int num = dataReader.GetInt("a34");
		termIdOrder.Add(num);
		SuggestionReturnObject value = null;
		suggestionDictionary.TryGetValue(num, out value);
		if (!(value != null))
		{
			return;
		}
		int num2 = dataReader.GetInt("a33");
		bool flag = false;
		if (!dataReader.IsNull("a31"))
		{
			flag = dataReader.GetBoolean("a31");
		}
		if (lcid != num2 && num2 != defaultLcid)
		{
			return;
		}
		string text = dataReader.GetString("a32");
		if (flag)
		{
			if (num2 == lcid)
			{
				value.DefaultLabelLcid = lcid;
			}
			else if (num2 == defaultLcid && value.DefaultLabelLcid != lcid)
			{
				value.DefaultLabelLcid = defaultLcid;
			}
			else
			{
				if (!string.IsNullOrEmpty(value.DefaultLabel))
				{
					return;
				}
				value.DefaultLabelLcid = num2;
			}
			value.DefaultLabel = text;
			if (value.HasDefaultCompletion)
			{
				value.Starts.RemoveAt(0);
				value.Completions.RemoveAt(0);
				value.HasDefaultCompletion = false;
			}
		}
		else if (lcid == num2)
		{
			if (string.IsNullOrEmpty(value.Synonyms))
			{
				value.Synonyms += text;
			}
			else
			{
				SuggestionReturnObject suggestionReturnObject = value;
				suggestionReturnObject.Synonyms = suggestionReturnObject.Synonyms + "; " + text;
			}
		}
		string text2 = string.Empty;
		if (isSynonym)
		{
			if (text.StartsWith(start, ignoreCase: true, new CultureInfo(num2)))
			{
				text2 = text;
			}
		}
		else if (flag)
		{
			text2 = text;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			if (flag)
			{
				value.Starts.Insert(0, text2.Substring(0, start.Length));
				value.Completions.Insert(0, text2.Substring(start.Length));
				value.HasDefaultCompletion = true;
			}
			else
			{
				value.Starts.Add(text2.Substring(0, start.Length));
				value.Completions.Add(text2.Substring(start.Length));
				value.IsSynonym = true;
			}
		}
	}

	private static void GetSuggestionsFromXmlForTermSetMembership(TermStore termStore, int lcid, IDataReader dataReader, Dictionary<int, SuggestionReturnObject> suggestionDictionary, Dictionary<int, SharedTermSet> termSetsDictionary, string start, bool currentFoundKeywordTerm, bool isSpanTermSets, TermSet termsetScope, bool isIncludePathData, bool trimUnavailable, bool excludeKeyword, bool isDefaultKeywordsTermStore, bool isAddTerms, Guid excludedTermset, out bool foundKeywordTerm, int siteGroupId)
	{
		foundKeywordTerm = currentFoundKeywordTerm;
		int key = dataReader.GetInt("a34");
		SharedTermSet value = null;
		int num = dataReader.GetInt("a24");
		if (termsetScope != null && termsetScope.InternalId == num)
		{
			value = termsetScope.SharedTermSet;
		}
		else if (termsetScope == null)
		{
			termSetsDictionary.TryGetValue(num, out value);
		}
		if (value == null)
		{
			return;
		}
		if (((excludeKeyword && value.Type == TermSetType.Keyword) || value.UniqueId == excludedTermset) && suggestionDictionary.ContainsKey(key))
		{
			suggestionDictionary.Remove(key);
		}
		SuggestionReturnObject value2 = null;
		suggestionDictionary.TryGetValue(key, out value2);
		if (value2 != null && UseThisMembership(dataReader, value2, trimUnavailable, value, termStore, siteGroupId))
		{
			if (isIncludePathData)
			{
				value2.Id = dataReader.GetString("a71");
			}
			string allNames = dataReader.GetString("a42");
			string name = SharedTermSet.GetName(allNames, lcid, termStore.DefaultLanguage);
			string currentFullPath = GetCurrentFullPath(dataReader, name);
			if (isSpanTermSets)
			{
				value2.PathsList.Add(currentFullPath.ToString());
			}
			else
			{
				value2.PathsList = new List<string>();
				value2.PathsList.Add(currentFullPath.ToString());
			}
			if (value != null)
			{
				value2.TermSetId = value.UniqueId;
			}
			value2.IsKeyword = isDefaultKeywordsTermStore && value != null && value.Type == TermSetType.Keyword;
			if (isAddTerms && !foundKeywordTerm && isDefaultKeywordsTermStore && string.Equals(start, value2.DefaultLabel, StringComparison.CurrentCultureIgnoreCase) && value != null && value.Type == TermSetType.Keyword)
			{
				foundKeywordTerm = true;
			}
		}
	}

	private static bool UseThisMembership(IDataReader dataReader, SuggestionReturnObject suggestion, bool trimUnavailable, SharedTermSet sharedTermSet, TermStore termStore, int siteGroupId)
	{
		bool flag = false;
		if (suggestion != null && dataReader != null && termStore != null && sharedTermSet != null)
		{
			if (trimUnavailable)
			{
				bool flag2 = sharedTermSet.IsAvailableForTagging & dataReader.GetBoolean("a17");
				if (flag2)
				{
					suggestion.IsAvailableForTagging = true;
				}
				flag = flag2;
			}
			else
			{
				flag = true;
				if (termStore.IsFromTermStoreManagerUI)
				{
					SharedGroup sharedGroup = termStore.ObjectManager.GetGroup(sharedTermSet.GroupId);
					if (sharedGroup != null)
					{
						Group obj = Group.CreateGroup(sharedGroup, termStore);
						TaxonomyRights effectivePermissions = obj.GetEffectivePermissions();
						if (effectivePermissions == TaxonomyRights.None && !sharedTermSet.IsAvailableForTagging)
						{
							flag = false;
						}
					}
				}
			}
			if (flag && suggestion.TermSetId != Guid.Empty)
			{
				if (suggestion.PathsList.Count == 1)
				{
					SharedTermSet termSet = termStore.ObjectManager.GetTermSet(suggestion.TermSetId);
					if (termSet != null)
					{
						SharedGroup sharedGroup2 = termStore.ObjectManager.GetGroup(termSet.GroupId);
						if (sharedGroup2 != null && sharedGroup2.Id != siteGroupId && sharedGroup2.Type == GroupType.SiteCollectionGroup)
						{
							suggestion.PathsList.RemoveAt(0);
						}
					}
				}
				SharedGroup sharedGroup3 = termStore.ObjectManager.GetGroup(sharedTermSet.GroupId);
				if (sharedGroup3 != null && sharedGroup3.Id != siteGroupId && sharedGroup3.Type == GroupType.SiteCollectionGroup)
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	private static string GetCurrentFullPath(IDataReader dataReader, string termSetName)
	{
		string fullPathWithIds = null;
		if (!dataReader.IsNull("a40"))
		{
			fullPathWithIds = dataReader.GetString("a40");
		}
		return GetFullPath(termSetName, fullPathWithIds);
	}

	private static string GetFullPath(string termSetName, string fullPathWithIds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		stringBuilder.Append(termSetName);
		if (fullPathWithIds.Length > 0)
		{
			stringBuilder.Append(':');
		}
		if (!string.IsNullOrEmpty(fullPathWithIds))
		{
			int num = fullPathWithIds.LastIndexOf(';');
			if (num > 0)
			{
				fullPathWithIds = fullPathWithIds.Substring(0, num);
				stringBuilder.Append(fullPathWithIds.Replace(';', ':'));
			}
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	private static void GetSuggestionsFromXml(TermStore termStore, List<SuggestionReturnObject> suggestions, Dictionary<Guid, bool> foundItems, out bool foundKeywordTerm, string xmlResult, int lcid, string start, bool isSpanTermSets, TermSet termsetScope, bool isIncludePathData, bool isSynonym, bool trimUnavailable, bool trimDeprecated, bool excludeKeyword, bool isDefaultKeywordsTermStore, bool isAddTerms, Guid excludedTermset, int resultCollectionSize)
	{
		Dictionary<int, SuggestionReturnObject> dictionary = new Dictionary<int, SuggestionReturnObject>();
		List<int> list = new List<int>();
		foundKeywordTerm = false;
		int siteGroupId = -1;
		if (termStore.IsFromTermStoreManagerUI)
		{
			SPSite siteOrNull = termStore.Session.Context.SiteOrNull;
			if (siteOrNull != null)
			{
				Group siteCollectionGroup = termStore.GetSiteCollectionGroup(siteOrNull, createIfMissing: false);
				if (siteCollectionGroup != null)
				{
					siteGroupId = siteCollectionGroup.InternalId;
				}
			}
		}
		using (IDataReader dataReader = new XmlDataReader(xmlResult))
		{
			Dictionary<int, SharedTermSet> dictionary2 = new Dictionary<int, SharedTermSet>();
			while (true)
			{
				if (dataReader.Read())
				{
					string localName = dataReader.LocalName;
					if (localName.Equals("TS", StringComparison.OrdinalIgnoreCase))
					{
						SharedTermSet sharedTermSet = new SharedTermSet(dataReader);
						if (!dictionary2.ContainsKey(sharedTermSet.Id))
						{
							dictionary2.Add(sharedTermSet.Id, sharedTermSet);
						}
					}
					else if (localName.Equals("T", StringComparison.OrdinalIgnoreCase))
					{
						GetSuggestionsFromXmlForTerm(dataReader, lcid, foundItems, dictionary, isIncludePathData, trimDeprecated);
					}
					else if (localName.Equals("TL", StringComparison.OrdinalIgnoreCase))
					{
						GetSuggestionsFromXmlForTermLabel(dataReader, dictionary, list, start, isSynonym, lcid, termStore.DefaultLanguage);
					}
					else if (localName.Equals("TD", StringComparison.OrdinalIgnoreCase))
					{
						GetSuggestionsFromXmlForTermDescription(dataReader, dictionary, lcid);
					}
					else if (localName.Equals("TM", StringComparison.OrdinalIgnoreCase))
					{
						GetSuggestionsFromXmlForTermSetMembership(termStore, lcid, dataReader, dictionary, dictionary2, start, foundKeywordTerm, isSpanTermSets, termsetScope, isIncludePathData, trimUnavailable, excludeKeyword, isDefaultKeywordsTermStore, isAddTerms, excludedTermset, out foundKeywordTerm, siteGroupId);
					}
				}
				else if (!dataReader.NextResult())
				{
					break;
				}
			}
		}
		int num = 0;
		foreach (int item in list)
		{
			if (num < resultCollectionSize)
			{
				SuggestionReturnObject value = null;
				dictionary.TryGetValue(item, out value);
				if (value != null && !foundItems.ContainsKey(value.UniqueId) && (!trimUnavailable || value.IsAvailableForTagging) && value.PathsList.Count > 0)
				{
					value.ApplyPaths(value.PathsList);
					suggestions.Add(value);
					foundItems.Add(value.UniqueId, value: true);
					num = checked(num + 1);
				}
				continue;
			}
			break;
		}
	}
}
