using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Conversion;

public abstract class LookupTableConverter : Converter<int>
{
	private IDictionary<int, string> _cachedRawTable;

	private IDictionary<Type, IDictionary<CultureInfo, IDictionary<int, string>>> _cache = new Dictionary<Type, IDictionary<CultureInfo, IDictionary<int, string>>>();

	private IDictionary<int, string> CachedRawTable
	{
		get
		{
			if (_cachedRawTable == null)
			{
				_cachedRawTable = RawTable;
			}
			return _cachedRawTable;
		}
	}

	public abstract IDictionary<int, string> RawTable { get; }

	public IDictionary<int, string> LookupTable
	{
		get
		{
			Type type = GetType();
			if (!_cache.ContainsKey(type))
			{
				_cache[type] = new Dictionary<CultureInfo, IDictionary<int, string>>();
			}
			if (!_cache[type].ContainsKey(base.TextConv.LanguageCulture))
			{
				_cache[type][base.TextConv.LanguageCulture] = new Dictionary<int, string>();
				foreach (int key in CachedRawTable.Keys)
				{
					_cache[type][base.TextConv.LanguageCulture][key] = base.ResourceCache.GetString(CachedRawTable[key], base.TextConv);
				}
			}
			return _cache[type][base.TextConv.LanguageCulture];
		}
	}

	protected LookupTableConverter(TextConverter t, ResourceCache rc)
		: base(t, rc)
	{
	}

	private int? FindStringInLookup(string toFind, bool ignoreCase)
	{
		int? result = null;
		StringComparer stringComparer = StringComparer.Create(base.TextConv.LocaleCulture, ignoreCase);
		foreach (KeyValuePair<int, string> item in LookupTable)
		{
			if (stringComparer.Equals(item.Value, toFind))
			{
				result = item.Key;
				return result;
			}
		}
		return result;
	}

	private int? ParseCore(string s)
	{
		int? result = FindStringInLookup(s, ignoreCase: false);
		if (!result.HasValue)
		{
			result = FindStringInLookup(s, ignoreCase: true);
		}
		return result;
	}

	public bool TryParse(string s, out object result)
	{
		return base.TextConv.IsSuccess(TryParseReturnStatus(s, out result));
	}

	public override TextConversionStatus TryParseReturnStatus(string s, out int created)
	{
		int? num = ParseCore(s);
		TextConversionStatus textConversionStatus;
		if (num.HasValue)
		{
			textConversionStatus = TextConversionStatus.Success;
			created = num.Value;
		}
		else
		{
			textConversionStatus = TextConversionStatus.ParseFailure;
			created = -1;
		}
		base.TextConv.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	public override string Format(int o, int formatType)
	{
		string result = null;
		if (LookupTable.ContainsKey(o))
		{
			result = LookupTable[o];
		}
		else
		{
			base.TextConv.SetStatus(TextConversionStatus.ParseFailure, throwOnFatalError: false);
		}
		return result;
	}
}
