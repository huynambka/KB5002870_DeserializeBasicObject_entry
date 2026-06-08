using System;
using System.Globalization;

namespace Microsoft.SharePoint.Packaging;

internal class AppResourceEntry
{
	internal int LanguageCultureId { get; private set; }

	internal string Name { get; private set; }

	internal string Value { get; private set; }

	internal AppResourceEntry(int languageCultureId, string name, string value)
	{
		if (languageCultureId < 0)
		{
			throw new ArgumentOutOfRangeException("languageCultureId");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "name"));
		}
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "value"));
		}
		LanguageCultureId = languageCultureId;
		Name = name;
		Value = value;
	}
}
