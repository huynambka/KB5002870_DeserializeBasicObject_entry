using System;
using System.Collections.Generic;

namespace Microsoft.OData.Metadata;

internal sealed class CachedPrimitiveKeepInContentAnnotation
{
	private readonly HashSet<string> keptInContentPropertyNames;

	internal CachedPrimitiveKeepInContentAnnotation(IEnumerable<string> keptInContentPropertyNames)
	{
		this.keptInContentPropertyNames = ((keptInContentPropertyNames == null) ? null : new HashSet<string>(keptInContentPropertyNames, StringComparer.Ordinal));
	}

	internal bool IsKeptInContent(string propertyName)
	{
		if (keptInContentPropertyNames != null)
		{
			return keptInContentPropertyNames.Contains(propertyName);
		}
		return false;
	}
}
