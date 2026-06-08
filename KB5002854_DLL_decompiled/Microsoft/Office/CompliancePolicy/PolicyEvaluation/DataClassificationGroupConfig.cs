using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class DataClassificationGroupConfig
{
	public const string OperatorKey = "operator";

	public const string NameKey = "name";

	public const string GroupsKey = "groups";

	public string Name { get; private set; }

	public DataClassificationEvaluationOperator GroupEvaluationOperator { get; private set; }

	public bool IsGlobalConfiguration { get; private set; }

	public IDictionary<Guid, DataClassificationConfig> ClassificationConfig { get; private set; }

	public IDictionary<string, DataClassificationLabelConfig> LabelConfig { get; private set; }

	internal DataClassificationGroupConfig(List<KeyValuePair<string, string>> config, List<List<KeyValuePair<string, string>>> classificationConfigEntries = null, List<List<KeyValuePair<string, string>>> labelConfigEntries = null, IClassificationRuleStore classificationStore = null)
	{
		bool flag = false;
		foreach (KeyValuePair<string, string> item in config)
		{
			if (item.Key.Equals("operator", StringComparison.OrdinalIgnoreCase))
			{
				if (Enum.TryParse<DataClassificationEvaluationOperator>(item.Value, ignoreCase: true, out var result))
				{
					GroupEvaluationOperator = result;
					continue;
				}
				throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidOperator, item.Value, $"{item.Value} value is not a supported value of {item.Key} for data classification group configuration");
			}
			if (item.Key.Equals("name", StringComparison.OrdinalIgnoreCase))
			{
				if (item.Value == null)
				{
					throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationGroupNameCannotBeEmpty, item.Value, string.Format("invalid {0} for data classification group configuration", "name"));
				}
				Name = item.Value;
				flag = true;
				continue;
			}
			throw new CompliancePolicyValidationException(item.Key + " is not supported by data classification group configuration");
		}
		ClassificationConfig = new Dictionary<Guid, DataClassificationConfig>();
		if (classificationConfigEntries != null)
		{
			foreach (List<KeyValuePair<string, string>> classificationConfigEntry in classificationConfigEntries)
			{
				DataClassificationConfig dataClassificationConfig = new DataClassificationConfig(classificationConfigEntry, classificationStore);
				if (ClassificationConfig.ContainsKey(dataClassificationConfig.Id))
				{
					throw new CompliancePolicyValidationException($"Duplicate data classification found: {dataClassificationConfig.Id}");
				}
				ClassificationConfig.Add(dataClassificationConfig.Id, dataClassificationConfig);
			}
		}
		LabelConfig = new Dictionary<string, DataClassificationLabelConfig>();
		if (labelConfigEntries != null)
		{
			foreach (List<KeyValuePair<string, string>> labelConfigEntry in labelConfigEntries)
			{
				DataClassificationLabelConfig dataClassificationLabelConfig = new DataClassificationLabelConfig(labelConfigEntry, classificationStore);
				if (LabelConfig.ContainsKey(dataClassificationLabelConfig.LabelName))
				{
					throw new CompliancePolicyValidationException($"Duplicate data classification found: {dataClassificationLabelConfig.LabelName}");
				}
				LabelConfig.Add(dataClassificationLabelConfig.LabelName, dataClassificationLabelConfig);
			}
		}
		if (!flag)
		{
			IsGlobalConfiguration = true;
		}
	}
}
