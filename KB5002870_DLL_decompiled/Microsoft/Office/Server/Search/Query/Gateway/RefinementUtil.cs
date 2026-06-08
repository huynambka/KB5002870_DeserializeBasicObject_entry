using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Search.Extended.Query.Result;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class RefinementUtil
{
	internal const string REFINER_PARAM_DISCRETIZE = "discretize";

	internal const string REFINER_PARAM_CUTOFF = "cutoff";

	internal const string REFINER_PARAM_SORT = "sort";

	private const string DISCRETIZE_DATE_FORMAT = "yyyy-MM-dd";

	private const string DISCRETIZE_MANUAL = "manual";

	private static readonly IFormatProvider DISCRETIZE_CALENDAR_INFO = new CultureInfo("en-US");

	private static readonly Regex NumericRefinementPattern = new Regex("\\[(-?\\d+)?\\;(-?\\d+)?\\]", RegexOptions.Compiled);

	private static readonly Regex DateRefinementPattern = new Regex("\\[(?:(\\d{4})-(\\d{2})-(\\d{2}).*)?\\;(?:(\\d{4})-(\\d{2})-(\\d{2}).*)?\\]", RegexOptions.Compiled);

	public static string GetRefinerParameter(string refiner, IList<ManagedPropertyCustomFilter> customFilters, Dictionary<string, string> constraints)
	{
		return GetRefinerParameter(refiner, customFilters, constraints, DateTime.Today);
	}

	internal static string GetRefinerParameter(string refiner, IList<ManagedPropertyCustomFilter> customFilters, Dictionary<string, string> constraints, DateTime startDate)
	{
		string discretize = ParseCustomFilters(customFilters, startDate);
		string cutoff = ((constraints != null && constraints.ContainsKey("cutoff")) ? constraints["cutoff"] : null);
		string sorting = ((constraints != null && constraints.ContainsKey("sort")) ? constraints["sort"] : null);
		return AddRefinerParameters(refiner, discretize, cutoff, sorting);
	}

	internal static string ParseCustomFilters(IList<ManagedPropertyCustomFilter> customFilters)
	{
		return ParseCustomFilters(customFilters, DateTime.Today);
	}

	internal static string ParseCustomFilters(IList<ManagedPropertyCustomFilter> customFilters, DateTime startDate)
	{
		if (customFilters == null || customFilters.Count == 0)
		{
			return null;
		}
		List<float> list = new List<float>();
		List<DateTime> list2 = new List<DateTime>();
		foreach (ManagedPropertyCustomFilter customFilter in customFilters)
		{
			if (!customFilter.MappingType.Equals("rangemapping"))
			{
				continue;
			}
			if (customFilter.DataType.Equals("date"))
			{
				if (!list2.Contains(customFilter.DateValue1) && customFilter.DateValue1.Year > 1 && customFilter.DateValue1.Year < 9999)
				{
					list2.Add(customFilter.DateValue1);
				}
				if (!list2.Contains(customFilter.DateValue2) && customFilter.DateValue2.Year > 1 && customFilter.DateValue2.Year < 9999)
				{
					list2.Add(customFilter.DateValue2);
				}
			}
			else if (customFilter.DataType.Equals("numeric"))
			{
				if (!list.Contains(customFilter.NumericValue1))
				{
					list.Add(customFilter.NumericValue1);
				}
				if (!list.Contains(customFilter.NumericValue2))
				{
					list.Add(customFilter.NumericValue2);
				}
			}
		}
		if (list.Count == 0 && list2.Count == 0)
		{
			return null;
		}
		if (list.Count > 0 && list2.Count > 0)
		{
			ULS.SendTraceTag(1684814199u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "RefinementUtil::ParseCustomFilters--There should be no mixed data types for a category's custom filter definition");
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder("manual");
		if (list.Count > 0)
		{
			list.Sort();
			foreach (float item in list)
			{
				float num = item;
				int num2 = ((num > 2.1474836E+09f) ? int.MaxValue : ((num < -2.1474836E+09f) ? int.MinValue : ((int)num)));
				stringBuilder.Append("/");
				stringBuilder.Append(num2.ToString());
			}
		}
		else if (list2.Count > 0)
		{
			list2.Sort();
			TimeSpan value = DateTime.Today.Subtract(startDate);
			foreach (DateTime item2 in list2)
			{
				if (item2.Year != 0)
				{
					stringBuilder.Append("/");
					stringBuilder.Append(item2.Subtract(value).ToString("yyyy-MM-dd", DISCRETIZE_CALENDAR_INFO));
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal static string AddRefinerParameters(string refiner, string discretize, string cutoff, string sorting)
	{
		if (string.IsNullOrEmpty(refiner))
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(discretize))
		{
			dictionary["discretize"] = discretize;
		}
		if (!string.IsNullOrEmpty(cutoff) && !"//".Equals(cutoff) && !"sitename".Equals(refiner, StringComparison.OrdinalIgnoreCase))
		{
			dictionary["cutoff"] = cutoff;
		}
		if (!string.IsNullOrEmpty(sorting) && !sorting.StartsWith("custom", StringComparison.OrdinalIgnoreCase))
		{
			dictionary["sort"] = sorting.ToLowerInvariant().Replace("numericvalue", "number");
		}
		if (dictionary.Count != 0)
		{
			return FormatRefiner(refiner, dictionary);
		}
		return refiner;
	}

	internal static string FormatRefiner(string refiner, Dictionary<string, string> refinerParameters)
	{
		StringBuilder stringBuilder = new StringBuilder(refiner);
		stringBuilder.Append('(');
		int num = 0;
		foreach (string key in refinerParameters.Keys)
		{
			if (num++ > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(key);
			stringBuilder.Append('=');
			stringBuilder.Append(refinerParameters[key]);
		}
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	internal static string GetRefinementNameFromToken(string token)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = "RefinementUtil::GetRefinementNameFromToken";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			return GetRefinementFromToken(token).Name;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static IRefinement GetRefinement(string label, string property, string value)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		return (IRefinement)new Refinement(label, property, value);
	}

	internal static string GetRefinementToken(string label, string property, string value)
	{
		return GetRefinement(label, property, value).Token;
	}

	internal static void GetRefinementTokenData(string token, out string label, out string property, out string value)
	{
		IRefinement refinementFromToken = GetRefinementFromToken(token);
		label = refinementFromToken.Name;
		property = refinementFromToken.Field;
		value = refinementFromToken.Value;
	}

	private static IRefinement GetRefinementFromToken(string token)
	{
		return RefinementFactory.CreateRefinement(token);
	}

	internal static IDictionary<string, IList<RefinementInterval>> GetCustomRefinementIntervals(RefinementManager refinementManager)
	{
		return GetCustomRefinementIntervals(refinementManager, DateTime.Today);
	}

	internal static IDictionary<string, IList<RefinementInterval>> GetCustomRefinementIntervals(RefinementManager refinementManager, DateTime startDate)
	{
		ManagedPropertyFilterGenerator managedPropertyFilterGenerator = (ManagedPropertyFilterGenerator)refinementManager.GetRegisteredFilterGeneratorByFilterType(ManagedPropertyFilterGenerator.FilterType);
		StringCollection refinementProperties = refinementManager.RefinementProperties;
		IDictionary<string, IList<RefinementInterval>> dictionary = new Dictionary<string, IList<RefinementInterval>>(refinementProperties.Count);
		StringEnumerator enumerator = refinementProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				List<ManagedPropertyCustomFilter> customFilters = managedPropertyFilterGenerator.GetCustomFilters(current);
				if (customFilters == null || customFilters.Count == 0)
				{
					continue;
				}
				IList<RefinementInterval> list = new List<RefinementInterval>(customFilters.Count);
				foreach (ManagedPropertyCustomFilter item in customFilters)
				{
					if ("date".Equals(item.DataType, StringComparison.InvariantCultureIgnoreCase))
					{
						TimeSpan value = DateTime.Today.Subtract(startDate);
						DateTime lowerDate = ((item.DateValue1.Year == 1 || item.DateValue1.Year == 9999) ? item.DateValue1 : item.DateValue1.Subtract(value));
						DateTime upperDate = ((item.DateValue2.Year == 1 || item.DateValue2.Year == 9999) ? item.DateValue2 : item.DateValue2.Subtract(value));
						list.Add(new DateRefinementInterval(lowerDate, upperDate)
						{
							CustomValue = item.CustomValue
						});
					}
					else if ("numeric".Equals(item.DataType, StringComparison.InvariantCultureIgnoreCase))
					{
						list.Add(new NumericRefinementInterval(ToInt(item.NumericValue1), ToInt(item.NumericValue2))
						{
							CustomValue = item.CustomValue
						});
					}
				}
				if (list.Count > 0)
				{
					dictionary[current] = list;
				}
			}
			return dictionary;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static int ToInt(float f)
	{
		if (!(f > 2.1474836E+09f))
		{
			if (!(f < -2.1474836E+09f))
			{
				return (int)f;
			}
			return int.MinValue;
		}
		return int.MaxValue;
	}

	internal static IList<RefinementInterval> ExtractRefinementIntervals(IModifier[] refinements)
	{
		IList<RefinementInterval> list = new List<RefinementInterval>(refinements.Length);
		foreach (IModifier val in refinements)
		{
			Match match = NumericRefinementPattern.Match(val.Value);
			if (match.Success)
			{
				list.Add(new NumericRefinementInterval(match.Groups[1].Success ? int.Parse(match.Groups[1].Captures[0].Value) : int.MinValue, match.Groups[2].Success ? int.Parse(match.Groups[2].Captures[0].Value) : int.MaxValue));
				continue;
			}
			match = DateRefinementPattern.Match(val.Value);
			if (match.Success)
			{
				list.Add(new DateRefinementInterval(ExtractDate(match, 0, DateTime.MinValue), ExtractDate(match, 3, DateTime.MaxValue)));
			}
		}
		return list;
	}

	private static DateTime ExtractDate(Match match, int groupOffset, DateTime fallback)
	{
		if (match.Groups[groupOffset + 1].Success && match.Groups[groupOffset + 2].Success && match.Groups[groupOffset + 3].Success)
		{
			try
			{
				return new DateTime(int.Parse(match.Groups[groupOffset + 1].Captures[0].Value), int.Parse(match.Groups[groupOffset + 2].Captures[0].Value), int.Parse(match.Groups[groupOffset + 3].Captures[0].Value));
			}
			catch (ArgumentOutOfRangeException)
			{
				if (match.Groups[groupOffset + 2].Captures[0].Value.Equals("2") && match.Groups[groupOffset + 3].Captures[0].Value.Equals("29"))
				{
					return new DateTime(int.Parse(match.Groups[groupOffset + 1].Captures[0].Value), 2, 28);
				}
			}
		}
		return fallback;
	}

	internal static IList<int> FindSubRefinements(IList<RefinementInterval> backendRefinements, RefinementInterval frontendRefinement)
	{
		IList<int> list = new List<int>(backendRefinements.Count);
		for (int i = 0; i < backendRefinements.Count; i++)
		{
			if (frontendRefinement.Contains(backendRefinements[i]))
			{
				list.Add(i);
			}
		}
		return list;
	}
}
