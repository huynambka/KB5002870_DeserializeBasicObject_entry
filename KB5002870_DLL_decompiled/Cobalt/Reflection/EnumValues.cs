using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Cobalt.Reflection;

public static class EnumValues<TEnum> where TEnum : struct
{
	public static readonly System.Collections.Immutable.ImmutableArray<TEnum> Values;

	public static readonly System.Collections.Immutable.ImmutableArray<string> Names;

	public static readonly ImmutableDictionary<string, TEnum> NamesToValues;

	static EnumValues()
	{
		Values = System.Collections.Immutable.ImmutableArray.ToImmutableArray<TEnum>(Enum.GetValues(typeof(TEnum)).Cast<TEnum>());
		Names = System.Collections.Immutable.ImmutableArray.ToImmutableArray<string>((IEnumerable<string>)Enum.GetNames(typeof(TEnum)));
		Builder<string, TEnum> val = ImmutableDictionary.CreateBuilder<string, TEnum>((IEqualityComparer<string>)StringComparer.InvariantCultureIgnoreCase);
		for (int i = 0; i < Math.Min(Values.Length, Names.Length); i = checked(i + 1))
		{
			((Builder<string, string>)(object)val)[Names[i]] = (string)Values[i];
		}
		NamesToValues = ((Builder<string, string>)(object)val).ToImmutable();
	}
}
