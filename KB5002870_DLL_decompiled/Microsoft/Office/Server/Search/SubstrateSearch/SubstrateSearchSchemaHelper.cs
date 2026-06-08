using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class SubstrateSearchSchemaHelper
{
	private static readonly IDictionary<string, string> SchemaHelper = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "SiteId", "SiteId" } };

	public static string ToOutOfTheBoxCasing(string propertyName)
	{
		if (SchemaHelper.TryGetValue(propertyName, out var value))
		{
			return value;
		}
		return propertyName;
	}
}
