using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

internal sealed class SelectExpandClauseToStringBuilder : SelectItemTranslator<string>
{
	private bool isFirstSelectItem = true;

	[SuppressMessage("DataWeb.Usage", "AC0018:SystemUriEscapeDataStringRule", Justification = "Values passed to this method are model elements like property names or keywords.")]
	public string TranslateSelectExpandClause(SelectExpandClause selectExpandClause, bool firstFlag)
	{
		ExceptionUtils.CheckArgumentNotNull(selectExpandClause, "selectExpandClause");
		List<string> currentLevelSelectList = selectExpandClause.GetCurrentLevelSelectList();
		string text = null;
		if (currentLevelSelectList.Any())
		{
			text = string.Join(",", currentLevelSelectList.ToArray());
		}
		text = (string.IsNullOrEmpty(text) ? null : ("$select" + "=" + (isFirstSelectItem ? Uri.EscapeDataString(text) : text)));
		isFirstSelectItem = false;
		string text2 = null;
		foreach (ExpandedNavigationSelectItem item3 in selectExpandClause.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedNavigationSelectItem)))
		{
			text2 = ((!string.IsNullOrEmpty(text2)) ? (text2 + ",") : (firstFlag ? text2 : ("$expand" + "=")));
			text2 += Translate(item3);
		}
		foreach (ExpandedReferenceSelectItem item4 in selectExpandClause.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedReferenceSelectItem)))
		{
			text2 = ((!string.IsNullOrEmpty(text2)) ? (text2 + ",") : (firstFlag ? text2 : ("$expand" + "=")));
			text2 = text2 + Translate(item4) + "/$ref";
		}
		if (string.IsNullOrEmpty(text2))
		{
			return text;
		}
		if (firstFlag)
		{
			if (!string.IsNullOrEmpty(text))
			{
				return text + "&$expand=" + Uri.EscapeDataString(text2);
			}
			return "$expand=" + Uri.EscapeDataString(text2);
		}
		if (!string.IsNullOrEmpty(text))
		{
			return string.Concat(text, ";" + text2);
		}
		return text2;
	}

	public override string Translate(WildcardSelectItem item)
	{
		return string.Empty;
	}

	public override string Translate(PathSelectItem item)
	{
		return string.Empty;
	}

	public override string Translate(NamespaceQualifiedWildcardSelectItem item)
	{
		return item.Namespace;
	}

	public override string Translate(ExpandedNavigationSelectItem item)
	{
		string text = string.Empty;
		if (item.SelectAndExpand != null)
		{
			string text2 = TranslateSelectExpandClause(item.SelectAndExpand, firstFlag: false);
			text = text + ((!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2)) ? ";" : null) + text2;
		}
		if (item.LevelsOption != null)
		{
			text += (string.IsNullOrEmpty(text) ? null : ";");
			text += "$levels";
			text += "=";
			text += NodeToStringBuilder.TranslateLevelsClause(item.LevelsOption);
		}
		string text3 = Translate((ExpandedReferenceSelectItem)item);
		if (text3.EndsWith(")", StringComparison.Ordinal))
		{
			return text3.Insert(text3.Length - 1, string.IsNullOrEmpty(text) ? string.Empty : (";" + text));
		}
		return text3 + (string.IsNullOrEmpty(text) ? null : ("(" + text + ")"));
	}

	public override string Translate(ExpandedReferenceSelectItem item)
	{
		NodeToStringBuilder nodeToStringBuilder = new NodeToStringBuilder();
		string text = string.Join("/", item.PathToNavigationProperty.WalkWith(PathSegmentToStringTranslator.Instance).ToArray());
		string text2 = string.Empty;
		if (item.FilterOption != null)
		{
			text2 = text2 + "$filter=" + nodeToStringBuilder.TranslateFilterClause(item.FilterOption);
		}
		if (item.OrderByOption != null)
		{
			text2 += (string.IsNullOrEmpty(text2) ? null : ";");
			text2 = text2 + "$orderby=" + nodeToStringBuilder.TranslateOrderByClause(item.OrderByOption);
		}
		if (item.TopOption.HasValue)
		{
			text2 += (string.IsNullOrEmpty(text2) ? null : ";");
			text2 = text2 + "$top=" + item.TopOption;
		}
		if (item.SkipOption.HasValue)
		{
			text2 += (string.IsNullOrEmpty(text2) ? null : ";");
			text2 = text2 + "$skip=" + item.SkipOption;
		}
		if (item.CountOption.HasValue)
		{
			text2 += (string.IsNullOrEmpty(text2) ? null : ";");
			text2 += "$count";
			text2 += "=";
			text2 = ((item.CountOption != true) ? (text2 + "false") : (text2 + "true"));
		}
		if (item.SearchOption != null)
		{
			text2 += (string.IsNullOrEmpty(text2) ? null : ";");
			text2 += "$search";
			text2 += "=";
			text2 += nodeToStringBuilder.TranslateSearchClause(item.SearchOption);
		}
		return text + (string.IsNullOrEmpty(text2) ? null : ("(" + text2 + ")"));
	}
}
