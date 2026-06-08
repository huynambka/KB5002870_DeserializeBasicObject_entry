using System;
using System.Globalization;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Generic;

namespace Microsoft.SharePoint.Translation;

internal class TaxonomyPropertyAccessor
{
	internal TermSetItem TermSetItem { get; private set; }

	internal Term Term => TermSetItem as Term;

	internal TermSet TermSet => TermSetItem as TermSet;

	private TaxonomyPropertyAccessor(TermSetItem termSetItem)
	{
		CommonUtilities.ConfirmNotNull((object)termSetItem, "termSetItem");
		TermSetItem = termSetItem;
	}

	internal static TaxonomyPropertyAccessor Create(TermSetItem termSetItem)
	{
		if (termSetItem != null)
		{
			return new TaxonomyPropertyAccessor(termSetItem);
		}
		return null;
	}

	internal TranslationType? GetTranslationType()
	{
		string text = GetString("_Sys_Trns_TranslationType");
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		if (text == Enum.GetName(typeof(TranslationType), TranslationType.Machine))
		{
			return TranslationType.Machine;
		}
		if (text == Enum.GetName(typeof(TranslationType), TranslationType.Vendor))
		{
			return TranslationType.Vendor;
		}
		return null;
	}

	internal bool SetTranslationType(TranslationType? translationType)
	{
		return SetString("_Sys_Trns_TranslationType", (!translationType.HasValue) ? null : Enum.GetName(typeof(TranslationType), translationType));
	}

	internal static string BuildWaterlineKey(CultureInfo culture)
	{
		return "_Sys_Trns_Waterline_" + culture.LCID.ToString(CultureInfo.InvariantCulture);
	}

	internal DateTime? GetWaterline(CultureInfo culture)
	{
		long? num = GetLong(BuildWaterlineKey(culture));
		if (!num.HasValue)
		{
			return null;
		}
		try
		{
			return new DateTime(num.Value, DateTimeKind.Utc);
		}
		catch (ArgumentOutOfRangeException)
		{
			return null;
		}
	}

	internal bool SetWaterline(CultureInfo culture, DateTime? dateTime)
	{
		return SetWaterline(culture, (!dateTime.HasValue) ? ((long?)null) : new long?(dateTime.Value.Ticks));
	}

	internal bool SetWaterline(CultureInfo culture, long? ticks)
	{
		return SetLong(BuildWaterlineKey(culture), (!ticks.HasValue || ticks == -1 || ticks < 0) ? ((long?)null) : ticks);
	}

	internal string GetString(string propertyName)
	{
		return GetRawProperty(propertyName);
	}

	internal bool SetString(string propertyName, string value)
	{
		return SetRawProperty(propertyName, value);
	}

	internal long? GetLong(string propertyName)
	{
		string rawProperty = GetRawProperty(propertyName);
		if (string.IsNullOrWhiteSpace(rawProperty))
		{
			return null;
		}
		if (!long.TryParse(rawProperty, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		return result;
	}

	internal bool SetLong(string propertyName, long? value)
	{
		string value2 = ((!value.HasValue) ? null : value.Value.ToString(CultureInfo.InvariantCulture));
		return SetRawProperty(propertyName, value2);
	}

	private string GetRawProperty(string propertyName)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(propertyName, "propertyName");
		ReadOnlyDictionary<string, string> readOnlyDictionary = ((Term != null) ? Term.LocalCustomProperties : TermSet.CustomProperties);
		if (readOnlyDictionary.TryGetValue(propertyName, out var value))
		{
			return value;
		}
		return null;
	}

	private bool SetRawProperty(string propertyName, string value)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(propertyName, "propertyName");
		string rawProperty = GetRawProperty(propertyName);
		if (rawProperty == value)
		{
			return false;
		}
		if (value == null)
		{
			if (Term != null)
			{
				if (Term.LocalCustomProperties.ContainsKey(propertyName))
				{
					Term.DeleteLocalCustomProperty(propertyName);
					return true;
				}
			}
			else if (TermSet.CustomProperties.ContainsKey(propertyName))
			{
				TermSet.DeleteCustomProperty(propertyName);
				return true;
			}
			return false;
		}
		if (Term != null)
		{
			Term.SetLocalCustomProperty(propertyName, value);
		}
		else
		{
			TermSet.SetCustomProperty(propertyName, value);
		}
		return true;
	}
}
