using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ContentContainsSensitiveInformationPredicate : PredicateCondition
{
	public const string RulePackIdKey = "rulePackId";

	public const char RulePackIdSeparator = ',';

	public static readonly string OobRulePackId = Guid.Empty.ToString();

	private static readonly Version minVersionLegacy = new Version("1.00.0002.000");

	private static readonly Version minVersionGroupSupport = new Version("1.00.0007.000");

	private static readonly Version minVersionLabelSupport = new Version("1.00.0013.000");

	private readonly IClassificationRuleStore classificationStore;

	public override string Name => "containsDataClassification";

	public override Version MinimumVersion
	{
		get
		{
			if (ClassificationGroupConfig != null && ClassificationGroupConfig.Any())
			{
				if (ClassificationGroupConfig.Any((DataClassificationGroupConfig cgc) => cgc.LabelConfig != null && cgc.LabelConfig.Count > 0))
				{
					return minVersionLabelSupport;
				}
				return minVersionGroupSupport;
			}
			return minVersionLegacy;
		}
	}

	public List<DataClassificationConfig> ClassificationConfigList
	{
		get
		{
			if (ClassificationGroupConfig != null && ClassificationGroupConfig.Any())
			{
				List<DataClassificationConfig> list = new List<DataClassificationConfig>();
				{
					foreach (DataClassificationGroupConfig item in ClassificationGroupConfig)
					{
						if (!item.IsGlobalConfiguration)
						{
							list.AddRange(item.ClassificationConfig.Values.ToList());
						}
					}
					return list;
				}
			}
			return ClassificationConfig.Values.ToList();
		}
	}

	public IDictionary<Guid, DataClassificationConfig> ClassificationConfig { get; private set; }

	public IList<DataClassificationGroupConfig> ClassificationGroupConfig { get; private set; }

	public ContentContainsSensitiveInformationPredicate(List<Tuple<string, List<KeyValuePair<string, string>>>> entries, IClassificationRuleStore classificationStore)
	{
		ArgumentValidator.ThrowIfNull("classificationStore", classificationStore);
		if (entries == null || entries.Any((Tuple<string, List<KeyValuePair<string, string>>> entry) => entry == null))
		{
			throw new ArgumentNullException("entries");
		}
		this.classificationStore = classificationStore;
		Property = new Property("Item.ClassificationDiscovered", typeof(IDictionary<Guid, ClassificationResult>))
		{
			SupplementalInfo = FormatRulePackIds(entries)
		};
		base.Value = BuildValue(entries.Select((Tuple<string, List<KeyValuePair<string, string>>> e) => e.Item2).ToList());
	}

	public ContentContainsSensitiveInformationPredicate(List<Tuple<string, List<KeyValuePair<string, string>>>> sensitiveInformationEntries, List<List<KeyValuePair<string, string>>> groupConfigurationEntries, IClassificationRuleStore classificationStore)
	{
		ArgumentValidator.ThrowIfNull("classificationStore", classificationStore);
		if (sensitiveInformationEntries == null || sensitiveInformationEntries.Any((Tuple<string, List<KeyValuePair<string, string>>> entry) => entry == null))
		{
			throw new ArgumentNullException("sensitiveInformationEntries");
		}
		this.classificationStore = classificationStore;
		Property = new Property("Item.ClassificationDiscovered", typeof(IDictionary<Guid, ClassificationResult>))
		{
			SupplementalInfo = FormatRulePackIds(sensitiveInformationEntries)
		};
		List<List<KeyValuePair<string, string>>> list = new List<List<KeyValuePair<string, string>>>();
		if (groupConfigurationEntries != null)
		{
			list.AddRange(groupConfigurationEntries);
		}
		list.AddRange(sensitiveInformationEntries.Select((Tuple<string, List<KeyValuePair<string, string>>> e) => e.Item2));
		base.Value = BuildValue(list);
	}

	public ContentContainsSensitiveInformationPredicate(List<List<KeyValuePair<string, string>>> entries)
		: base(new Property("Item.ClassificationDiscovered", typeof(IDictionary<Guid, ClassificationResult>)), entries)
	{
	}

	public ContentContainsSensitiveInformationPredicate(Property property, List<List<KeyValuePair<string, string>>> entries)
		: base(property, entries)
	{
	}

	protected internal ContentContainsSensitiveInformationPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: base(Property.CreateProperty(conditionData, creationContext), conditionData.KeyValueEntries)
	{
	}

	public static ContentContainsSensitiveInformationPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new ContentContainsSensitiveInformationPredicate(conditionData, creationContext, loader);
	}

	public static string[] GetRulepackIds(Property property, int dataClassificationCount)
	{
		if (string.IsNullOrWhiteSpace(property.SupplementalInfo))
		{
			string[] array = new string[dataClassificationCount];
			for (int i = 0; i < dataClassificationCount; i++)
			{
				array[i] = OobRulePackId;
			}
			return array;
		}
		return property.SupplementalInfo.Split(',');
	}

	public static bool EvaluateNonGroupCondition(IDictionary<Guid, DataClassificationConfig> conditionValue, IDictionary<Guid, ClassificationResult> propertyValue)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("conditionValue", conditionValue);
		if (propertyValue == null || !propertyValue.Any())
		{
			return false;
		}
		foreach (Guid key in conditionValue.Keys)
		{
			if (propertyValue.TryGetValue(key, out var classificationResult) && classificationResult != null && conditionValue.TryGetValue(key, out var dataClassificationConfig) && dataClassificationConfig != null && dataClassificationConfig.Matches(classificationResult))
			{
				return true;
			}
		}
		return false;
	}

	public static bool EvaluateGroupCondition(PolicyEvaluationContext context, IList<DataClassificationGroupConfig> groupConditionValue, IDictionary<Guid, ClassificationResult> groupPropertyValue, HashSet<string> labelPropertyValue)
	{
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("groupConditionValue", groupConditionValue);
		DataClassificationGroupConfig dataClassificationGroupConfig = groupConditionValue.FirstOrDefault((DataClassificationGroupConfig g) => g.IsGlobalConfiguration);
		if (dataClassificationGroupConfig == null)
		{
			throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' is missing global evaluator operator");
		}
		List<DataClassificationGroupConfig> list = groupConditionValue.Where((DataClassificationGroupConfig group) => !group.IsGlobalConfiguration).ToList();
		if (list.Count == 0)
		{
			throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' is missing group configuration in");
		}
		DataClassificationEvaluationOperator groupEvaluationOperator = dataClassificationGroupConfig.GroupEvaluationOperator;
		return groupEvaluationOperator switch
		{
			DataClassificationEvaluationOperator.And => list.All((DataClassificationGroupConfig group) => EvaluateGroupMatch(group, groupPropertyValue, labelPropertyValue)), 
			DataClassificationEvaluationOperator.Or => list.Any((DataClassificationGroupConfig group) => EvaluateGroupMatch(group, groupPropertyValue, labelPropertyValue)), 
			_ => throw new CompliancePolicyValidationException($"Evaluation for Operator '{groupEvaluationOperator}' is not currently implemented"), 
		};
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		if (Property.Type != typeof(IDictionary<Guid, ClassificationResult>))
		{
			throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' is in inconsitent state due to unknown property '{Property.Name}'");
		}
		IDictionary<Guid, DataClassificationConfig> classificationConfig = ClassificationConfig;
		IDictionary<Guid, ClassificationResult> dictionary = Property.GetValue(context) as IDictionary<Guid, ClassificationResult>;
		IList<DataClassificationGroupConfig> classificationGroupConfig = ClassificationGroupConfig;
		if (classificationGroupConfig == null || classificationGroupConfig.Count == 0)
		{
			if (classificationConfig == null || classificationConfig.Count == 0)
			{
				throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' contains an invalid property '{Property.Name}'");
			}
			return EvaluateNonGroupCondition(classificationConfig, dictionary);
		}
		return EvaluateGroupCondition(context, classificationGroupConfig, dictionary, context.SourceItem.Labels);
	}

	public override void UpdateEvaluationHistory(PolicyEvaluationContext context, bool isMatch, TimeSpan timeSpent)
	{
		if (context == null || context.ComplianceItemPagedReader != null)
		{
			return;
		}
		RuleEvaluationResult currentRuleResult = context.RulesEvaluationHistory.GetCurrentRuleResult(context);
		if (currentRuleResult != null)
		{
			List<string> matchingValues = ClassificationConfigList.Select((DataClassificationConfig configItem) => configItem.Id.ToString()).Distinct().ToList();
			currentRuleResult.Predicates.Add(new PredicateEvaluationResult(GetType(), isMatch, matchingValues, 0, timeSpent));
		}
	}

	internal static string FormatRulePackIds(List<Tuple<string, List<KeyValuePair<string, string>>>> entries)
	{
		return string.Join(','.ToString(CultureInfo.InvariantCulture), entries.Select((Tuple<string, List<KeyValuePair<string, string>>> e) => e.Item1));
	}

	internal static bool IsGroupConfigurationEntry(List<KeyValuePair<string, string>> entries)
	{
		return entries.Any((KeyValuePair<string, string> e) => e.Key.Equals("operator", StringComparison.OrdinalIgnoreCase));
	}

	internal static bool IsLabelConfigurationEntry(List<KeyValuePair<string, string>> entries)
	{
		return entries.Any((KeyValuePair<string, string> entry) => entry.Key.Equals("tagName", StringComparison.OrdinalIgnoreCase));
	}

	internal static bool IsSensitiveTypeConfigurationEntry(List<KeyValuePair<string, string>> entries)
	{
		return entries.Any((KeyValuePair<string, string> entry) => entry.Key.Equals(DataClassificationConfig.IdKey, StringComparison.OrdinalIgnoreCase));
	}

	internal static bool EvaluateClassificationMatch(IDictionary<Guid, ClassificationResult> classificationResults, KeyValuePair<Guid, DataClassificationConfig> classificationConfig)
	{
		if (!classificationResults.TryGetValue(classificationConfig.Key, out var classificationResult) || classificationResult == null)
		{
			return false;
		}
		if (classificationConfig.Value != null)
		{
			return classificationConfig.Value.Matches(classificationResult);
		}
		return false;
	}

	internal static bool EvaluateLabelMatch(HashSet<string> labelResults, KeyValuePair<string, DataClassificationLabelConfig> labelConfig)
	{
		return labelResults.Any((string label) => label.Equals(labelConfig.Key, StringComparison.InvariantCultureIgnoreCase) || label.Equals(labelConfig.Value.LabelId, StringComparison.InvariantCultureIgnoreCase));
	}

	internal static bool EvaluateGroupMatch(DataClassificationGroupConfig groupConfig, IDictionary<Guid, ClassificationResult> classificationResults, HashSet<string> labelResults)
	{
		string groupName = groupConfig.Name;
		DataClassificationEvaluationOperator groupEvaluationOperator = groupConfig.GroupEvaluationOperator;
		if (string.IsNullOrEmpty(groupConfig.Name))
		{
			return false;
		}
		IEnumerable<KeyValuePair<Guid, DataClassificationConfig>> source = groupConfig.ClassificationConfig.Where((KeyValuePair<Guid, DataClassificationConfig> classConfig) => classConfig.Value.GroupName.Equals(groupName, StringComparison.OrdinalIgnoreCase));
		IEnumerable<KeyValuePair<string, DataClassificationLabelConfig>> source2 = groupConfig.LabelConfig.Where((KeyValuePair<string, DataClassificationLabelConfig> entry) => entry.Value.GroupName.Equals(groupName, StringComparison.OrdinalIgnoreCase));
		switch (groupEvaluationOperator)
		{
		case DataClassificationEvaluationOperator.And:
			if (source.All((KeyValuePair<Guid, DataClassificationConfig> classificationFromGroup) => EvaluateClassificationMatch(classificationResults, classificationFromGroup)))
			{
				return source2.All((KeyValuePair<string, DataClassificationLabelConfig> labelFromTheGroup) => EvaluateLabelMatch(labelResults, labelFromTheGroup));
			}
			return false;
		case DataClassificationEvaluationOperator.Or:
			if (!source.Any((KeyValuePair<Guid, DataClassificationConfig> classificationFromGroup) => EvaluateClassificationMatch(classificationResults, classificationFromGroup)))
			{
				return source2.Any((KeyValuePair<string, DataClassificationLabelConfig> labelFromTheGroup) => EvaluateLabelMatch(labelResults, labelFromTheGroup));
			}
			return true;
		default:
			throw new CompliancePolicyValidationException($"Evaluation for Operator '{groupEvaluationOperator}' is not currently implemented");
		}
	}

	protected override Value BuildValue(List<List<KeyValuePair<string, string>>> entries)
	{
		if (!entries.Any())
		{
			throw new CompliancePolicyValidationException("entries can not be empty for ContentContainsDataClassificationPredicate!");
		}
		IDictionary<Guid, DataClassificationConfig> dictionary = new Dictionary<Guid, DataClassificationConfig>();
		List<DataClassificationGroupConfig> list = new List<DataClassificationGroupConfig>();
		List<List<KeyValuePair<string, string>>> list2 = entries.Where((List<KeyValuePair<string, string>> e) => IsGroupConfigurationEntry(e)).ToList();
		List<List<KeyValuePair<string, string>>> source = entries.Where((List<KeyValuePair<string, string>> e) => IsLabelConfigurationEntry(e)).ToList();
		List<List<KeyValuePair<string, string>>> list3 = entries.Where((List<KeyValuePair<string, string>> e) => IsSensitiveTypeConfigurationEntry(e)).ToList();
		if (list2.Count > 0)
		{
			foreach (List<KeyValuePair<string, string>> item in list2)
			{
				KeyValuePair<string, string> keyValuePair = item.Where((KeyValuePair<string, string> e) => e.Key.Equals("name", StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
				DataClassificationGroupConfig groupConfigEntry;
				if (keyValuePair.Key != null)
				{
					string groupName = keyValuePair.Value;
					List<List<KeyValuePair<string, string>>> list4 = list3.Where((List<KeyValuePair<string, string>> c) => c.Any((KeyValuePair<string, string> kvp) => kvp.Value.Equals(groupName, StringComparison.OrdinalIgnoreCase))).ToList();
					List<List<KeyValuePair<string, string>>> list5 = source.Where((List<KeyValuePair<string, string>> c) => c.Any((KeyValuePair<string, string> kvp) => kvp.Value.Equals(groupName, StringComparison.OrdinalIgnoreCase))).ToList();
					if (list4.Count < 1 && list5.Count < 1)
					{
						throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationGroupNameCannotBeEmpty, groupName, string.Format("invalid {0} for data classification group configuration", "name"));
					}
					groupConfigEntry = new DataClassificationGroupConfig(item, list4, list5, classificationStore);
				}
				else
				{
					groupConfigEntry = new DataClassificationGroupConfig(item);
				}
				if (list.Any((DataClassificationGroupConfig r) => r.Name != null && r.Name.Equals(groupConfigEntry.Name, StringComparison.OrdinalIgnoreCase)))
				{
					throw new CompliancePolicyValidationException($"Duplicate group name found: {groupConfigEntry.Name}");
				}
				list.Add(groupConfigEntry);
			}
		}
		else
		{
			foreach (List<KeyValuePair<string, string>> item2 in list3)
			{
				DataClassificationConfig dataClassificationConfig = null;
				try
				{
					dataClassificationConfig = new DataClassificationConfig(item2, classificationStore);
				}
				catch (ClassificationRuleStorePermanentException)
				{
				}
				if (dataClassificationConfig != null)
				{
					if (dictionary.ContainsKey(dataClassificationConfig.Id))
					{
						throw new CompliancePolicyValidationException($"Duplicate data classification found: {dataClassificationConfig.Id}");
					}
					dictionary.Add(dataClassificationConfig.Id, dataClassificationConfig);
				}
			}
			if (!dictionary.Any())
			{
				throw new CompliancePolicyValidationException("No valid classifications provided");
			}
			ClassificationConfig = dictionary;
		}
		if (list.Any())
		{
			if (list.Count((DataClassificationGroupConfig r) => r.IsGlobalConfiguration) != 1)
			{
				throw new CompliancePolicyValidationException(string.Format("Top level operator key is not correctly configured, only a single {0} is allowed outside {1}", "operator", "groups"));
			}
			ClassificationGroupConfig = list;
		}
		else if (dictionary.Values.Any((DataClassificationConfig v) => v.GroupName != null))
		{
			throw new CompliancePolicyValidationException("Corrupted classification entry, groupName should be null");
		}
		return Value.CreateValue(entries);
	}
}
