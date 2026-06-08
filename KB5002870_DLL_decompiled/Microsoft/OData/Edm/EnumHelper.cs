using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Microsoft.OData.Edm;

public static class EnumHelper
{
	private class HashEntry
	{
		public string[] Names;

		public ulong[] Values;

		public HashEntry(string[] names, ulong[] values)
		{
			Names = names;
			Values = values;
		}
	}

	private const int MaxHashElements = 100;

	private static readonly IDictionary<IEdmEnumType, HashEntry> fieldInfoHash = new Dictionary<IEdmEnumType, HashEntry>();

	public static bool TryParseEnum(this IEdmEnumType enumType, string value, bool ignoreCase, out long parseResult)
	{
		char[] separator = new char[1] { ',' };
		parseResult = 0L;
		if (value == null)
		{
			return false;
		}
		value = value.Trim();
		if (value.Length == 0)
		{
			return false;
		}
		ulong num = 0uL;
		string[] array = value.Split(separator);
		if (!enumType.IsFlags && array.Length > 1)
		{
			return false;
		}
		enumType.GetCachedValuesAndNames(out var values, out var names, getValues: true, getNames: true);
		if (char.IsDigit(value[0]) || value[0] == '-' || value[0] == '+')
		{
			ulong num2 = 0uL;
			for (int i = 0; i < values.Length; i++)
			{
				num2 |= values[i];
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (long.TryParse(array[j], out var result))
				{
					num |= (ulong)result;
					continue;
				}
				return false;
			}
		}
		else
		{
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = array[k].Trim();
				bool flag = false;
				for (int l = 0; l < names.Length; l++)
				{
					if (ignoreCase)
					{
						if (string.Compare(names[l], array[k], StringComparison.OrdinalIgnoreCase) != 0)
						{
							continue;
						}
					}
					else if (!names[l].Equals(array[k]))
					{
						continue;
					}
					ulong num3 = values[l];
					num |= num3;
					flag = true;
					break;
				}
				if (!flag)
				{
					return false;
				}
			}
		}
		parseResult = (long)num;
		return true;
	}

	public static string ToStringLiteral(this IEdmEnumTypeReference type, long value)
	{
		if (type != null && type.Definition is IEdmEnumType edmEnumType)
		{
			if (!edmEnumType.IsFlags)
			{
				return edmEnumType.ToStringNoFlags(value);
			}
			return edmEnumType.ToStringWithFlags(value);
		}
		return value.ToString(CultureInfo.InvariantCulture);
	}

	private static string ToStringWithFlags(this IEdmEnumType enumType, long value)
	{
		ulong num = (ulong)value;
		enumType.GetCachedValuesAndNames(out var values, out var names, getValues: true, getNames: true);
		int num2 = values.Length - 1;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		ulong num3 = num;
		while (num2 >= 0 && (num2 != 0 || values[num2] != 0))
		{
			if ((num & values[num2]) == values[num2])
			{
				num -= values[num2];
				if (!flag)
				{
					stringBuilder.Insert(0, ", ");
				}
				stringBuilder.Insert(0, names[num2]);
				flag = false;
			}
			num2--;
		}
		if (num != 0)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}
		if (num3 != 0)
		{
			return stringBuilder.ToString();
		}
		if (values.Length > 0 && values[0] == 0)
		{
			return names[0];
		}
		return 0.ToString(CultureInfo.InvariantCulture);
	}

	private static string ToStringNoFlags(this IEdmEnumType enumType, long value)
	{
		enumType.GetCachedValuesAndNames(out var values, out var names, getValues: true, getNames: true);
		ulong value2 = (ulong)value;
		int num = Array.BinarySearch(values, value2);
		if (num < 0)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}
		return names[num];
	}

	private static void GetCachedValuesAndNames(this IEdmEnumType enumType, out ulong[] values, out string[] names, bool getValues, bool getNames)
	{
		HashEntry hashEntry = GetHashEntry(enumType);
		values = hashEntry.Values;
		if (values != null)
		{
			getValues = false;
		}
		names = hashEntry.Names;
		if (names != null)
		{
			getNames = false;
		}
		if (getValues || getNames)
		{
			GetEnumValuesAndNames(enumType, ref values, ref names, getValues, getNames);
			if (getValues)
			{
				hashEntry.Values = values;
			}
			if (getNames)
			{
				hashEntry.Names = names;
			}
		}
	}

	private static void GetEnumValuesAndNames(IEdmEnumType enumType, ref ulong[] values, ref string[] names, bool getValues, bool getNames)
	{
		Dictionary<string, ulong> dictionary = new Dictionary<string, ulong>();
		foreach (IEdmEnumMember member in enumType.Members)
		{
			IEdmEnumMemberValue value = member.Value;
			if (value != null)
			{
				dictionary.Add(member.Name, (ulong)value.Value);
			}
		}
		Dictionary<string, ulong> source = dictionary.OrderBy((KeyValuePair<string, ulong> d) => d.Value).ToDictionary((KeyValuePair<string, ulong> d) => d.Key, (KeyValuePair<string, ulong> d) => d.Value);
		values = source.Select((KeyValuePair<string, ulong> d) => d.Value).ToArray();
		names = source.Select((KeyValuePair<string, ulong> d) => d.Key).ToArray();
	}

	private static HashEntry GetHashEntry(IEdmEnumType enumType)
	{
		if (fieldInfoHash.Count > 100)
		{
			lock (fieldInfoHash)
			{
				if (fieldInfoHash.Count > 100)
				{
					fieldInfoHash.Clear();
				}
			}
		}
		return EdmUtil.DictionaryGetOrUpdate(fieldInfoHash, enumType, (IEdmEnumType type) => new HashEntry(null, null));
	}
}
