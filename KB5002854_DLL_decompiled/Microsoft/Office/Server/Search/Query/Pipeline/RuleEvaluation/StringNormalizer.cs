using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class StringNormalizer
{
	private CultureInfo culture;

	public StringNormalizer(string language)
	{
		try
		{
			culture = new CultureInfo(language);
		}
		catch (Exception)
		{
			culture = null;
		}
	}

	public StringNormalizer(int lcid)
	{
		if (lcid != 127)
		{
			try
			{
				culture = new CultureInfo(lcid);
			}
			catch (Exception)
			{
				culture = null;
			}
		}
	}

	public string Normalize(string origin)
	{
		if (culture == null)
		{
			return origin.ToLowerInvariant();
		}
		return origin.ToLower(culture);
	}
}
