using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.PerformancePoint.Common.Calculation;
using Microsoft.PerformancePoint.Scorecards.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards;

public class QueryResult : DictionaryBase
{
	private Dictionary<string, string> keyTocalculatedMemberNameMappings = new Dictionary<string, string>();

	public KpiMeasureValue this[string key]
	{
		get
		{
			return base.Dictionary[key] as KpiMeasureValue;
		}
		set
		{
			base.Dictionary[key] = value;
		}
	}

	public ICollection Keys => base.Dictionary.Keys;

	public ICollection Values => base.Dictionary.Values;

	public Dictionary<string, string> KeyTocalculatedMemberNameMappings => keyTocalculatedMemberNameMappings;

	public BpmException ResultException { get; set; }

	public QueryResult()
	{
		ResultException = null;
	}

	public void Add(string key, KpiMeasureValue value)
	{
		base.Dictionary.Add(key, value);
	}

	public bool Contains(string key)
	{
		return base.Dictionary.Contains(key);
	}

	public void Remove(string key)
	{
		base.Dictionary.Remove(key);
	}

	public virtual void CopyTo(QueryResult[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		base.Dictionary.CopyTo(array, index);
	}

	public KpiValue GetKpiValue(Kpi kpi, string slice, IGlobalCache localCache)
	{
		return GetKpiValueInternal(kpi, slice, localCache, null);
	}

	public KpiValue GetKpiValue(Kpi kpi, string slice, IGlobalCache localCache, TargetCollection targets)
	{
		return GetKpiValueInternal(kpi, slice, localCache, targets);
	}

	public static void ExtractQueryResultEmbeddedSymbols(string displayValue, NumberFormatInfo cultureNumberFormat, ref string leftSymbol, ref string rightSymbol)
	{
		leftSymbol = null;
		rightSymbol = null;
		if (string.IsNullOrEmpty(displayValue) || cultureNumberFormat == null)
		{
			return;
		}
		List<string> list = new List<string>();
		list.Add(cultureNumberFormat.CurrencySymbol);
		list.Add(cultureNumberFormat.PercentSymbol);
		list.Add(cultureNumberFormat.NumberDecimalSeparator);
		list.Add(cultureNumberFormat.NumberGroupSeparator);
		list.Add(cultureNumberFormat.NegativeSign);
		IEnumerable<string> comparableNativeDigits = GetComparableNativeDigits(cultureNumberFormat, displayValue);
		if (comparableNativeDigits != null)
		{
			list.AddRange(comparableNativeDigits);
		}
		int num = -1;
		int num2 = -1;
		foreach (string item in list)
		{
			int num3 = displayValue.IndexOf(item, StringComparison.Ordinal);
			if (-1 != num3 && (-1 == num || num > num3))
			{
				num = num3;
			}
			num3 = displayValue.LastIndexOf(item, StringComparison.Ordinal);
			if (-1 != num3 && (-1 == num2 || num2 < num3 + item.Length))
			{
				num2 = num3 + item.Length;
			}
		}
		if (num > 0)
		{
			leftSymbol = displayValue.Substring(0, num);
		}
		if (-1 != num2 && num2 < displayValue.Length)
		{
			rightSymbol = displayValue.Substring(num2);
		}
	}

	private static IEnumerable<string> GetComparableNativeDigits(NumberFormatInfo cultureNumberFormat, string displayValue)
	{
		IEnumerable<string> result = null;
		if (ContainsComparableNativeDigits(cultureNumberFormat, displayValue))
		{
			result = cultureNumberFormat.NativeDigits;
		}
		else
		{
			List<CultureInfo> list = new List<CultureInfo>();
			list.Add(CultureInfo.InvariantCulture);
			list.Add(new CultureInfo(1025));
			list.Add(new CultureInfo(1042));
			list.Add(new CultureInfo(1054));
			foreach (CultureInfo item in list)
			{
				if (ContainsComparableNativeDigits(item.NumberFormat, displayValue))
				{
					result = item.NumberFormat.NativeDigits;
					break;
				}
			}
		}
		return result;
	}

	private static bool ContainsComparableNativeDigits(NumberFormatInfo cultureNumberFormat, string displayValue)
	{
		bool result = false;
		List<string> list = new List<string>(cultureNumberFormat.NativeDigits.Length);
		list.AddRange(cultureNumberFormat.NativeDigits);
		for (int i = 0; i < displayValue.Length; i++)
		{
			if (char.IsDigit(displayValue, i) && list.Contains(displayValue.Substring(i, 1)))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static string BuildKey(string measureGuid, string slice)
	{
		if (slice == null)
		{
			throw new ArgumentNullException("slice");
		}
		slice = slice.Replace('[', '{');
		slice = slice.Replace(']', '}');
		return string.Format(CultureInfo.CurrentCulture, "[Measures].[{0}_{1}]", new object[2] { measureGuid, slice });
	}

	public static string BuildKey(KpiMeasure kpiMeasure, string sliceUniqueName)
	{
		if (kpiMeasure == null)
		{
			throw new ArgumentNullException("kpiMeasure");
		}
		return BuildKey(kpiMeasure.OwnerKpiLocation.HashGuid.ToString() + "_" + kpiMeasure.Guid.ToString(), sliceUniqueName);
	}

	public static string BuildDataSourceKey(RepositoryLocation dataSourceLocation)
	{
		if (RepositoryLocation.IsNullOrEmpty(dataSourceLocation))
		{
			throw new ArgumentNullException("dataSourceLocation");
		}
		return string.Format(CultureInfo.CurrentCulture, "DS_{0}", new object[1] { dataSourceLocation.ToString() });
	}

	private KpiValue GetKpiCalculatedTargetValue(KpiValue kpiValue, Kpi kpi, string slice, IGlobalCache localCache, Target target)
	{
		TargetValue targetValue = new TargetValue(localCache);
		targetValue.IsInError = true;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		ScorecardExpressionParser scorecardExpressionParser = new ScorecardExpressionParser();
		((ExpressionParser)scorecardExpressionParser).CurrentCulture = invariantCulture;
		foreach (AliasInfo item in target.CalcFormulaInfo.AliasInfoCollection)
		{
			TargetValue targetValue2 = null;
			if (item.AliasCalculationInfo.DataSourceLocation.IsFixedValuesDataSource())
			{
				targetValue2 = new TargetValue(localCache);
				targetValue2.CurrentValue = item.AliasCalculationInfo.ModelCurrent;
				scorecardExpressionParser.Resolver.Add(item.AliasName, targetValue2.CurrentValue);
				continue;
			}
			KpiMeasureValue kpiMeasureValue = null;
			string key = BuildDataSourceKey(item.AliasCalculationInfo.DataSourceLocation);
			if (this[key] == null)
			{
				kpiMeasureValue = new KpiMeasureValue(localCache);
				kpiMeasureValue.IsInError = true;
			}
			else
			{
				string key2 = BuildKey(item.AliasCalculationInfo.OwnerKpiLocation.HashGuid.ToString() + "_" + item.AliasCalculationInfo.Guid.ToString(), slice);
				if (keyTocalculatedMemberNameMappings.ContainsKey(key2))
				{
					string key3 = keyTocalculatedMemberNameMappings[key2];
					kpiMeasureValue = this[key3];
				}
				if (kpiMeasureValue == null)
				{
					kpiMeasureValue = new KpiMeasureValue(localCache);
					kpiMeasureValue.IsNull = true;
				}
			}
			targetValue2 = new TargetValue(kpiMeasureValue);
			if (!targetValue2.IsInError)
			{
				scorecardExpressionParser.Resolver.Add(item.AliasName, targetValue2.CurrentValue);
			}
		}
		object obj = null;
		try
		{
			obj = ((ExpressionParser)scorecardExpressionParser).Evaluate(target.CalcFormulaInfo.Formula);
			if (obj != null)
			{
				targetValue.CurrentValue = (decimal)obj;
				targetValue.IsInError = false;
			}
			else
			{
				targetValue.IsNull = true;
				targetValue.IsInError = false;
			}
		}
		catch
		{
			targetValue = new TargetValue(localCache);
			targetValue.IsInError = true;
		}
		if (target.StatedScore != null)
		{
			targetValue.IsNull = true;
			targetValue.IsInError = true;
			SetTargetScoreValue(target, targetValue, slice);
		}
		if (targetValue != null)
		{
			targetValue.BaseKpiMeasureId = target.Guid;
			targetValue.BaseKpiLocation = kpi.Location;
			KpiMeasure kpiMeasure = kpi.Actuals.IndexOfGuidSafe(target.RelatedActualId);
			if (kpiMeasure != null)
			{
				targetValue.RelatedActual = kpiValue.Actuals[kpiMeasure.Name.Text];
			}
			kpiValue.Targets.Add(targetValue);
		}
		return kpiValue;
	}

	private KpiValue GetKpiCalculatedActualValue(KpiValue kpiValue, Kpi kpi, string slice, IGlobalCache localCache, KpiMeasure actual)
	{
		ScorecardExpressionParser scorecardExpressionParser = new ScorecardExpressionParser();
		((ExpressionParser)scorecardExpressionParser).CurrentCulture = CultureInfo.InvariantCulture;
		ScorecardExpressionParser scorecardExpressionParser2 = scorecardExpressionParser;
		foreach (AliasInfo item in actual.CalcFormulaInfo.AliasInfoCollection)
		{
			KpiMeasure aliasCalculationInfo = item.AliasCalculationInfo;
			KpiMeasureValue kpiMeasureValue = null;
			if (aliasCalculationInfo.DataSourceLocation.IsFixedValuesDataSource())
			{
				KpiMeasureValue kpiMeasureValue2 = new KpiMeasureValue();
				kpiMeasureValue2.LocalCache = localCache;
				kpiMeasureValue2.CurrentValue = aliasCalculationInfo.ModelCurrent;
				kpiMeasureValue = kpiMeasureValue2;
				scorecardExpressionParser2.Resolver.Add(item.AliasName, kpiMeasureValue.CurrentValue);
				continue;
			}
			string key = BuildDataSourceKey(aliasCalculationInfo.DataSourceLocation);
			if (this[key] == null)
			{
				KpiMeasureValue kpiMeasureValue3 = new KpiMeasureValue();
				kpiMeasureValue3.LocalCache = localCache;
				kpiMeasureValue3.IsInError = true;
				kpiMeasureValue = kpiMeasureValue3;
				kpiValue.IsInError = true;
				continue;
			}
			string key2 = BuildKey(aliasCalculationInfo.OwnerKpiLocation.HashGuid.ToString() + "_" + aliasCalculationInfo.Guid.ToString(), slice);
			if (keyTocalculatedMemberNameMappings.ContainsKey(key2))
			{
				string key3 = keyTocalculatedMemberNameMappings[key2];
				kpiMeasureValue = this[key3];
			}
			if (kpiMeasureValue == null)
			{
				KpiMeasureValue kpiMeasureValue4 = new KpiMeasureValue();
				kpiMeasureValue4.LocalCache = localCache;
				kpiMeasureValue4.IsNull = true;
				kpiMeasureValue = kpiMeasureValue4;
			}
			else
			{
				if (kpiMeasureValue.IsInError)
				{
					kpiValue.IsInError = true;
				}
				scorecardExpressionParser2.Resolver.Add(item.AliasName, kpiMeasureValue.CurrentValue);
			}
		}
		KpiMeasureValue kpiMeasureValue5 = new KpiMeasureValue();
		kpiMeasureValue5.LocalCache = localCache;
		kpiMeasureValue5.IsInError = true;
		kpiMeasureValue5.BaseKpiMeasureId = actual.Guid;
		kpiMeasureValue5.BaseKpiLocation = kpi.Location;
		KpiMeasureValue kpiMeasureValue6 = kpiMeasureValue5;
		try
		{
			object obj = ((ExpressionParser)scorecardExpressionParser2).Evaluate(actual.CalcFormulaInfo.Formula);
			if (obj != null)
			{
				kpiMeasureValue6.CurrentValue = (decimal)obj;
			}
			else
			{
				kpiMeasureValue6.IsNull = true;
			}
			kpiMeasureValue6.IsInError = false;
		}
		catch
		{
			kpiValue.IsInError = true;
		}
		finally
		{
			if (kpiMeasureValue6 != null)
			{
				kpiValue.Actuals.Add(kpiMeasureValue6);
			}
		}
		return kpiValue;
	}

	private KpiValue GetKpiTargetValue(KpiValue kpiValue, Kpi kpi, string slice, IGlobalCache localCache, Target target)
	{
		TargetValue targetValue;
		if (target.ValueSource != ValueSources.Default && target.ValueSource != ValueSources.SourceData && target.ValueSource != ValueSources.Text && string.IsNullOrEmpty(slice))
		{
			targetValue = new TargetValue(localCache);
			targetValue.IsNull = true;
		}
		else if (target.DataSourceLocation.IsFixedValuesDataSource())
		{
			targetValue = new TargetValue(localCache);
			targetValue.CurrentValue = target.ModelCurrent;
		}
		else
		{
			KpiMeasureValue kpiMeasureValue = null;
			string key = BuildDataSourceKey(target.DataSourceLocation);
			if (this[key] == null)
			{
				kpiMeasureValue = new KpiMeasureValue(localCache);
				kpiMeasureValue.IsInError = true;
			}
			else
			{
				string key2 = BuildKey(target.OwnerKpiLocation.HashGuid.ToString() + "_" + target.Guid.ToString(), slice);
				if (keyTocalculatedMemberNameMappings.ContainsKey(key2))
				{
					string key3 = keyTocalculatedMemberNameMappings[key2];
					kpiMeasureValue = this[key3];
				}
				if (kpiMeasureValue == null)
				{
					kpiMeasureValue = new KpiMeasureValue(localCache);
					kpiMeasureValue.IsNull = true;
				}
			}
			targetValue = new TargetValue(kpiMeasureValue);
		}
		if (target.StatedScore != null)
		{
			SetTargetScoreValue(target, targetValue, slice);
		}
		targetValue.BaseKpiMeasureId = target.Guid;
		targetValue.BaseKpiLocation = kpi.Location;
		KpiMeasure kpiMeasure = kpi.Actuals.IndexOfGuidSafe(target.RelatedActualId);
		if (kpiMeasure != null)
		{
			targetValue.RelatedActual = kpiValue.Actuals[kpiMeasure.Name.Text];
		}
		kpiValue.Targets.Add(targetValue);
		return kpiValue;
	}

	private KpiValue GetKpiActualValue(KpiValue kpiValue, Kpi kpi, string slice, IGlobalCache localCache, KpiMeasure actual)
	{
		KpiMeasureValue kpiMeasureValue = null;
		if (actual.DataSourceLocation.IsFixedValuesDataSource())
		{
			kpiMeasureValue = new KpiMeasureValue(localCache);
			kpiMeasureValue.CurrentValue = actual.ModelCurrent;
		}
		else
		{
			string key = BuildDataSourceKey(actual.DataSourceLocation);
			if (this[key] == null)
			{
				kpiMeasureValue = new KpiMeasureValue(localCache);
				kpiMeasureValue.IsInError = true;
				kpiValue.IsInError = true;
			}
			else
			{
				string key2 = BuildKey(kpi.Location.HashGuid.ToString() + "_" + actual.Guid.ToString(), slice);
				if (keyTocalculatedMemberNameMappings.ContainsKey(key2))
				{
					string key3 = keyTocalculatedMemberNameMappings[key2];
					kpiMeasureValue = this[key3];
				}
				if (kpiMeasureValue == null)
				{
					kpiMeasureValue = new KpiMeasureValue(localCache);
					kpiMeasureValue.IsNull = true;
				}
			}
			if (kpiMeasureValue != null && kpiMeasureValue.IsInError)
			{
				kpiValue.IsInError = true;
			}
		}
		if (kpiMeasureValue != null)
		{
			kpiMeasureValue.BaseKpiMeasureId = actual.Guid;
			kpiMeasureValue.BaseKpiLocation = kpi.Location;
			kpiValue.Actuals.Add(kpiMeasureValue);
		}
		return kpiValue;
	}

	private KpiValue GetKpiValueInternal(Kpi kpi, string slice, IGlobalCache localCache, TargetCollection targets)
	{
		KpiValue kpiValue = new KpiValue(localCache);
		kpiValue.BaseKpiLocation = kpi.Location;
		foreach (KpiMeasure actual in kpi.Actuals)
		{
			kpiValue = ((actual.CalcFormulaInfo != null) ? GetKpiCalculatedActualValue(kpiValue, kpi, slice, localCache, actual) : GetKpiActualValue(kpiValue, kpi, slice, localCache, actual));
		}
		if (targets == null)
		{
			targets = kpi.Targets;
		}
		foreach (Target target in targets)
		{
			kpiValue = ((target.CalcFormulaInfo != null) ? GetKpiCalculatedTargetValue(kpiValue, kpi, slice, localCache, target) : GetKpiTargetValue(kpiValue, kpi, slice, localCache, target));
		}
		kpiValue.ComputeScore(isLeaf: true);
		return kpiValue;
	}

	private void SetTargetScoreValue(Target target, TargetValue targetValue, string slice)
	{
		if (target.StatedScore.DataSourceLocation.IsFixedValuesDataSource())
		{
			targetValue.StatedScoreValue = target.StatedScore.ModelCurrent;
			targetValue.IsStatedScoreInError = false;
			targetValue.IsStatedScoreNull = false;
			targetValue.IsNull = false;
			targetValue.IsInError = false;
			return;
		}
		string key = BuildDataSourceKey(target.StatedScore.DataSourceLocation);
		if (this[key] == null)
		{
			targetValue.StatedScoreValue = decimal.MinValue;
			targetValue.IsStatedScoreInError = true;
			targetValue.IsStatedScoreNull = true;
			return;
		}
		string key2 = BuildKey(target.StatedScore.OwnerKpiLocation.HashGuid.ToString() + "_" + target.StatedScore.Guid.ToString(), slice);
		if (keyTocalculatedMemberNameMappings.ContainsKey(key2))
		{
			string key3 = keyTocalculatedMemberNameMappings[key2];
			KpiMeasureValue kpiMeasureValue = this[key3];
			if (kpiMeasureValue != null)
			{
				targetValue.StatedScoreValue = kpiMeasureValue.CurrentValue;
				targetValue.IsStatedScoreInError = kpiMeasureValue.IsInError;
				targetValue.IsStatedScoreNull = kpiMeasureValue.IsNull;
			}
			else
			{
				targetValue.StatedScoreValue = decimal.MinValue;
				targetValue.IsStatedScoreInError = false;
				targetValue.IsStatedScoreNull = true;
			}
		}
		else
		{
			targetValue.StatedScoreValue = decimal.MinValue;
			targetValue.IsStatedScoreInError = false;
			targetValue.IsStatedScoreNull = true;
		}
	}
}
