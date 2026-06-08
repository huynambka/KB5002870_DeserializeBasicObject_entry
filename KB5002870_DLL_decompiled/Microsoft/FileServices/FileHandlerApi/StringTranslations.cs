using System;
using System.Collections.Generic;

namespace Microsoft.FileServices.FileHandlerApi;

internal class StringTranslations : Dictionary<string, string>
{
	public StringTranslations()
		: base((IEqualityComparer<string>)StringComparer.Ordinal)
	{
	}

	public string GetTranslation(string defaultString)
	{
		if (!string.IsNullOrEmpty(defaultString))
		{
			string value = null;
			if (TryGetValue(defaultString, out value))
			{
				return value;
			}
		}
		return defaultString;
	}
}
