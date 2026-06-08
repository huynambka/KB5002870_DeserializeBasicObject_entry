using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal static class VersionHelper
{
	private static readonly char[] DefaultSeparator = new char[5] { ';', ',', ' ', '\n', '\r' };

	public static Version CalculateMinimumRequiredVersion(RulePackageData data, IVersionTable versionTable)
	{
		return Max(CalculateVersion(data.Rule, versionTable), CalculateVersion((data.PropertiesData != null) ? data.PropertiesData.TextPropertiesData : null, versionTable), CalculateVersion((data.PropertiesData != null) ? data.PropertiesData.NumericPropertiesData : null, versionTable), CalculateVersion((data.PropertiesData != null) ? data.PropertiesData.FunctionalPropertiesData : null, versionTable), CalculateVersion((data.PropertiesData != null) ? data.PropertiesData.TextScanPropertiesData : null, versionTable));
	}

	private static Version CalculateVersion(PolicyRuleData data, IVersionTable versionTable)
	{
		if (data == null)
		{
			return new Version();
		}
		return Max(CalculateVersion(data.ConditionData, versionTable), CalculateVersion(data.ActionsData, versionTable));
	}

	private static Version CalculateVersion(ConditionData data, IVersionTable versionTable)
	{
		if (!versionTable.TryGetPredicateVersion(data.Name, out var version))
		{
			throw new PolicyEvaluationPermanentException($"Unknown predicate {data.Name}");
		}
		foreach (ConditionData item in data.SubConditionsData ?? EmptyCollections<ConditionData>.EmptyList)
		{
			version = Max(version, CalculateVersion(item, versionTable));
		}
		return Max(version, CalculateVersion(FindBuiltInProperties(data.Properties), versionTable));
	}

	private static Version CalculateVersion(List<ActionData> data, IVersionTable versionTable)
	{
		Version version = new Version();
		foreach (ActionData item in data ?? EmptyCollections<ActionData>.EmptyList)
		{
			version = Max(version, CalculateVersion(item, versionTable));
		}
		return version;
	}

	private static Version CalculateVersion(ActionData data, IVersionTable versionTable)
	{
		if (!versionTable.TryGetActionVersion(data.Name, out var version))
		{
			throw new PolicyEvaluationPermanentException($"Unknown action {data.Name}");
		}
		return Max(version, CalculateVersion(FindBuiltInProperties(data.Properties), versionTable));
	}

	private static Version CalculateVersion(List<TextFeatureExtractorData> data, IVersionTable versionTable)
	{
		Version version = new Version();
		foreach (TextFeatureExtractorData item in data ?? EmptyCollections<TextFeatureExtractorData>.EmptyList)
		{
			version = Max(version, CalculateVersion(item, versionTable));
		}
		return version;
	}

	private static Version CalculateVersion(List<NumericFeatureExtractorData> data, IVersionTable versionTable)
	{
		Version version = new Version();
		foreach (NumericFeatureExtractorData item in data ?? EmptyCollections<NumericFeatureExtractorData>.EmptyList)
		{
			version = Max(version, CalculateVersion(item, versionTable));
		}
		return version;
	}

	private static Version CalculateVersion(List<FunctionalProcessorData> data, IVersionTable versionTable)
	{
		Version version = new Version();
		foreach (FunctionalProcessorData item in data ?? EmptyCollections<FunctionalProcessorData>.EmptyList)
		{
			version = Max(version, CalculateVersion(item, versionTable));
		}
		return version;
	}

	private static Version CalculateVersion(List<TextScanProcessorData> data, IVersionTable versionTable)
	{
		Version version = new Version();
		foreach (TextScanProcessorData item in data ?? EmptyCollections<TextScanProcessorData>.EmptyList)
		{
			version = Max(version, CalculateVersion(item, versionTable));
		}
		return version;
	}

	private static Version CalculateVersion(TextFeatureExtractorData data, IVersionTable versionTable)
	{
		if (!versionTable.TryGetTextExtractorVersion(data.Name, out var version))
		{
			throw new PolicyEvaluationPermanentException($"Unknown text feature extractor {data.Name}");
		}
		return Max(version, CalculateVersion(FindBuiltInProperties(data.Properties), versionTable));
	}

	private static Version CalculateVersion(NumericFeatureExtractorData data, IVersionTable versionTable)
	{
		if (!versionTable.TryGetNumericExtractorVersion(data.Name, out var version))
		{
			throw new PolicyEvaluationPermanentException($"Unknown numeric feature extractor {data.Name}");
		}
		return Max(version, CalculateVersion(FindBuiltInProperties(data.Properties), versionTable));
	}

	private static Version CalculateVersion(FunctionalProcessorData data, IVersionTable versionTable)
	{
		if (!versionTable.TryGetFunctionalProcessorVersion(data.Name, out var version))
		{
			throw new PolicyEvaluationPermanentException($"Unknown functional processor {data.Name}");
		}
		return Max(version, CalculateVersion(FindBuiltInProperties(data.Properties), versionTable));
	}

	private static Version CalculateVersion(TextScanProcessorData data, IVersionTable versionTable)
	{
		if (!versionTable.TryGetTextProcessorVersion(data.Name, out var version))
		{
			throw new PolicyEvaluationPermanentException($"Unknown text scan processor {data.Name}");
		}
		return Max(version, CalculateVersion(FindBuiltInProperties(data.Properties), versionTable));
	}

	private static Version CalculateVersion(IEnumerable<string> builtInProperties, IVersionTable versionTable)
	{
		Version version = new Version();
		if (builtInProperties != null)
		{
			foreach (string builtInProperty in builtInProperties)
			{
				if (versionTable.TryGetPropertyVersion(builtInProperty, out var version2))
				{
					version = Max(version, version2);
				}
			}
		}
		return version;
	}

	private static List<string> FindBuiltInProperties(IDictionary<string, string> properties)
	{
		if (properties == null)
		{
			return EmptyCollections<string>.EmptyList;
		}
		return properties.Values.SelectMany(FindBuiltInProperties).ToList();
	}

	private static IEnumerable<string> FindBuiltInProperties(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			yield break;
		}
		try
		{
			string[] array = value.Split(DefaultSeparator);
			foreach (string item in array)
			{
				string trimmedItem = item.Trim();
				if (trimmedItem.StartsWith("Item.") || trimmedItem.StartsWith("ExtendedItem."))
				{
					yield return trimmedItem;
				}
			}
		}
		finally
		{
		}
	}

	private static Version Max(Version version, params Version[] versions)
	{
		if (versions == null || versions.Length == 0)
		{
			return version;
		}
		Version version2 = version;
		foreach (Version version3 in versions)
		{
			if (version3 > version2)
			{
				version2 = version3;
			}
		}
		return version2;
	}
}
