using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.OData.UriParser;

internal static class SelectExpandClauseExtensions
{
	internal static void GetSubSelectExpandClause(this SelectExpandClause clause, string propertyName, out SelectExpandClause subSelectExpand, out TypeSegment typeSegment)
	{
		subSelectExpand = null;
		typeSegment = null;
		ExpandedNavigationSelectItem expandedNavigationSelectItem = clause.SelectedItems.OfType<ExpandedNavigationSelectItem>().FirstOrDefault((ExpandedNavigationSelectItem m) => m.PathToNavigationProperty.LastSegment != null && m.PathToNavigationProperty.LastSegment.TranslateWith(PathSegmentToStringTranslator.Instance) == propertyName);
		if (expandedNavigationSelectItem != null)
		{
			subSelectExpand = expandedNavigationSelectItem.SelectAndExpand;
			typeSegment = expandedNavigationSelectItem.PathToNavigationProperty.FirstSegment as TypeSegment;
		}
	}

	internal static void GetSelectExpandPaths(this SelectExpandClause selectExpandClause, out string selectClause, out string expandClause)
	{
		selectExpandClause.GetSelectExpandPaths(out StringBuilder selectClause2, out StringBuilder expandClause2);
		selectClause = selectClause2.ToString();
		expandClause = expandClause2.ToString();
	}

	internal static void GetSelectExpandPaths(this SelectExpandClause selectExpandClause, out StringBuilder selectClause, out StringBuilder expandClause)
	{
		selectClause = new StringBuilder();
		expandClause = new StringBuilder();
		selectClause.Append(BuildTopLevelSelect(selectExpandClause));
		expandClause.Append(BuildExpandsForNode(selectExpandClause));
	}

	internal static List<string> GetCurrentLevelSelectList(this SelectExpandClause selectExpandClause)
	{
		return (from i in selectExpandClause.SelectedItems.Select(GetSelectString)
			where i != null
			select i).ToList();
	}

	internal static void Traverse<T>(this SelectExpandClause selectExpandClause, Func<string, T, T> processSubResult, Func<IList<string>, IList<T>, T> combineSelectAndExpand, out T result)
	{
		List<string> currentLevelSelectList = selectExpandClause.GetCurrentLevelSelectList();
		List<T> list = new List<T>();
		foreach (ExpandedNavigationSelectItem item in selectExpandClause.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedNavigationSelectItem)))
		{
			string arg = string.Join("/", item.PathToNavigationProperty.WalkWith(PathSegmentToStringTranslator.Instance).ToArray());
			T result2 = default(T);
			if (item.SelectAndExpand.SelectedItems.Any())
			{
				item.SelectAndExpand.Traverse(processSubResult, combineSelectAndExpand, out result2);
			}
			T val = processSubResult(arg, result2);
			if (val != null)
			{
				list.Add(val);
			}
		}
		foreach (ExpandedReferenceSelectItem item2 in selectExpandClause.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedReferenceSelectItem)))
		{
			string text = string.Join("/", item2.PathToNavigationProperty.WalkWith(PathSegmentToStringTranslator.Instance).ToArray());
			text += "/$ref";
			T val2 = processSubResult(text, default(T));
			if (val2 != null)
			{
				list.Add(val2);
			}
		}
		result = combineSelectAndExpand(currentLevelSelectList, list);
	}

	private static string BuildTopLevelSelect(SelectExpandClause selectExpandClause)
	{
		return string.Join(",", selectExpandClause.GetCurrentLevelSelectList().ToArray());
	}

	private static string GetSelectString(SelectItem selectedItem)
	{
		WildcardSelectItem wildcardSelectItem = selectedItem as WildcardSelectItem;
		NamespaceQualifiedWildcardSelectItem namespaceQualifiedWildcardSelectItem = selectedItem as NamespaceQualifiedWildcardSelectItem;
		PathSelectItem pathSelectItem = selectedItem as PathSelectItem;
		if (wildcardSelectItem != null)
		{
			return "*";
		}
		if (namespaceQualifiedWildcardSelectItem != null)
		{
			return namespaceQualifiedWildcardSelectItem.Namespace + ".*";
		}
		if (pathSelectItem != null)
		{
			return string.Join("/", pathSelectItem.SelectedPath.WalkWith(PathSegmentToStringTranslator.Instance).ToArray());
		}
		return null;
	}

	private static string BuildExpandsForNode(SelectExpandClause selectExpandClause)
	{
		List<string> list = new List<string>();
		foreach (ExpandedNavigationSelectItem item in selectExpandClause.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedNavigationSelectItem)))
		{
			string text = string.Join("/", item.PathToNavigationProperty.WalkWith(PathSegmentToStringTranslator.Instance).ToArray());
			item.SelectAndExpand.Traverse((Func<string, string, string>)ProcessSubExpand, (Func<IList<string>, IList<string>, string>)CombineSelectAndExpandResult, out string result);
			if (!string.IsNullOrEmpty(result))
			{
				text = text + "(" + result + ")";
			}
			list.Add(text);
		}
		foreach (ExpandedReferenceSelectItem item2 in selectExpandClause.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedReferenceSelectItem)))
		{
			string text2 = string.Join("/", item2.PathToNavigationProperty.WalkWith(PathSegmentToStringTranslator.Instance).ToArray());
			text2 += "/$ref";
			list.Add(text2);
		}
		return string.Join(",", list.ToArray());
	}

	private static string ProcessSubExpand(string expandNode, string subExpand)
	{
		if (!string.IsNullOrEmpty(subExpand))
		{
			return expandNode + "(" + subExpand + ")";
		}
		return expandNode;
	}

	private static string CombineSelectAndExpandResult(IList<string> selectList, IList<string> expandList)
	{
		string text = "";
		if (selectList.Any())
		{
			text = text + "$select=" + string.Join(",", selectList.ToArray());
		}
		if (expandList.Any())
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ";";
			}
			text = text + "$expand=" + string.Join(",", expandList.ToArray());
		}
		return text;
	}
}
