using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public sealed class ComplianceItemCache
{
	private const string EncodeStringSplitRegex = ";(?<!\\\\;)";

	private const string ItemSeparatorString = ";";

	private const string ItemSeparatorStringReplacement = "\\;";

	private static readonly char[] KeyValueSeparator = new char[1] { '=' };

	private Dictionary<string, string> cache = new Dictionary<string, string>();

	public bool IsEmpty => cache.Count == 0;

	public bool IsDirty { get; private set; }

	public static string Serialize(ComplianceItemCache complianceItemCache)
	{
		ArgumentValidator.ThrowIfNull("complianceItemCache", complianceItemCache);
		return string.Join(";", complianceItemCache.cache.Select((KeyValuePair<string, string> kvp) => $"{Escape(kvp.Key)}={Escape(kvp.Value)}"));
	}

	public static ComplianceItemCache Deserialize(string serializedComplianceItemCache)
	{
		if (string.IsNullOrWhiteSpace(serializedComplianceItemCache))
		{
			return new ComplianceItemCache();
		}
		IEnumerable<string[]> enumerable = from entry in Regex.Split(serializedComplianceItemCache, ";(?<!\\\\;)")
			select entry.Split(KeyValueSeparator, 2) into kvp
			where kvp.Length == 2 && !string.IsNullOrWhiteSpace(kvp[0]) && !kvp[0].Contains(KeyValueSeparator[0])
			select kvp;
		ComplianceItemCache complianceItemCache = new ComplianceItemCache();
		foreach (string[] item in enumerable)
		{
			complianceItemCache.cache.Add(Unescape(item[0]), Unescape(item[1]));
		}
		return complianceItemCache;
	}

	public void Add(string key, string value)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("key", key);
		ArgumentValidator.ThrowIfNull("value", value);
		if (key.IndexOf(KeyValueSeparator[0]) == -1)
		{
			cache[key] = value;
			IsDirty = true;
		}
	}

	public bool TryGetValue(string key, out string value)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("key", key);
		return cache.TryGetValue(key, out value);
	}

	public void Remove(string key)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("key", key);
		if (cache.Remove(key))
		{
			IsDirty = true;
		}
	}

	public void ClearAll()
	{
		if (cache.Count != 0)
		{
			cache.Clear();
			IsDirty = true;
		}
	}

	public override string ToString()
	{
		return Serialize(this);
	}

	private static string Escape(string input)
	{
		return input.Replace(";", "\\;");
	}

	private static string Unescape(string input)
	{
		return input.Replace("\\;", ";");
	}
}
