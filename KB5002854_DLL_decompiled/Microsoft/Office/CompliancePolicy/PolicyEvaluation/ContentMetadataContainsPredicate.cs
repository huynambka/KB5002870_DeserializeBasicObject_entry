using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class ContentMetadataContainsPredicate : PredicateCondition
{
	public static readonly string PropertyAndValueDelimiter = ":";

	public static readonly string ValuesDelimiter = ",";

	private static readonly Version minVersion = new Version("1.00.0002.000");

	public override string Name => "contentMetadataContains";

	public override Version MinimumVersion => minVersion;

	public ISet<string> MetadataPropertyNames { get; private set; }

	public IDictionary<string, List<string>> WordsConfig { get; private set; }

	public ContentMetadataContainsPredicate(List<string> entries)
		: base(new Property("Item.Metadata", typeof(IDictionary<string, List<string>>)), entries)
	{
	}

	public ContentMetadataContainsPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		if (Property.Type != typeof(IDictionary<string, List<string>>))
		{
			throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' id '{context.CurrentRule.ImmutableId.ToString()}' is in inconsitent state due to unknown property '{Property.Name}'");
		}
		IDictionary<string, List<string>> dictionary = Property.GetValue(context) as IDictionary<string, List<string>>;
		IDictionary<string, List<string>> conditionValue = WordsConfig;
		if (conditionValue == null || !conditionValue.Any())
		{
			throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' id '{context.CurrentRule.ImmutableId.ToString()}' contains an invalid property '{Property.Name}'");
		}
		if (dictionary != null && dictionary.Any())
		{
			foreach (string key in conditionValue.Keys)
			{
				if (dictionary.ContainsKey(key) && dictionary[key] != null && dictionary[key].Any((string propVal) => conditionValue[key].Any((string condVal) => propVal.Equals(condVal, StringComparison.OrdinalIgnoreCase))))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void UpdateEvaluationHistory(PolicyEvaluationContext context, bool isMatch, TimeSpan timeSpent)
	{
		if (context != null && context.ComplianceItemPagedReader == null)
		{
			RuleEvaluationResult currentRuleResult = context.RulesEvaluationHistory.GetCurrentRuleResult(context);
			if (currentRuleResult != null)
			{
				List<string> matchingValues = WordsConfig.Keys.ToList();
				currentRuleResult.Predicates.Add(new PredicateEvaluationResult(GetType(), isMatch, matchingValues, 0, timeSpent));
			}
		}
	}

	internal static ContentMetadataContainsPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new ContentMetadataContainsPredicate(conditionData, creationContext, loader);
	}

	protected override Value BuildValue(List<string> entries)
	{
		if (!entries.Any())
		{
			throw new CompliancePolicyValidationException("entries can not be empty for ContentMetadataContainsPredicate!");
		}
		IDictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (string entry in entries)
		{
			int num = entry.IndexOf(PropertyAndValueDelimiter, StringComparison.OrdinalIgnoreCase);
			if (num <= 0 || num == entry.Length - 1)
			{
				throw new CompliancePolicyValidationException("Argument for ContentMetadataContains is in incorrect format");
			}
			string key = entry.Substring(0, num).Trim();
			if (string.IsNullOrWhiteSpace(key))
			{
				throw new CompliancePolicyValidationException("Argument for ContentMetadataContains is in incorrect format");
			}
			string[] source = entry.Substring(num + PropertyAndValueDelimiter.Length).Split(new string[1] { ValuesDelimiter }, StringSplitOptions.RemoveEmptyEntries);
			if (source.Any(string.IsNullOrWhiteSpace))
			{
				throw new CompliancePolicyValidationException("Argument for ContentMetadataContains is in incorrect format");
			}
			List<string> collection = source.Select((string p) => p.Trim()).ToList();
			if (dictionary.ContainsKey(key))
			{
				dictionary[key].AddRange(collection);
			}
			else
			{
				dictionary.Add(key, collection);
			}
		}
		WordsConfig = dictionary;
		MetadataPropertyNames = new HashSet<string>(WordsConfig.Keys);
		return Value.CreateValue(typeof(string[]), entries);
	}
}
