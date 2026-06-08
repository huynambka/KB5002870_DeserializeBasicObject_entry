using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal sealed class PathSegmentTokenEqualityComparer : EqualityComparer<PathSegmentToken>
{
	public override bool Equals(PathSegmentToken first, PathSegmentToken second)
	{
		if (first == null && second == null)
		{
			return true;
		}
		if (first == null || second == null)
		{
			return false;
		}
		return ToHashableString(first) == ToHashableString(second);
	}

	public override int GetHashCode(PathSegmentToken path)
	{
		if (path == null)
		{
			return 0;
		}
		return ToHashableString(path).GetHashCode();
	}

	private string ToHashableString(PathSegmentToken token)
	{
		if (token.NextToken == null)
		{
			return token.Identifier;
		}
		return token.Identifier + "/" + ToHashableString(token.NextToken);
	}
}
