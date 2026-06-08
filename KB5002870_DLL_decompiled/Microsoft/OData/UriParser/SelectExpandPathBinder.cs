using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class SelectExpandPathBinder
{
	public static IEnumerable<ODataPathSegment> FollowTypeSegments(PathSegmentToken firstTypeToken, IEdmModel model, int maxDepth, ODataUriResolver resolver, ref IEdmStructuredType currentLevelType, out PathSegmentToken firstNonTypeToken)
	{
		ExceptionUtils.CheckArgumentNotNull(firstTypeToken, "firstTypeToken");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		if (!firstTypeToken.IsNamespaceOrContainerQualified())
		{
			throw new ODataException(Strings.SelectExpandPathBinder_FollowNonTypeSegment(firstTypeToken.Identifier));
		}
		int num = 0;
		List<ODataPathSegment> list = new List<ODataPathSegment>();
		PathSegmentToken pathSegmentToken = firstTypeToken;
		while (pathSegmentToken.IsNamespaceOrContainerQualified() && pathSegmentToken.NextToken != null)
		{
			IEdmType parentType = (IEdmType)(object)currentLevelType;
			IEdmSchemaType obj = UriEdmHelpers.FindTypeFromModel(model, pathSegmentToken.Identifier, resolver);
			currentLevelType = (IEdmStructuredType)(object)((obj is IEdmStructuredType) ? obj : null);
			if (currentLevelType == null)
			{
				throw new ODataException(Strings.ExpandItemBinder_CannotFindType(pathSegmentToken.Identifier));
			}
			UriEdmHelpers.CheckRelatedTo(parentType, (IEdmType)(object)currentLevelType);
			list.Add(new TypeSegment((IEdmType)(object)currentLevelType, null));
			num++;
			pathSegmentToken = pathSegmentToken.NextToken;
			if (num >= maxDepth)
			{
				throw new ODataException(Strings.ExpandItemBinder_PathTooDeep);
			}
		}
		firstNonTypeToken = pathSegmentToken;
		return list;
	}
}
