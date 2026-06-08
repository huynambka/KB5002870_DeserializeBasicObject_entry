using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class SelectTreeNormalizer
{
	public SelectToken NormalizeSelectTree(SelectToken treeToNormalize)
	{
		PathReverser pathReverser = new PathReverser();
		List<PathSegmentToken> properties = treeToNormalize.Properties.Select((PathSegmentToken property) => property.Accept(pathReverser)).ToList();
		return new SelectToken(properties);
	}
}
