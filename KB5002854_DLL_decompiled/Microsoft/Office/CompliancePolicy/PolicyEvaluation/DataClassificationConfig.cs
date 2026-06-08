using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class DataClassificationConfig
{
	public static readonly int IgnoreMaxCount = -1;

	public static readonly int UseRecommendedMinConfidence = -1;

	public static readonly int MinAllowedCount = 1;

	public static readonly int MinAllowedConfidence = 1;

	public static readonly int MaxAllowedConfidence = 100;

	public static readonly string IdKey = "id";

	public static readonly string MinCountKey = "minCount";

	public static readonly string MaxCountKey = "maxCount";

	public static readonly string MinConfidenceKey = "minConfidence";

	public static readonly string MaxConfidenceKey = "maxConfidence";

	public static readonly string GroupNameKey = "groupName";

	public Guid Id { get; private set; }

	public int MinCount { get; private set; }

	public int MaxCount { get; private set; }

	public int MinConfidence { get; private set; }

	public int MaxConfidence { get; private set; }

	public int RecommendedConfidence { get; private set; }

	public string GroupName { get; private set; }

	internal DataClassificationConfig(List<KeyValuePair<string, string>> config, IClassificationRuleStore classificationConfig = null)
	{
		Id = Guid.Empty;
		MinCount = MinAllowedCount;
		MaxCount = IgnoreMaxCount;
		MinConfidence = UseRecommendedMinConfidence;
		MaxConfidence = MaxAllowedConfidence;
		GroupName = null;
		string context = string.Empty;
		bool flag = false;
		foreach (KeyValuePair<string, string> item in config)
		{
			try
			{
				if (item.Key.Equals(IdKey, StringComparison.OrdinalIgnoreCase))
				{
					Guid result;
					if (classificationConfig != null)
					{
						try
						{
							context = item.Value;
							RuleDefinitionDetails ruleDetails = classificationConfig.GetRuleDetails(item.Value, null);
							Id = ruleDetails.RuleId;
							RecommendedConfidence = ruleDetails.RecommendedConfidence;
						}
						catch (ClassificationRuleStorePermanentException innerException)
						{
							throw new CompliancePolicyValidationException($"Data classification ID '{item.Value}' could not be resolved", innerException);
						}
					}
					else if (Guid.TryParse(item.Value, out result))
					{
						Id = result;
					}
				}
				else if (item.Key.Equals(MinCountKey, StringComparison.OrdinalIgnoreCase))
				{
					MinCount = Convert.ToInt32(item.Value);
				}
				else if (item.Key.Equals(MaxCountKey, StringComparison.OrdinalIgnoreCase))
				{
					MaxCount = Convert.ToInt32(item.Value);
				}
				else if (item.Key.Equals(MinConfidenceKey, StringComparison.OrdinalIgnoreCase))
				{
					MinConfidence = Convert.ToInt32(item.Value);
				}
				else if (item.Key.Equals(MaxConfidenceKey, StringComparison.OrdinalIgnoreCase))
				{
					MaxConfidence = Convert.ToInt32(item.Value);
				}
				else
				{
					if (!item.Key.Equals(GroupNameKey, StringComparison.OrdinalIgnoreCase))
					{
						throw new CompliancePolicyValidationException(item.Key + " is not supported by data classification!");
					}
					flag = true;
					GroupName = item.Value;
				}
			}
			catch (FormatException)
			{
				throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidNumericalValue, item.Key, $"property {item.Key} has incorrect value {item.Value} for data classification!");
			}
		}
		if (Id == Guid.Empty)
		{
			throw new CompliancePolicyValidationException($"invalid {IdKey} for data classification!");
		}
		if (MinCount < MinAllowedCount)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidMinCount, context, $"invalid {MinCountKey} for data classification!");
		}
		if (MaxCount != IgnoreMaxCount && MaxCount < MinAllowedCount)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidMaxCount, context, $"invalid {MaxCountKey} for data classification!");
		}
		if (MaxCount != IgnoreMaxCount && MaxCount < MinCount)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInconsistentMinMaxCount, context, $"invalid {MinCountKey} and {MaxCountKey} for data classification!");
		}
		if ((MinConfidence != UseRecommendedMinConfidence && MinConfidence < MinAllowedConfidence) || MinConfidence > MaxAllowedConfidence)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidMinConfidence, context, $"invalid {MinConfidenceKey} for data classification!");
		}
		if (MaxConfidence < MinAllowedConfidence || MaxConfidence > MaxAllowedConfidence)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInvalidMaxConfidence, context, $"invalid {MaxConfidenceKey} for data classification!");
		}
		if (MaxConfidence < MinConfidence)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationInconsistentMinMaxConfidence, context, $"invalid {MinConfidenceKey} and {MaxConfidenceKey} for data classification!");
		}
		if (flag && GroupName == null)
		{
			throw new CompliancePolicyValidationException(PolicyEvaluationExceptionErrorCode.ClassificationGroupNameCannotBeEmpty, GroupName, $"invalid {GroupNameKey} for data classification!");
		}
		config.Clear();
		config.Add(new KeyValuePair<string, string>(IdKey, Id.ToString()));
		config.Add(new KeyValuePair<string, string>(MinCountKey, MinCount.ToString(CultureInfo.InvariantCulture)));
		config.Add(new KeyValuePair<string, string>(MaxCountKey, MaxCount.ToString(CultureInfo.InvariantCulture)));
		config.Add(new KeyValuePair<string, string>(MinConfidenceKey, MinConfidence.ToString(CultureInfo.InvariantCulture)));
		config.Add(new KeyValuePair<string, string>(MaxConfidenceKey, MaxConfidence.ToString(CultureInfo.InvariantCulture)));
		if (flag)
		{
			config.Add(new KeyValuePair<string, string>(GroupNameKey, GroupName));
		}
	}

	public bool Matches(ClassificationResult classificationResult)
	{
		int num = MinConfidence;
		if (num == UseRecommendedMinConfidence)
		{
			num = RecommendedConfidence;
		}
		if (Id == classificationResult.ClassificationId && (MaxCount == IgnoreMaxCount || MaxCount >= classificationResult.Count) && MinCount <= classificationResult.Count && MaxConfidence >= classificationResult.Confidence)
		{
			return num <= classificationResult.Confidence;
		}
		return false;
	}
}
