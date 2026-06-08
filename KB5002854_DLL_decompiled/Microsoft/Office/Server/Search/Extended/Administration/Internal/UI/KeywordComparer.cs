using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.Office.Server.Search.Extended.Administration.Facade;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class KeywordComparer : IComparer<ContextualKeyword>
{
	private List<ExtendedSearchSort> lstComparer;

	internal KeywordComparer(List<ExtendedSearchSort> lstComp)
	{
		lstComparer = lstComp;
	}

	public int Compare(ContextualKeyword x, ContextualKeyword y)
	{
		int num = 0;
		if (lstComparer.Count == 0)
		{
			return num;
		}
		foreach (ExtendedSearchSort item in lstComparer)
		{
			if (item.SortDirection == SortDirection.Descending)
			{
				ContextualKeyword contextualKeyword = x;
				x = y;
				y = contextualKeyword;
			}
			num = item.SortColumn.ToUpperInvariant() switch
			{
				"KEYWORD" => x.Keyword.CompareTo(y.Keyword), 
				"SYNONYMS" => x.Synonyms.CompareTo(y.Synonyms), 
				"FEATUREDCONTENT" => x.FeaturedContent.CompareTo(y.FeaturedContent), 
				"BESTBETS" => x.BestBets.CompareTo(y.BestBets), 
				"RANKPROMOTION" => x.RankPromotion.CompareTo(y.RankPromotion), 
				"MODIFIED" => x.Modified.CompareTo(y.Modified), 
				_ => 0, 
			};
			if (num != 0)
			{
				break;
			}
		}
		return num;
	}
}
