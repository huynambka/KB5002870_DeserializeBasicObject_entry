using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Keywords;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class KeywordHelper : AdminOMHelperBase
{
	private KeywordCollection _keywordCollection;

	private SearchAdminException _helperExceptionMap = SearchAdminException.FSAdmin_Exception_NoException;

	private string _synonymExceptionMessage;

	private string _oneWaySynonymMessage = "";

	private string _twoWaySynonymMessage = "";

	private int trucateLength = 40;

	private string keywordPhrase = string.Empty;

	private string synonymOneWay = string.Empty;

	private string synonymTwoWay = string.Empty;

	private string keywordDefinition = string.Empty;

	private string newTitle = string.Empty;

	private Dictionary<string, Keyword> _keywordMap = new Dictionary<string, Keyword>();

	internal string OneWaySynonymMessage
	{
		get
		{
			return _oneWaySynonymMessage;
		}
		set
		{
			_oneWaySynonymMessage = value;
		}
	}

	internal string TwoWaySynonymMessage => _twoWaySynonymMessage;

	internal string SynonymExceptionMessage
	{
		get
		{
			return _synonymExceptionMessage;
		}
		set
		{
			_synonymExceptionMessage = value;
		}
	}

	internal SearchAdminException HelperExceptionMap
	{
		get
		{
			return _helperExceptionMap;
		}
		set
		{
			_helperExceptionMap = value;
		}
	}

	internal string OneWaySynonyms
	{
		get
		{
			SetSynonyms();
			return synonymOneWay;
		}
		set
		{
			synonymOneWay = value;
		}
	}

	internal string TwoWaySynonyms
	{
		get
		{
			SetSynonyms();
			return synonymTwoWay;
		}
		set
		{
			synonymTwoWay = value;
		}
	}

	internal ArrayList OneWaySynonymArray => GetSynonymsForKeyword((SynonymExpansionType)0);

	internal ArrayList TwoWaySynonymArray => GetSynonymsForKeyword((SynonymExpansionType)1);

	internal string Title
	{
		get
		{
			return keywordPhrase;
		}
		set
		{
			_keywordMap.Remove(keywordPhrase);
			keywordPhrase = value;
			_keywordCollection = null;
		}
	}

	internal string Definition
	{
		get
		{
			return Key.Definition;
		}
		set
		{
			keywordDefinition = value;
		}
	}

	internal string NewTitle
	{
		get
		{
			return newTitle;
		}
		set
		{
			newTitle = value;
		}
	}

	internal bool IsExists => GetKeyword(Title) != null;

	private KeywordCollection KeywordsCollection
	{
		get
		{
			try
			{
				if (_keywordCollection == null)
				{
					_keywordCollection = _searchSettingsGroup.Keywords;
				}
				if (_keywordCollection == null)
				{
					_helperExceptionMap = SearchAdminException.FSAdmin_Exception_FailedGetKeywordList;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1684813877u, ULSCat.msoulscat_SEARCH_Admin, ex);
				throw;
			}
			return _keywordCollection;
		}
	}

	protected Keyword Key => GetKeyword(Title);

	internal KeywordHelper(string siteId)
		: base(siteId)
	{
	}

	internal KeywordHelper()
	{
	}

	internal KeywordHelper(string siteId, SPServiceContext ServiceContext)
		: base(siteId, ServiceContext)
	{
	}

	internal KeywordHelper(string keywordTitle, string keywordDefinition, string oneWaySynonyms, string twoWaySynonyms)
	{
		keywordPhrase = keywordTitle;
		this.keywordDefinition = keywordDefinition;
		synonymOneWay = oneWaySynonyms;
		synonymTwoWay = twoWaySynonyms;
	}

	internal List<ContextualKeyword> KeywordManagementList(string searchValue, int offset, int pageSize, string sortField, SortDirection sortDirection, ref int totalRecords)
	{
		IEnumerator<Keyword> keywordsEnumerator = GetKeywordsEnumerator(searchValue, offset, pageSize, sortField, sortDirection);
		totalRecords = ((ICollection<Keyword>)_searchSettingsGroup.GetKeywords(searchValue)).Count;
		searchValue = ((searchValue == null) ? "" : searchValue);
		List<ContextualKeyword> list = new List<ContextualKeyword>();
		_keywordMap.Clear();
		while (keywordsEnumerator.MoveNext())
		{
			Keyword current = keywordsEnumerator.Current;
			_keywordMap.Add(current.Term, current);
			string text = ((current.Term.Length > trucateLength) ? (current.Term.Substring(0, trucateLength) + "....") : current.Term);
			string text2 = "";
			foreach (Synonym item2 in (IEnumerable<Synonym>)current.Synonyms)
			{
				text2 = ((!string.IsNullOrEmpty(text2)) ? (text2 + ";" + ((Describable)item2).Name) : (text2 + ((Describable)item2).Name));
				if (text2.Length > trucateLength)
				{
					text2 += "..........";
					break;
				}
			}
			string synonyms = text2;
			int count = ((ICollection<FeaturedContent>)current.FeaturedContent).Count;
			int promotionCount = current.Promotions.PromotionCount;
			int demotionCount = current.Promotions.DemotionCount;
			int count2 = ((ICollection<BestBet>)current.BestBets).Count;
			DateTime lastChanged = ((Identifiable)current).LastChanged;
			ContextualKeyword item = new ContextualKeyword(text, synonyms, count, count2, promotionCount, demotionCount, lastChanged, SPHttpUtility.UrlKeyValueEncode(current.Term), SPHttpUtility.UrlKeyValueEncode("~"), SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			list.Add(item);
		}
		return list;
	}

	internal List<ContextualKeyword> KeywordManagementList(string searchValue, int offset, int pageSize, string sortField, SortDirection sortDirection, ref int totalRecords, string[] userContexts)
	{
		string text = string.Empty;
		List<ContextualKeyword> list = new List<ContextualKeyword>();
		Dictionary<Keyword, IList<SearchSetting>> dictionary = new Dictionary<Keyword, IList<SearchSetting>>();
		foreach (string text2 in userContexts)
		{
			text += ((text.Length > 0) ? ";" : "");
			text += text2;
			Context val = _searchSettingsGroup.Contexts[text2];
			if (val == null)
			{
				continue;
			}
			ICollection<SearchSetting> searchSettings = val.SearchSettings;
			foreach (SearchSetting item2 in searchSettings)
			{
				if (dictionary.ContainsKey(item2.Keyword))
				{
					dictionary[item2.Keyword].Add(item2);
				}
				else if (!dictionary.ContainsValue(new List<SearchSetting> { item2 }))
				{
					dictionary.Add(item2.Keyword, new List<SearchSetting> { item2 });
				}
			}
		}
		totalRecords = dictionary.Count;
		IEnumerator<Keyword> keywordPagedResult = GetKeywordPagedResult(offset, pageSize, (KeywordSortField)(string.Equals(sortField, "Changed", StringComparison.OrdinalIgnoreCase) ? 1 : 0), sortDirection, dictionary);
		_keywordMap.Clear();
		while (keywordPagedResult.MoveNext())
		{
			Keyword current2 = keywordPagedResult.Current;
			_keywordMap.Add(current2.Term, current2);
			if (ISFiltered(current2, dictionary, searchValue))
			{
				continue;
			}
			string text3 = ((current2.Term.Length > trucateLength) ? (current2.Term.Substring(0, trucateLength) + "....") : current2.Term);
			string text4 = "";
			IList<Synonym> settingsOfType = GetSettingsOfType<Synonym>(keywordPagedResult.Current, dictionary);
			foreach (Synonym item3 in settingsOfType)
			{
				text4 = ((!string.IsNullOrEmpty(text4)) ? (text4 + ";" + ((Describable)item3).Name) : (text4 + ((Describable)item3).Name));
				if (text4.Length > trucateLength)
				{
					text4 += "..........";
					break;
				}
			}
			string synonyms = text4;
			int featuredContent = GetSettingsOfType<FeaturedContent>(keywordPagedResult.Current, dictionary).Distinct().Count();
			int rankPromotion = GetSettingsOfType<Promotion>(keywordPagedResult.Current, dictionary).Distinct().Count((Promotion p) => p.BoostValue == SearchAdminConstants.KEYWORD_BOOST_VALUE);
			int demotions = GetSettingsOfType<Promotion>(keywordPagedResult.Current, dictionary).Distinct().Count((Promotion p) => p.BoostValue == SearchAdminConstants.KEYWORD_DEMOTION_VALUE);
			int bestBets = GetSettingsOfType<BestBet>(keywordPagedResult.Current, dictionary).Distinct().Count();
			DateTime lastChanged = ((Identifiable)current2).LastChanged;
			ContextualKeyword item = new ContextualKeyword(text3, synonyms, featuredContent, bestBets, rankPromotion, demotions, lastChanged, SPHttpUtility.UrlKeyValueEncode(current2.Term), SPHttpUtility.UrlKeyValueEncode(text), SPHttpUtility.EcmaScriptStringLiteralEncode(text3));
			list.Add(item);
		}
		return list;
	}

	private static IEnumerator<Keyword> GetKeywordPagedResult(int offset, int count, KeywordSortField sortField, SortDirection direction, IEnumerable<KeyValuePair<Keyword, IList<SearchSetting>>> map)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IOrderedEnumerable<KeyValuePair<Keyword, IList<SearchSetting>>> source = (direction.Equals(SortDirection.Ascending) ? (((int)sortField != 0) ? map.OrderBy((KeyValuePair<Keyword, IList<SearchSetting>> entry) => ((Identifiable)entry.Key).LastChanged) : map.OrderBy((KeyValuePair<Keyword, IList<SearchSetting>> entry) => entry.Key.Term)) : (((int)sortField != 0) ? map.OrderByDescending((KeyValuePair<Keyword, IList<SearchSetting>> entry) => ((Identifiable)entry.Key).LastChanged) : map.OrderByDescending((KeyValuePair<Keyword, IList<SearchSetting>> entry) => entry.Key.Term)));
		return (from s in source.Skip(offset).Take(count)
			select s.Key).GetEnumerator();
	}

	private static IList<T> GetSettingsOfType<T>(Keyword keyword, IEnumerable<KeyValuePair<Keyword, IList<SearchSetting>>> map)
	{
		IList<T> list = new List<T>();
		foreach (SearchSetting item in map.Single((KeyValuePair<Keyword, IList<SearchSetting>> x) => ((object)x.Key).Equals((object)keyword)).Value)
		{
			if (item is T)
			{
				list.Add((T)(object)item);
			}
		}
		return list;
	}

	private static bool ISFiltered(Keyword keyword, IEnumerable<KeyValuePair<Keyword, IList<SearchSetting>>> map, string searchValue)
	{
		bool result = true;
		if (string.IsNullOrEmpty(searchValue))
		{
			result = false;
		}
		else if (keyword.Term.Contains(searchValue))
		{
			result = false;
		}
		else
		{
			IList<Synonym> settingsOfType = GetSettingsOfType<Synonym>(keyword, map);
			foreach (Synonym item in settingsOfType)
			{
				if (!((Describable)item).Name.Contains(searchValue))
				{
					continue;
				}
				result = false;
				goto IL_0151;
			}
			IEnumerable<BestBet> enumerable = GetSettingsOfType<BestBet>(keyword, map).Distinct();
			foreach (BestBet item2 in enumerable)
			{
				if (!((Describable)item2).Name.Contains(searchValue))
				{
					continue;
				}
				result = false;
				goto IL_0151;
			}
			IEnumerable<FeaturedContent> enumerable2 = GetSettingsOfType<FeaturedContent>(keyword, map).Distinct();
			foreach (FeaturedContent item3 in enumerable2)
			{
				if (!((Describable)item3).Name.Contains(searchValue))
				{
					continue;
				}
				result = false;
				goto IL_0151;
			}
			IEnumerable<Promotion> enumerable3 = GetSettingsOfType<Promotion>(keyword, map).Distinct();
			foreach (Promotion item4 in enumerable3)
			{
				if (((Describable)item4).Name.Contains(searchValue))
				{
					result = false;
					break;
				}
			}
		}
		goto IL_0151;
		IL_0151:
		return result;
	}

	protected IEnumerator<Keyword> GetKeywordsEnumerator(string searchValue, int offset, int pageSize, string sortField, SortDirection sortDirection)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SortDirection val = (SortDirection)0;
			if (sortDirection.ToString().CompareTo(((object)(SortDirection)1).ToString()) == 0)
			{
				val = (SortDirection)1;
			}
			if (sortField.CompareTo("Keyword") == 0)
			{
				return _searchSettingsGroup.GetKeywords(searchValue).GetEnumerator((KeywordSortField)0, val, offset, pageSize);
			}
			if (sortField.CompareTo("Changed") == 0)
			{
				return _searchSettingsGroup.GetKeywords(searchValue).GetEnumerator((KeywordSortField)1, val, offset, pageSize);
			}
			return _searchSettingsGroup.GetKeywords(searchValue).GetEnumerator((KeywordSortField)1, val, offset, pageSize);
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813878u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	protected Keyword GetKeyword(string keywordText)
	{
		if (string.IsNullOrEmpty(keywordText))
		{
			return null;
		}
		try
		{
			if (_keywordMap.ContainsKey(keywordText))
			{
				return _keywordMap[keywordText];
			}
			if (KeywordsCollection.ContainsKeyword(keywordText))
			{
				_keywordMap.Add(keywordText, KeywordsCollection[keywordText]);
				return _keywordMap[keywordText];
			}
			_helperExceptionMap = SearchAdminException.FSAdmin_Exception_FailedGetKeyword;
			return null;
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813879u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	private void SetSynonyms()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		synonymOneWay = string.Empty;
		synonymTwoWay = string.Empty;
		foreach (Synonym item in (IEnumerable<Synonym>)Key.Synonyms)
		{
			if ((int)item.ExpansionType == 0)
			{
				synonymOneWay += (string.IsNullOrEmpty(synonymOneWay) ? item.Term : (";" + item.Term));
			}
			else
			{
				synonymTwoWay += (string.IsNullOrEmpty(synonymTwoWay) ? item.Term : (";" + item.Term));
			}
		}
	}

	private Keyword AddKeyword(string keywordText, Mode mode)
	{
		//IL_00a0: Expected O, but got Unknown
		Keyword result = null;
		try
		{
			if (mode == Mode.Add)
			{
				if (!KeywordsCollection.ContainsKeyword(keywordText))
				{
					result = KeywordsCollection.AddKeyword(keywordText);
				}
				else
				{
					_helperExceptionMap = SearchAdminException.FSAdmin_Exception_KeywordExists;
					OneWaySynonymMessage = string.Format(CultureInfo.InvariantCulture, _helperExceptionMap.KeywordExceptionToString(), new object[1] { HttpEncodingUtility.HtmlAttributeEncode(keywordText) });
					OneWaySynonymMessage += string.Format(CultureInfo.InvariantCulture, SearchAdminConstants.KEYWORD_EXCEPTION, new object[1] { SPHttpUtility.UrlKeyValueEncode(keywordText) });
				}
			}
			else
			{
				result = Key;
			}
		}
		catch (AdminException ex)
		{
			AdminException ex2 = ex;
			if (ex2.ErrorCode.Equals("e303", StringComparison.OrdinalIgnoreCase))
			{
				_helperExceptionMap = SearchAdminException.FSAdmin_Exception_KeywordExists;
				OneWaySynonymMessage = string.Format(CultureInfo.InvariantCulture, _helperExceptionMap.KeywordExceptionToString(), new object[1] { HttpEncodingUtility.HtmlAttributeEncode(keywordText) });
				OneWaySynonymMessage += string.Format(CultureInfo.InvariantCulture, SearchAdminConstants.KEYWORD_EXCEPTION, new object[1] { SPHttpUtility.UrlKeyValueEncode(ex2.MessageValues[1]) });
			}
		}
		catch (Exception ex3)
		{
			_helperExceptionMap = SearchAdminException.FSAdmin_Exception_FailedGetKeyword;
			ULS.SendExceptionTag(1684813880u, ULSCat.msoulscat_SEARCH_Admin, ex3);
			throw;
		}
		return result;
	}

	private bool UpdateKeyword(Mode mode, string keywordText, string newKeywordText, string oneWaySynonym, string twoWaySynonym, string definition)
	{
		bool result = true;
		try
		{
			Keyword val = null;
			val = AddKeyword(keywordText, mode);
			if (val == null)
			{
				result = false;
			}
			else
			{
				if (!KeywordsCollection.ContainsKeyword(newKeywordText) && keywordText != newKeywordText)
				{
					val.Term = newKeywordText;
					keywordPhrase = NewTitle;
				}
				else if (keywordText != newKeywordText)
				{
					_helperExceptionMap = SearchAdminException.FSAdmin_Exception_KeywordExists;
					OneWaySynonymMessage = string.Format(CultureInfo.InvariantCulture, _helperExceptionMap.KeywordExceptionToString(), new object[1] { HttpEncodingUtility.HtmlAttributeEncode(keywordText) });
					OneWaySynonymMessage += string.Format(CultureInfo.InvariantCulture, SearchAdminConstants.KEYWORD_EXCEPTION, new object[1] { SPHttpUtility.UrlKeyValueEncode(keywordText) });
					return false;
				}
				val.Definition = definition;
				if (!SaveSynonyms(val, twoWaySynonym, (SynonymExpansionType)1))
				{
					result = false;
					return false;
				}
				if (!SaveSynonyms(val, oneWaySynonym, (SynonymExpansionType)0))
				{
					result = false;
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813881u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return result;
	}

	private bool SaveKeyword(Mode mode, string keywordText, string oneWaySynonym, string twoWaySynonym, string definition)
	{
		bool result = true;
		try
		{
			Keyword val = null;
			val = AddKeyword(keywordText, mode);
			if (val == null)
			{
				result = false;
			}
			else
			{
				if (!string.IsNullOrEmpty(definition))
				{
					val.Definition = definition;
				}
				if (!SaveSynonyms(val, twoWaySynonym, (SynonymExpansionType)1))
				{
					result = false;
					_keywordCollection.RemoveKeyword(keywordText);
					return false;
				}
				if (!SaveSynonyms(val, oneWaySynonym, (SynonymExpansionType)0))
				{
					result = false;
					_keywordCollection.RemoveKeyword(keywordText);
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813921u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return result;
	}

	private bool SaveSynonyms(Keyword keyword, string synonyms, SynonymExpansionType synonymType)
	{
		//IL_007b: Expected O, but got Unknown
		//IL_0213: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		try
		{
			SynonymCollection synonyms2 = keyword.Synonyms;
			string[] array = synonyms.Split(';');
			_oneWaySynonymMessage = "";
			_twoWaySynonymMessage = "";
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]) || SynonymExists(synonyms2, array[i].Trim(), synonymType))
				{
					continue;
				}
				if ((int)synonymType == 0)
				{
					try
					{
						synonyms2.AddSynonym(array[i].Trim(), (SynonymExpansionType)0);
					}
					catch (AdminException ex)
					{
						AdminException ex2 = ex;
						if (ex2.ErrorCode.Equals("e316", StringComparison.OrdinalIgnoreCase))
						{
							_oneWaySynonymMessage = _oneWaySynonymMessage + string.Format(CultureInfo.InvariantCulture, _synonymExceptionMessage, new object[2]
							{
								SPHttpUtility.HtmlEncode(array[i].Trim()) + " ",
								""
							}) + string.Format(CultureInfo.InvariantCulture, SearchAdminConstants.KEYWORD_EXCEPTION, new object[1] { SPHttpUtility.UrlKeyValueEncode(ex2.MessageValues[1]) });
						}
						else if (ex2.ErrorCode.Equals("e308", StringComparison.OrdinalIgnoreCase))
						{
							_oneWaySynonymMessage = _oneWaySynonymMessage + string.Format(CultureInfo.InvariantCulture, _synonymExceptionMessage, new object[2]
							{
								SPHttpUtility.HtmlEncode(array[i].Trim()) + " ",
								""
							}) + string.Format(CultureInfo.InvariantCulture, SearchAdminConstants.KEYWORD_EXCEPTION, new object[1] { SPHttpUtility.UrlKeyValueEncode(ex2.MessageValues[0]) });
						}
						else
						{
							_oneWaySynonymMessage += string.Format(CultureInfo.InvariantCulture, _synonymExceptionMessage, new object[2]
							{
								SPHttpUtility.HtmlEncode(array[i].Trim()) + " ",
								""
							});
						}
						_helperExceptionMap = SearchAdminException.FSAdmin_Exception_OneWaySynonym;
						flag = false;
						break;
					}
					continue;
				}
				try
				{
					synonyms2.AddSynonym(array[i].Trim(), (SynonymExpansionType)1);
				}
				catch (AdminException ex3)
				{
					AdminException ex4 = ex3;
					if (ex4.ErrorCode.Equals("e316", StringComparison.OrdinalIgnoreCase))
					{
						_twoWaySynonymMessage = _twoWaySynonymMessage + string.Format(CultureInfo.InvariantCulture, _synonymExceptionMessage, new object[2]
						{
							SPHttpUtility.HtmlEncode(array[i].Trim()) + " ",
							""
						}) + string.Format(CultureInfo.InvariantCulture, SearchAdminConstants.KEYWORD_EXCEPTION, new object[1] { SPHttpUtility.UrlKeyValueEncode(ex4.MessageValues[1]) });
					}
					else if (ex4.ErrorCode.Equals("e308", StringComparison.OrdinalIgnoreCase))
					{
						_twoWaySynonymMessage = _twoWaySynonymMessage + string.Format(CultureInfo.InvariantCulture, _synonymExceptionMessage, new object[2]
						{
							SPHttpUtility.HtmlEncode(array[i].Trim()) + " ",
							""
						}) + string.Format(CultureInfo.InvariantCulture, SearchAdminConstants.KEYWORD_EXCEPTION, new object[1] { SPHttpUtility.UrlKeyValueEncode(ex4.MessageValues[0]) });
					}
					else
					{
						_twoWaySynonymMessage += string.Format(CultureInfo.InvariantCulture, _synonymExceptionMessage, new object[2]
						{
							SPHttpUtility.HtmlEncode(array[i].Trim()) + " ",
							""
						});
					}
					_helperExceptionMap = SearchAdminException.FSAdmin_Exception_TwoWaySynonym;
					flag = false;
					break;
				}
			}
			if (flag)
			{
				foreach (Synonym synonym in (IEnumerable<Synonym>)synonyms2)
				{
					if (synonym.ExpansionType == synonymType && !Array.Exists(array, (string totest) => synonym.Term.Equals(totest.Trim(), StringComparison.OrdinalIgnoreCase)))
					{
						synonyms2.RemoveSynonym(synonym.Term);
					}
				}
			}
		}
		catch (Exception ex5)
		{
			if (ex5 is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813922u, ULSCat.msoulscat_SEARCH_Admin, ex5);
			throw;
		}
		return flag;
	}

	private static bool SynonymExists(SynonymCollection coll, string synonymTerm, SynonymExpansionType expansionType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (coll.ContainsSynonym(synonymTerm))
		{
			if (expansionType != coll[synonymTerm].ExpansionType)
			{
				coll.RemoveSynonym(synonymTerm);
				return false;
			}
			return true;
		}
		return false;
	}

	internal bool Save()
	{
		return SaveKeyword(Mode.Add, keywordPhrase.Trim(), synonymOneWay.Trim(), synonymTwoWay.Trim(), keywordDefinition.Trim());
	}

	internal bool Update()
	{
		return UpdateKeyword(Mode.Edit, keywordPhrase.Trim(), newTitle.Trim(), synonymOneWay.Trim(), synonymTwoWay.Trim(), keywordDefinition.Trim());
	}

	internal bool Delete()
	{
		bool result = false;
		if (IsExists)
		{
			Keyword key = Key;
			_keywordMap.Remove(key.Term);
			if (((ICollection<Keyword>)KeywordsCollection).Remove(key))
			{
				_keywordCollection = null;
				result = true;
			}
		}
		return result;
	}

	internal bool DeleteKeywordChild(ChildType child, string childTitle)
	{
		bool result = false;
		if (IsExists && !string.IsNullOrEmpty(childTitle.Trim()))
		{
			try
			{
				switch (child)
				{
				case ChildType.BestBets:
					result = Key.BestBets.ContainsBestBet(childTitle.Trim()) && Key.BestBets.RemoveBestBet(childTitle.Trim());
					break;
				case ChildType.Boosts:
					result = Key.Promotions.ContainsPromotion(childTitle.Trim()) && Key.Promotions.RemovePromotion(childTitle.Trim());
					break;
				case ChildType.Demotions:
					result = Key.Promotions.ContainsPromotion(childTitle.Trim()) && Key.Promotions.RemovePromotion(childTitle.Trim());
					break;
				case ChildType.FeaturedContent:
					result = Key.FeaturedContent.ContainsFeaturedContent(childTitle.Trim()) && Key.FeaturedContent.RemoveFeaturedContent(childTitle.Trim());
					break;
				}
			}
			catch (Exception ex)
			{
				if (ex is AdminException)
				{
					throw;
				}
				ULS.SendExceptionTag(1684813923u, ULSCat.msoulscat_SEARCH_Admin, ex, "<PII childTitle.ToString()>");
				throw;
			}
		}
		return result;
	}

	internal ArrayList GetKeywordChild(ChildType child, int maxRecords, string[] userContexts)
	{
		return child switch
		{
			ChildType.BestBets => GetBestBetsOrder(maxRecords, userContexts), 
			ChildType.Boosts => GetBoostsForKeyword(maxRecords, userContexts), 
			ChildType.Demotions => GetDemotionsForKeyword(maxRecords, userContexts), 
			ChildType.FeaturedContent => GetFeaturedContent(maxRecords, userContexts), 
			_ => new ArrayList(), 
		};
	}

	private ArrayList GetSynonymsForKeyword(SynonymExpansionType expansionType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ArrayList arrayList = new ArrayList();
		try
		{
			SynonymCollection synonyms = GetKeyword(Title).Synonyms;
			foreach (Synonym item in (IEnumerable<Synonym>)synonyms)
			{
				if (item.ExpansionType == expansionType)
				{
					arrayList.Add(((Describable)item).Name);
				}
			}
			return arrayList;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684813924u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	private ArrayList GetFeaturedContent(int maxRecords, string[] contexts)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		try
		{
			if (IsExists)
			{
				IEnumerator<FeaturedContent> enumerator = Key.FeaturedContent.GetEnumerator((FeaturedContentSortField)5, (SortDirection)0);
				while (enumerator.MoveNext())
				{
					if (HasContext((SearchSetting)(object)enumerator.Current, contexts))
					{
						arrayList.Add(((Describable)enumerator.Current).Name);
						if (maxRecords != -1 && num > maxRecords)
						{
							break;
						}
						num++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813925u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return arrayList;
	}

	private ArrayList GetBoostsForKeyword(int maxRecords, string[] contexts)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		try
		{
			if (IsExists)
			{
				IEnumerator<Promotion> promotionEnumerator = Key.Promotions.GetPromotionEnumerator();
				while (promotionEnumerator.MoveNext())
				{
					if (HasContext((SearchSetting)(object)promotionEnumerator.Current, contexts))
					{
						arrayList.Add(((Describable)promotionEnumerator.Current).Name);
						if (maxRecords != -1 && num > maxRecords)
						{
							break;
						}
						num++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813926u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return arrayList;
	}

	private ArrayList GetDemotionsForKeyword(int maxRecords, string[] contexts)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		try
		{
			if (IsExists)
			{
				IEnumerator<Promotion> demotionEnumerator = Key.Promotions.GetDemotionEnumerator();
				while (demotionEnumerator.MoveNext())
				{
					if (HasContext((SearchSetting)(object)demotionEnumerator.Current, contexts))
					{
						arrayList.Add(((Describable)demotionEnumerator.Current).Name);
						if (maxRecords != -1 && num > maxRecords)
						{
							break;
						}
						num++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813927u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return arrayList;
	}

	private ArrayList GetBestBetsOrder(int maxRecords, string[] contexts)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		IEnumerator<BestBet> enumerator = Key.BestBets.GetEnumerator((BestBetSortField)5, (SortDirection)0);
		while (enumerator.MoveNext())
		{
			if (HasContext((SearchSetting)(object)enumerator.Current, contexts))
			{
				arrayList.Add(((Describable)enumerator.Current).Name);
				if (maxRecords != -1 && num > maxRecords)
				{
					break;
				}
				num++;
			}
		}
		return arrayList;
	}

	private static bool HasContext(SearchSetting s, string[] filterContexts)
	{
		if (filterContexts == null || filterContexts.Length == 0)
		{
			return true;
		}
		foreach (Context item in (IEnumerable<Context>)s.Contexts)
		{
			if (filterContexts.Contains(((Describable)item).Name))
			{
				return true;
			}
		}
		return false;
	}

	internal bool UpdateBestBetsOrder(NameValueCollection bestBetsFromPage, ChildType childType)
	{
		if (!IsExists)
		{
			return false;
		}
		int num = 0;
		try
		{
			switch (childType)
			{
			case ChildType.BestBets:
			{
				BestBetCollection bestBets = Key.BestBets;
				for (int j = 0; j < bestBetsFromPage.Count; j++)
				{
					foreach (BestBet item in (IEnumerable<BestBet>)bestBets)
					{
						if (((Describable)item).Name == bestBetsFromPage.GetKey(j))
						{
							((ManagedResult)item).Position = Convert.ToInt16(num);
							num++;
						}
					}
				}
				break;
			}
			case ChildType.FeaturedContent:
			{
				FeaturedContentCollection featuredContent = Key.FeaturedContent;
				for (int i = 0; i < bestBetsFromPage.Count; i++)
				{
					foreach (FeaturedContent item2 in (IEnumerable<FeaturedContent>)featuredContent)
					{
						if (((Describable)item2).Name == bestBetsFromPage.GetKey(i))
						{
							((ManagedResult)item2).Position = Convert.ToInt16(num);
							num++;
						}
					}
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813928u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return true;
	}

	internal bool ValidateDupilcates(string keywordText, string oneWaySynonym, string twoWaySynonym)
	{
		bool result = false;
		string[] array = oneWaySynonym.Split(';');
		string[] array2 = twoWaySynonym.Split(';');
		string[] array3 = array;
		foreach (string text in array3)
		{
			if (text.Equals(keywordText, StringComparison.OrdinalIgnoreCase))
			{
				_helperExceptionMap = SearchAdminException.FSAdmin_Exception_DuplicateKeyword;
				_oneWaySynonymMessage = _oneWaySynonymMessage.Replace("{0}", SPHttpUtility.HtmlEncode(keywordText));
				result = true;
				break;
			}
			string[] array4 = array2;
			int num = 0;
			while (num < array4.Length)
			{
				string text2 = array4[num];
				if (text2.Trim().Equals(keywordText, StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0097;
				}
				if (!text.Trim().Equals(text2.Trim(), StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(text.Trim()))
				{
					num++;
					continue;
				}
				goto IL_00e0;
			}
			continue;
			IL_00e0:
			_helperExceptionMap = SearchAdminException.FSAdmin_Exception_SynonymExists;
			result = true;
			_oneWaySynonymMessage = _oneWaySynonymMessage.Replace("{0}", SPHttpUtility.HtmlEncode(text.Trim()));
			break;
			IL_0097:
			_helperExceptionMap = SearchAdminException.FSAdmin_Exception_DuplicateKeyword;
			_oneWaySynonymMessage = _oneWaySynonymMessage.Replace("{0}", SPHttpUtility.HtmlEncode(keywordText));
			result = true;
			break;
		}
		return result;
	}
}
