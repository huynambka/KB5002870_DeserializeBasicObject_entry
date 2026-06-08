using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Converter;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class EnumComparer
{
	private sealed class EnumIntValueComparer<E> : IEqualityComparer<E> where E : struct
	{
		internal EnumIntValueComparer()
		{
		}

		bool IEqualityComparer<E>.Equals(E left, E right)
		{
			return (int)(object)left == (int)(object)right;
		}

		int IEqualityComparer<E>.GetHashCode(E key)
		{
			return (int)(object)key;
		}
	}

	private sealed class EnumIntValueComparerCssClassType : IEqualityComparer<CssClassType>
	{
		bool IEqualityComparer<CssClassType>.Equals(CssClassType left, CssClassType right)
		{
			return left == right;
		}

		int IEqualityComparer<CssClassType>.GetHashCode(CssClassType key)
		{
			return (int)key;
		}
	}

	private sealed class EnumIntValueComparerBrowserType : IEqualityComparer<BrowserType>
	{
		bool IEqualityComparer<BrowserType>.Equals(BrowserType left, BrowserType right)
		{
			return left == right;
		}

		int IEqualityComparer<BrowserType>.GetHashCode(BrowserType key)
		{
			return (int)key;
		}
	}

	private sealed class EnumIntValueComparerRuleSetType : IEqualityComparer<RuleSetType>
	{
		bool IEqualityComparer<RuleSetType>.Equals(RuleSetType left, RuleSetType right)
		{
			return left == right;
		}

		int IEqualityComparer<RuleSetType>.GetHashCode(RuleSetType key)
		{
			return (int)key;
		}
	}

	private static EnumIntValueComparerCssClassType CssClassComparer = new EnumIntValueComparerCssClassType();

	internal static IEqualityComparer<T> IntValue<T>(T value) where T : struct
	{
		return new EnumIntValueComparer<T>();
	}

	internal static IEqualityComparer<CssClassType> IntValue(CssClassType value)
	{
		return CssClassComparer;
	}

	internal static IEqualityComparer<BrowserType> IntValue(BrowserType value)
	{
		return new EnumIntValueComparerBrowserType();
	}

	internal static IEqualityComparer<RuleSetType> IntValue(RuleSetType value)
	{
		return new EnumIntValueComparerRuleSetType();
	}
}
