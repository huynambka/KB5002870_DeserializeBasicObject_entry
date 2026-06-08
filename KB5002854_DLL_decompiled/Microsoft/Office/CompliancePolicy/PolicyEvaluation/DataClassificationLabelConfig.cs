using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class DataClassificationLabelConfig
{
	public const string LabelNameKey = "tagName";

	public const string LabelIdKey = "tagId";

	public string LabelId { get; private set; }

	public string LabelName { get; private set; }

	public string GroupName { get; private set; }

	internal DataClassificationLabelConfig(List<KeyValuePair<string, string>> config, IClassificationRuleStore classificationConfig = null)
	{
		LabelName = null;
		bool flag = false;
		foreach (KeyValuePair<string, string> item in config)
		{
			try
			{
				if (item.Key.Equals("tagName", StringComparison.OrdinalIgnoreCase))
				{
					if (string.IsNullOrWhiteSpace(item.Value))
					{
						throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidOperator, item.Key, $"Property '{item.Key}' is empty");
					}
					LabelName = item.Value;
					continue;
				}
				if (item.Key.Equals("tagId", StringComparison.OrdinalIgnoreCase))
				{
					if (string.IsNullOrWhiteSpace(item.Value))
					{
						throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidOperator, item.Key, $"Property '{item.Key}' is empty");
					}
					LabelId = item.Value;
					continue;
				}
				if (item.Key.Equals(DataClassificationConfig.GroupNameKey, StringComparison.OrdinalIgnoreCase))
				{
					if (string.IsNullOrWhiteSpace(item.Value))
					{
						throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidOperator, item.Key, $"Group '{item.Key}' is empty");
					}
					flag = true;
					GroupName = item.Value;
					continue;
				}
				throw new CompliancePolicyValidationException(item.Key + " is not supported by data classification!");
			}
			catch (FormatException ex)
			{
				throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidNumericalValue, item.Key, $"property '{item.Key}' has incorrect value '{item.Value}' for data classification! Error: '{ex.Message}'");
			}
		}
		if (flag && GroupName == null)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationGroupNameCannotBeEmpty, GroupName, $"invalid '{DataClassificationConfig.GroupNameKey}' for data classification!");
		}
		if (LabelName == null)
		{
			throw new CompliancePolicyValidationException(string.Format("invalid '{0}' for data classification!", "tagName"));
		}
		config.Clear();
		config.Add(new KeyValuePair<string, string>("tagName", LabelName));
		if (!string.IsNullOrEmpty(LabelId))
		{
			config.Add(new KeyValuePair<string, string>("tagId", LabelId));
		}
		if (flag)
		{
			config.Add(new KeyValuePair<string, string>(DataClassificationConfig.GroupNameKey, GroupName));
		}
	}
}
