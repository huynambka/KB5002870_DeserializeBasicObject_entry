using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class ExpandDepthAndCountValidator
{
	private readonly int maxDepth;

	private readonly int maxCount;

	private int currentCount;

	internal ExpandDepthAndCountValidator(int maxDepth, int maxCount)
	{
		this.maxDepth = maxDepth;
		this.maxCount = maxCount;
	}

	internal void Validate(SelectExpandClause expandTree)
	{
		currentCount = 0;
		EnsureMaximumCountAndDepthAreNotExceeded(expandTree, 0);
	}

	private void EnsureMaximumCountAndDepthAreNotExceeded(SelectExpandClause expandTree, int currentDepth)
	{
		if (currentDepth > maxDepth)
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.UriParser_ExpandDepthExceeded(currentDepth, maxDepth));
		}
		foreach (ExpandedNavigationSelectItem item in expandTree.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedNavigationSelectItem)))
		{
			currentCount++;
			if (currentCount > maxCount)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.UriParser_ExpandCountExceeded(currentCount, maxCount));
			}
			EnsureMaximumCountAndDepthAreNotExceeded(item.SelectAndExpand, currentDepth + 1);
		}
		currentCount += expandTree.SelectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedReferenceSelectItem)).Count();
		if (currentCount > maxCount)
		{
			throw ExceptionUtil.CreateBadRequestError(Strings.UriParser_ExpandCountExceeded(currentCount, maxCount));
		}
	}
}
