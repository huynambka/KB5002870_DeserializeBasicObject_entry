using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class ExpandTreeNormalizer
{
	public ExpandToken NormalizeExpandTree(ExpandToken treeToNormalize)
	{
		ExpandToken treeToCollapse = NormalizePaths(treeToNormalize);
		return CombineTerms(treeToCollapse);
	}

	public ExpandToken NormalizePaths(ExpandToken treeToInvert)
	{
		List<ExpandTermToken> list = new List<ExpandTermToken>();
		foreach (ExpandTermToken expandTerm in treeToInvert.ExpandTerms)
		{
			PathReverser visitor = new PathReverser();
			PathSegmentToken pathToNavProp = expandTerm.PathToNavProp.Accept(visitor);
			SelectToken selectOption = expandTerm.SelectOption;
			if (expandTerm.SelectOption != null)
			{
				SelectTreeNormalizer selectTreeNormalizer = new SelectTreeNormalizer();
				selectOption = selectTreeNormalizer.NormalizeSelectTree(expandTerm.SelectOption);
			}
			ExpandTermToken item = new ExpandTermToken(expandOption: (expandTerm.ExpandOption == null) ? null : NormalizePaths(expandTerm.ExpandOption), pathToNavProp: pathToNavProp, filterOption: expandTerm.FilterOption, orderByOptions: expandTerm.OrderByOptions, topOption: expandTerm.TopOption, skipOption: expandTerm.SkipOption, countQueryOption: expandTerm.CountQueryOption, levelsOption: expandTerm.LevelsOption, searchOption: expandTerm.SearchOption, selectOption: selectOption);
			list.Add(item);
		}
		return new ExpandToken(list);
	}

	public ExpandToken CombineTerms(ExpandToken treeToCollapse)
	{
		Dictionary<PathSegmentToken, ExpandTermToken> dictionary = new Dictionary<PathSegmentToken, ExpandTermToken>(new PathSegmentTokenEqualityComparer());
		foreach (ExpandTermToken expandTerm in treeToCollapse.ExpandTerms)
		{
			ExpandTermToken expandedTerm = expandTerm;
			if (expandTerm.ExpandOption != null)
			{
				ExpandToken expandOption = CombineTerms(expandTerm.ExpandOption);
				expandedTerm = new ExpandTermToken(expandTerm.PathToNavProp, expandTerm.FilterOption, expandTerm.OrderByOptions, expandTerm.TopOption, expandTerm.SkipOption, expandTerm.CountQueryOption, expandTerm.LevelsOption, expandTerm.SearchOption, RemoveDuplicateSelect(expandTerm.SelectOption), expandOption);
			}
			AddOrCombine(dictionary, expandedTerm);
		}
		return new ExpandToken(dictionary.Values);
	}

	public ExpandTermToken CombineTerms(ExpandTermToken existingToken, ExpandTermToken newToken)
	{
		List<ExpandTermToken> expandTerms = CombineChildNodes(existingToken, newToken).ToList();
		SelectToken selectOption = CombineSelects(existingToken, newToken);
		return new ExpandTermToken(existingToken.PathToNavProp, existingToken.FilterOption, existingToken.OrderByOptions, existingToken.TopOption, existingToken.SkipOption, existingToken.CountQueryOption, existingToken.LevelsOption, existingToken.SearchOption, selectOption, new ExpandToken(expandTerms));
	}

	public IEnumerable<ExpandTermToken> CombineChildNodes(ExpandTermToken existingToken, ExpandTermToken newToken)
	{
		if (existingToken.ExpandOption == null && newToken.ExpandOption == null)
		{
			return new List<ExpandTermToken>();
		}
		Dictionary<PathSegmentToken, ExpandTermToken> dictionary = new Dictionary<PathSegmentToken, ExpandTermToken>(new PathSegmentTokenEqualityComparer());
		if (existingToken.ExpandOption != null)
		{
			AddChildOptionsToDictionary(existingToken, dictionary);
		}
		if (newToken.ExpandOption != null)
		{
			AddChildOptionsToDictionary(newToken, dictionary);
		}
		return dictionary.Values;
	}

	private void AddChildOptionsToDictionary(ExpandTermToken newToken, Dictionary<PathSegmentToken, ExpandTermToken> combinedTerms)
	{
		foreach (ExpandTermToken expandTerm in newToken.ExpandOption.ExpandTerms)
		{
			AddOrCombine(combinedTerms, expandTerm);
		}
	}

	private void AddOrCombine(IDictionary<PathSegmentToken, ExpandTermToken> combinedTerms, ExpandTermToken expandedTerm)
	{
		if (combinedTerms.TryGetValue(expandedTerm.PathToNavProp, out var value))
		{
			combinedTerms[expandedTerm.PathToNavProp] = CombineTerms(expandedTerm, value);
		}
		else
		{
			combinedTerms.Add(expandedTerm.PathToNavProp, expandedTerm);
		}
	}

	private static SelectToken CombineSelects(ExpandTermToken existingToken, ExpandTermToken newToken)
	{
		if (existingToken.SelectOption == null)
		{
			return newToken.SelectOption;
		}
		if (newToken.SelectOption == null)
		{
			return existingToken.SelectOption;
		}
		List<PathSegmentToken> list = existingToken.SelectOption.Properties.ToList();
		list.AddRange(newToken.SelectOption.Properties);
		return new SelectToken(list.Distinct(new PathSegmentTokenEqualityComparer()));
	}

	private static SelectToken RemoveDuplicateSelect(SelectToken selectToken)
	{
		if (selectToken == null)
		{
			return null;
		}
		return new SelectToken(selectToken.Properties.Distinct(new PathSegmentTokenEqualityComparer()));
	}
}
