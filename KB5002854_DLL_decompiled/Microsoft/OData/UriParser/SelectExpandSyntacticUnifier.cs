using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal static class SelectExpandSyntacticUnifier
{
	public static ExpandToken Combine(ExpandToken expand, SelectToken select)
	{
		ExpandTermToken item = new ExpandTermToken(new SystemToken("$it", null), select, expand);
		List<ExpandTermToken> list = new List<ExpandTermToken>();
		list.Add(item);
		return new ExpandToken(list);
	}
}
