using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.Office.Server.Search.Extended.Administration.Facade;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Keywords;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ContextualKeywordManager
{
	private List<ContextualKeyword> listKeywords = new List<ContextualKeyword>();

	private string userContext = string.Empty;

	public List<ContextualKeyword> GetContextualKeywordList => listKeywords;

	public ContextualKeywordManager(KeywordCollection keywordCollection, string FilterColumn, string FilterText, string userContexts)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		userContext = userContexts;
		FilterText = FilterText.ToUpperInvariant();
		if (keywordCollection == null)
		{
			return;
		}
		foreach (Keyword item in (IEnumerable<Keyword>)keywordCollection)
		{
			if (!string.IsNullOrEmpty(FilterText))
			{
				if (string.Equals(FilterText, "1", StringComparison.OrdinalIgnoreCase))
				{
					if (item.Term.ToUpperInvariant().Contains(FilterText))
					{
						AddKeywordToCollection(item);
					}
				}
				else
				{
					if (!(FilterColumn == "2"))
					{
						continue;
					}
					foreach (Synonym item2 in (IEnumerable<BestBet>)item.BestBets)
					{
						Synonym val = item2;
						if (((Describable)val).Name.ToUpperInvariant().Contains(FilterText))
						{
							AddKeywordToCollection(item);
						}
					}
				}
			}
			else
			{
				AddKeywordToCollection(item);
			}
		}
	}

	private void AddKeywordToCollection(Keyword keyword)
	{
		string term = keyword.Term;
		string text = "";
		SynonymCollection synonyms = keyword.Synonyms;
		foreach (Synonym item2 in (IEnumerable<Synonym>)synonyms)
		{
			text = ((!string.IsNullOrEmpty(text)) ? (text + ";" + ((Describable)item2).Name) : (text + ((Describable)item2).Name));
		}
		string synonyms2 = text;
		int count = ((ICollection<FeaturedContent>)keyword.FeaturedContent).Count;
		int promotionCount = keyword.Promotions.PromotionCount;
		int demotionCount = keyword.Promotions.DemotionCount;
		int count2 = ((ICollection<BestBet>)keyword.BestBets).Count;
		DateTime lastChanged = ((Identifiable)keyword).LastChanged;
		ContextualKeyword item = new ContextualKeyword((term.Length > 50) ? (term.Substring(0, 50) + "....") : term, synonyms2, count, count2, promotionCount, demotionCount, lastChanged, SPHttpUtility.UrlKeyValueEncode(term), SPHttpUtility.UrlKeyValueEncode(userContext), SPHttpUtility.EcmaScriptStringLiteralEncode(term));
		listKeywords.Add(item);
	}

	public List<ContextualKeyword> GetSortedList(string SortExpression)
	{
		if (SortExpression.Length <= 1)
		{
			return listKeywords;
		}
		List<ExtendedSearchSort> list = new List<ExtendedSearchSort>();
		Regex regex = new Regex(";");
		string[] array = regex.Split(SortExpression);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string sortcolumn = text.Trim().Split(' ')[0].Trim();
			string strA = text.Trim().Split(' ')[1].Trim();
			if (string.Compare(strA, "asc", StringComparison.OrdinalIgnoreCase) == 0)
			{
				list.Add(new ExtendedSearchSort(sortcolumn, SortDirection.Ascending));
			}
			else
			{
				list.Add(new ExtendedSearchSort(sortcolumn, SortDirection.Descending));
			}
		}
		KeywordComparer comparer = new KeywordComparer(list);
		listKeywords.Sort(comparer);
		return listKeywords;
	}
}
