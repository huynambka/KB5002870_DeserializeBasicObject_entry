using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public static class KqlHelpers
{
	internal const string EmptyQueryString = "size>=0";

	private const string DateFormat = "yyyy-MM-ddT00:00:00Z";

	private const string DoubleDigitFormat = "D2";

	private const string FourDigitFormat = "D4";

	private static readonly Dictionary<Type, string> conditionPredicateKqlMapping = new Dictionary<Type, string>
	{
		{
			typeof(EqualPredicate),
			"="
		},
		{
			typeof(GreaterThanPredicate),
			">"
		},
		{
			typeof(GreaterThanOrEqualPredicate),
			">="
		},
		{
			typeof(LessThanPredicate),
			"<"
		},
		{
			typeof(LessThanOrEqualPredicate),
			"<="
		},
		{
			typeof(NotEqualPredicate),
			"<>"
		},
		{
			typeof(TrueCondition),
			"Yes"
		},
		{
			typeof(FalseCondition),
			"No"
		},
		{
			typeof(OrCondition),
			" OR "
		},
		{
			typeof(AndCondition),
			" AND "
		},
		{
			typeof(NotCondition),
			"NOT"
		}
	};

	private static readonly HashSet<string> calculatableDateProperties = new HashSet<string> { "Item.CreationAgeInDays", "Item.CreationAgeInMonths", "Item.CreationAgeInYears", "Item.ModificationAgeInDays", "Item.ModificationAgeInMonths", "Item.ModificationAgeInYears", "Item.TaggedAgeInDays", "Item.TaggedAgeInMonths", "Item.TaggedAgeInYears", "Item.EventAgeInDays" };

	public static string GenerateKqlQuery(QueryPredicate queryPredicate, Dictionary<string, string> workloadPropertyNameMapping)
	{
		Condition subCondition = queryPredicate.SubCondition;
		if (!TryGenerateKqlQuery(subCondition, workloadPropertyNameMapping, out var kql))
		{
			throw new CompliancePolicyValidationException("The predicate of type '{0}' does not support KQL", queryPredicate.GetType());
		}
		return kql;
	}

	public static string GenerateKqlQuery(Condition condition, Dictionary<string, string> workloadPropertyNameMapping)
	{
		ArgumentValidator.ThrowIfNull("condition", condition);
		ArgumentValidator.ThrowIfNull("workloadPropertyNameMapping", workloadPropertyNameMapping);
		if (!TryGenerateKqlQuery(condition, workloadPropertyNameMapping, out var kql))
		{
			throw new CompliancePolicyValidationException("The condition of type '{0}' does not support KQL", condition.GetType());
		}
		return kql;
	}

	public static string GenerateKqlQuery(Condition condition, Dictionary<string, string> workloadPropertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping)
	{
		ArgumentValidator.ThrowIfNull("condition", condition);
		ArgumentValidator.ThrowIfNull("workloadPropertyNameMapping", workloadPropertyNameMapping);
		ArgumentValidator.ThrowIfNull("workloadPropertyValueMapping", workloadPropertyValueMapping);
		if (!TryGenerateKqlQuery(condition, workloadPropertyNameMapping, out var kql, workloadPropertyValueMapping))
		{
			throw new CompliancePolicyValidationException("The condition of type '{0}' does not support KQL", condition.GetType());
		}
		return kql;
	}

	public static string GenerateKqlQuery(Condition condition, Dictionary<string, string> workloadPropertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping, IClassificationRuleStore classificationStore)
	{
		return GenerateKqlQuery(condition, workloadPropertyNameMapping, workloadPropertyValueMapping, classificationStore, null);
	}

	public static string GenerateKqlQuery(Condition condition, Dictionary<string, string> workloadPropertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping, IClassificationRuleStore classificationStore, object workloadContext)
	{
		ArgumentValidator.ThrowIfNull("condition", condition);
		ArgumentValidator.ThrowIfNull("workloadPropertyNameMapping", workloadPropertyNameMapping);
		ArgumentValidator.ThrowIfNull("workloadPropertyValueMapping", workloadPropertyValueMapping);
		ArgumentValidator.ThrowIfNull("classificationStore", classificationStore);
		if (!TryGenerateKqlQuery(condition, workloadPropertyNameMapping, out var kql, workloadPropertyValueMapping, classificationStore, workloadContext))
		{
			throw new CompliancePolicyValidationException("The condition of type '{0}' does not support KQL", condition.GetType());
		}
		return kql;
	}

	public static string GenerateKqlQuery(Condition condition, IKqlWorkloadConfiguration workloadConfig, IClassificationRuleStore classificationStore)
	{
		ArgumentValidator.ThrowIfNull("condition", condition);
		ArgumentValidator.ThrowIfNull("workloadConfig", workloadConfig);
		ArgumentValidator.ThrowIfNull("workloadConfig.PropertyNameMapping", workloadConfig.PropertyNameMapping);
		ArgumentValidator.ThrowIfNull("classificationStore", classificationStore);
		if (!TryGenerateKqlQuery(condition, workloadConfig, out var kql, classificationStore))
		{
			throw new CompliancePolicyValidationException("The condition of type '{0}' does not support KQL", condition.GetType());
		}
		return kql;
	}

	public static string GenerateHoldDeleteQuery(IList<PolicyRule> rules, Dictionary<string, string> workloadPropertyNameMapping)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PolicyRule rule in rules)
		{
			string text = GenerateHoldKeepQuery(rule, workloadPropertyNameMapping);
			if (!string.IsNullOrWhiteSpace(text))
			{
				stringBuilder.Append($"{text} OR ");
			}
		}
		string text2 = stringBuilder.ToString();
		if (!string.IsNullOrWhiteSpace(text2))
		{
			text2 = $"NOT ({text2.Substring(0, text2.Length - 4)})";
		}
		return text2;
	}

	public static string GenerateHoldKeepQuery(PolicyRule rule, Dictionary<string, string> workloadPropertyNameMapping)
	{
		IEnumerable<Action> source = rule.Actions.Where((Action a) => a is HoldAction);
		if (source.Count() > 1)
		{
			throw new CompliancePolicyValidationException("Rule '{0} has more than one Hold action. ", rule.Name);
		}
		HoldAction holdAction = (HoldAction)source.FirstOrDefault();
		if (holdAction == null)
		{
			return string.Empty;
		}
		if (!(rule.Condition is QueryPredicate queryPredicate))
		{
			throw new CompliancePolicyValidationException("Rule '{0} has Hold action but contains no Query Predicate. ", rule.Name);
		}
		string text = GenerateKqlQuery(queryPredicate, workloadPropertyNameMapping);
		if (holdAction.HoldDurationDays != 0)
		{
			string text2 = string.Format("{0}>={1}", workloadPropertyNameMapping["Item.CreationAgeInDays"], CalculateDateCondition("Item.CreationAgeInDays", holdAction.HoldDurationDays));
			if (string.IsNullOrEmpty(text))
			{
				return text2;
			}
			return $"({text2} AND {text})";
		}
		return text;
	}

	internal static bool IsEmptyPredicate(Condition condition)
	{
		if (condition is AndCondition andCondition && andCondition.SubConditions.Count == 1 && andCondition.SubConditions.First() is TrueCondition)
		{
			return true;
		}
		return false;
	}

	internal static bool TryGenerateKqlQuery(Condition predicate, IKqlWorkloadConfiguration workloadConfig, out string kql, IClassificationRuleStore classificationStore = null)
	{
		if (TryConvertToKql(predicate, out kql, workloadConfig.PropertyNameMapping, workloadConfig.PropertyValueMapping, classificationStore, workloadConfig.WorkloadContext, workloadConfig.KqlConverter))
		{
			return true;
		}
		if (!(predicate is AndCondition andCondition))
		{
			return false;
		}
		foreach (Condition subCondition in andCondition.SubConditions)
		{
			if (TryConvertToKql(subCondition, out var _, workloadConfig.PropertyNameMapping, workloadConfig.PropertyValueMapping, classificationStore, workloadConfig.WorkloadContext, workloadConfig.KqlConverter))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool TryGenerateKqlQuery(Condition predicate, Dictionary<string, string> workloadPropertyNameMapping, out string kql, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping = null, IClassificationRuleStore classificationStore = null, object workloadContext = null)
	{
		IKqlWorkloadConfiguration workloadConfig = new KqlWorkloadConfiguration(workloadPropertyNameMapping, workloadPropertyValueMapping, workloadContext);
		return TryGenerateKqlQuery(predicate, workloadConfig, out kql, classificationStore);
	}

	internal static bool TryConvertToKql(Condition predicate, out string kql, Dictionary<string, string> workloadPropertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping = null, IClassificationRuleStore classificationStore = null, object workloadContext = null, WorkloadKqlConverter workloadKqlConverter = null)
	{
		kql = string.Empty;
		if (IsEmptyPredicate(predicate))
		{
			kql = "size>=0";
			return true;
		}
		if (workloadKqlConverter != null && workloadKqlConverter(predicate, out kql))
		{
			return true;
		}
		kql = string.Empty;
		Type type = predicate.GetType();
		if (type == typeof(TextQueryPredicate))
		{
			TextQueryPredicate textQueryPredicate = predicate as TextQueryPredicate;
			kql = workloadPropertyNameMapping.Aggregate(textQueryPredicate.TextQuery, (string current, KeyValuePair<string, string> mappingItem) => current.Replace(mappingItem.Key, mappingItem.Value));
			return true;
		}
		if (type == typeof(ContentMetadataContainsPredicate))
		{
			return TryGenerateKqlQueryForContentMetadataContainsPredicate((ContentMetadataContainsPredicate)predicate, workloadPropertyNameMapping, out kql);
		}
		if (type == typeof(ContentContainsSensitiveInformationPredicate))
		{
			ContentContainsSensitiveInformationPredicate contentContainsSensitiveInformationPredicate = predicate as ContentContainsSensitiveInformationPredicate;
			if (contentContainsSensitiveInformationPredicate.ClassificationGroupConfig != null && contentContainsSensitiveInformationPredicate.ClassificationGroupConfig.Count > 0)
			{
				return TryGenerateKqlQueryForGroupBasedContentContainsSensitiveInformationPredicate(contentContainsSensitiveInformationPredicate, workloadPropertyNameMapping, workloadPropertyValueMapping, classificationStore, out kql);
			}
			return TryGenerateKqlQueryForContentContainsSensitiveInformationPredicate(contentContainsSensitiveInformationPredicate, workloadPropertyNameMapping, workloadPropertyValueMapping, classificationStore, out kql);
		}
		if (predicate is IsPredicate isPredicate && isPredicate.Property.Name.Equals("Item.SharedBy"))
		{
			isPredicate.WorkloadContext = workloadContext;
			return TryGenerateKqlQueryForSharedByPredicate(isPredicate, workloadPropertyNameMapping, out kql);
		}
		if (predicate is IsMemberOfPredicate isMemberOfPredicate && isMemberOfPredicate.Property.Name.Equals("Item.SharedBy"))
		{
			return TryGenerateKqlQueryForSharedByMemberOfPredicate(isMemberOfPredicate, workloadPropertyNameMapping, out kql);
		}
		if (!conditionPredicateKqlMapping.TryGetValue(type, out var value))
		{
			return false;
		}
		if (type == typeof(AndCondition))
		{
			AndCondition andCondition = (AndCondition)predicate;
			return TryConvertConditionCollection(andCondition.SubConditions, out kql, value, encloseInParenthesis: true, workloadPropertyNameMapping, workloadPropertyValueMapping, classificationStore, workloadContext, workloadKqlConverter);
		}
		if (type == typeof(OrCondition))
		{
			OrCondition orCondition = predicate as OrCondition;
			return TryConvertConditionCollection(orCondition.SubConditions, out kql, value, encloseInParenthesis: true, workloadPropertyNameMapping, workloadPropertyValueMapping, classificationStore, workloadContext, workloadKqlConverter);
		}
		if (type == typeof(NotCondition))
		{
			NotCondition notCondition = predicate as NotCondition;
			bool result = TryConvertToKql(notCondition.SubCondition, out kql, workloadPropertyNameMapping, workloadPropertyValueMapping, classificationStore, workloadContext);
			if (!string.IsNullOrWhiteSpace(kql))
			{
				kql = "(" + value + "(" + kql + "))";
			}
			return result;
		}
		if (type == typeof(TrueCondition) || type == typeof(FalseCondition))
		{
			kql = value;
			return true;
		}
		if (predicate is PredicateCondition)
		{
			PredicateCondition predicateCondition = predicate as PredicateCondition;
			if (workloadPropertyNameMapping.TryGetValue(predicateCondition.Property.Name, out var value2))
			{
				string arg;
				if (workloadPropertyValueMapping != null && workloadPropertyValueMapping.ContainsKey(predicateCondition.Property.Name))
				{
					arg = workloadPropertyValueMapping[predicateCondition.Property.Name](predicateCondition.Value, null);
				}
				else if (calculatableDateProperties.Contains(predicateCondition.Property.Name))
				{
					arg = CalculateDateCondition(predicateCondition.Property.Name, (int)predicateCondition.Value.ParsedValue);
				}
				else if (predicateCondition.Property.Type == typeof(DateTime))
				{
					DateTime dateTime = ((DateTime)predicateCondition.Value.ParsedValue).ToUniversalTime();
					arg = FormatDate(dateTime.Year, dateTime.Month, dateTime.Day);
				}
				else
				{
					arg = ((predicateCondition.Property.Type == typeof(string)) ? $"\"{(string)predicateCondition.Value.ParsedValue}\"" : predicateCondition.Value.ParsedValue.ToString());
				}
				kql = $"{value2}{value}{arg}";
				return true;
			}
		}
		kql = string.Empty;
		return false;
	}

	internal static bool TryConvertConditionCollection(List<Condition> aggregateCondition, out string kql, string kqlOperator, bool encloseInParenthesis, Dictionary<string, string> workloadPropertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping = null, IClassificationRuleStore classificationStore = null, object workloadContext = null, WorkloadKqlConverter workloadKqlConverter = null)
	{
		bool flag = true;
		List<string> list = new List<string>(aggregateCondition.Count);
		foreach (Condition item in aggregateCondition)
		{
			string kql2;
			bool flag2 = TryConvertToKql(item, out kql2, workloadPropertyNameMapping, workloadPropertyValueMapping, classificationStore, workloadContext, workloadKqlConverter);
			flag = flag && flag2;
			if (!string.IsNullOrWhiteSpace(kql2))
			{
				list.Add(kql2);
			}
		}
		if (list.Count > 0)
		{
			kql = string.Join(kqlOperator, list);
			if (encloseInParenthesis)
			{
				kql = "(" + kql + ")";
			}
		}
		else
		{
			kql = string.Empty;
		}
		return flag;
	}

	internal static bool TryGenerateKqlQueryForContentMetadataContainsPredicate(ContentMetadataContainsPredicate predicate, Dictionary<string, string> workloadPropertyNameMapping, out string kql)
	{
		OrCondition orCondition = new OrCondition();
		Dictionary<string, string> dictionary = new Dictionary<string, string>(workloadPropertyNameMapping);
		foreach (KeyValuePair<string, List<string>> item in predicate.WordsConfig)
		{
			foreach (string item2 in item.Value)
			{
				orCondition.SubConditions.Add(new EqualPredicate(new Property(item.Key, typeof(string)), new List<string>(1) { item2 }));
			}
			if (!dictionary.ContainsKey(item.Key))
			{
				dictionary.Add(item.Key, item.Key);
			}
		}
		return TryGenerateKqlQuery(orCondition, dictionary, out kql);
	}

	internal static bool TryGenerateKqlQueryForContentContainsSensitiveInformationPredicate(ContentContainsSensitiveInformationPredicate predicate, Dictionary<string, string> workloadPropertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping, IClassificationRuleStore classificationStore, out string kql)
	{
		if (!workloadPropertyNameMapping.TryGetValue(predicate.Property.Name, out var _))
		{
			kql = string.Empty;
			return false;
		}
		OrCondition orCondition = new OrCondition();
		foreach (DataClassificationConfig value2 in predicate.ClassificationConfig.Values)
		{
			AddResolvedClassificationKql(value2, classificationStore, workloadPropertyValueMapping, predicate.Property.Name, orCondition);
		}
		if (orCondition.SubConditions.Count == 0)
		{
			orCondition.SubConditions.Add(new FalseCondition());
		}
		return TryGenerateKqlQuery(orCondition, workloadPropertyNameMapping, out kql);
	}

	internal static bool TryGenerateKqlQueryForGroupBasedContentContainsSensitiveInformationPredicate(ContentContainsSensitiveInformationPredicate predicate, Dictionary<string, string> workloadPropertyNameMapping, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping, IClassificationRuleStore classificationStore, out string kql)
	{
		if (!workloadPropertyNameMapping.TryGetValue(predicate.Property.Name, out var _))
		{
			kql = string.Empty;
			return false;
		}
		DataClassificationEvaluationOperator dataClassificationEvaluationOperator = DataClassificationEvaluationOperator.Or;
		List<Condition> list = new List<Condition>();
		AndCondition andCondition = new AndCondition();
		OrCondition orCondition = new OrCondition();
		foreach (DataClassificationGroupConfig item in predicate.ClassificationGroupConfig)
		{
			if (item.GroupEvaluationOperator != DataClassificationEvaluationOperator.And && item.GroupEvaluationOperator != DataClassificationEvaluationOperator.Or)
			{
				throw new CompliancePolicyValidationException("Unable to parse '{0}' group operator.", item.GroupEvaluationOperator);
			}
			AndCondition andCondition2 = new AndCondition();
			OrCondition orCondition2 = new OrCondition();
			if (item.IsGlobalConfiguration)
			{
				dataClassificationEvaluationOperator = item.GroupEvaluationOperator;
				continue;
			}
			foreach (DataClassificationConfig value2 in item.ClassificationConfig.Values)
			{
				AddResolvedClassificationKql(value2, classificationStore, workloadPropertyValueMapping, predicate.Property.Name, (item.GroupEvaluationOperator == DataClassificationEvaluationOperator.And) ? ((Condition)andCondition2) : ((Condition)orCondition2));
			}
			foreach (KeyValuePair<string, DataClassificationLabelConfig> item2 in item.LabelConfig)
			{
				AddLabelKql(item2.Value, "Item.Labels", (item.GroupEvaluationOperator == DataClassificationEvaluationOperator.And) ? ((Condition)andCondition2) : ((Condition)orCondition2));
			}
			if (andCondition2.SubConditions.Count > 0 || orCondition2.SubConditions.Count > 0)
			{
				if (item.GroupEvaluationOperator == DataClassificationEvaluationOperator.And)
				{
					list.Add(andCondition2);
				}
				else
				{
					list.Add(orCondition2);
				}
			}
		}
		if (list.Count == 0)
		{
			orCondition.SubConditions.Clear();
			orCondition.SubConditions.Add(new FalseCondition());
			return TryGenerateKqlQuery(orCondition, workloadPropertyNameMapping, out kql);
		}
		switch (dataClassificationEvaluationOperator)
		{
		case DataClassificationEvaluationOperator.And:
			andCondition.SubConditions.AddRange(list);
			return TryGenerateKqlQuery(andCondition, workloadPropertyNameMapping, out kql);
		case DataClassificationEvaluationOperator.Or:
			orCondition.SubConditions.AddRange(list);
			return TryGenerateKqlQuery(orCondition, workloadPropertyNameMapping, out kql);
		default:
			kql = string.Empty;
			return false;
		}
	}

	internal static bool TryGenerateKqlQueryForSharedByPredicate(IsPredicate predicate, Dictionary<string, string> workloadPropertyNameMapping, out string kql)
	{
		kql = string.Empty;
		if (!(predicate.Value.ParsedValue is List<string> list))
		{
			return false;
		}
		if (list.Count == 0)
		{
			return false;
		}
		OrCondition orCondition = new OrCondition();
		OrCondition orCondition2 = new OrCondition();
		foreach (string item in predicate.ConvertToWorkloadComparableValues(list))
		{
			orCondition.SubConditions.Add(new EqualPredicate(new Property("Item.SharedBy", typeof(string)), new List<string>(1) { item }));
			orCondition2.SubConditions.Add(new EqualPredicate(new Property("Item.LastModifier", typeof(string)), new List<string>(1) { item }));
		}
		OrCondition orCondition3 = new OrCondition();
		orCondition3.SubConditions.Add(orCondition);
		orCondition3.SubConditions.Add(orCondition2);
		return TryGenerateKqlQuery(orCondition3, workloadPropertyNameMapping, out kql);
	}

	internal static TextQueryPredicate GenerateTextQueryForAnyClause(string property, List<string> samples)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}:ANY(", property);
		string arg = string.Empty;
		foreach (string sample in samples)
		{
			stringBuilder.AppendFormat("{0}\"{1}\"", arg, sample);
			arg = " ";
		}
		stringBuilder.Append(")");
		return new TextQueryPredicate(stringBuilder.ToString());
	}

	internal static bool TryGenerateKqlQueryForSharedByMemberOfPredicate(IsMemberOfPredicate predicate, Dictionary<string, string> workloadPropertyNameMapping, out string kql)
	{
		GreaterThanPredicate predicate2 = new GreaterThanPredicate(new Property("Item.SharedTimeUtc", typeof(DateTime)), new List<string>(1) { PolicyUtils.DateTimeToUtcString(DateTime.MinValue) });
		TryGenerateKqlQuery(predicate2, workloadPropertyNameMapping, out kql);
		return false;
	}

	internal static string CalculateDateCondition(string propertyName, int propertyValue)
	{
		DateTime utcNow = DateTime.UtcNow;
		switch (propertyName)
		{
		case "Item.CreationAgeInYears":
		case "Item.ModificationAgeInYears":
		case "Item.TaggedAgeInYears":
		{
			DateTime dateTime = utcNow.AddYears(-propertyValue);
			return FormatDate(dateTime.Year, dateTime.Month, dateTime.Day);
		}
		case "Item.CreationAgeInMonths":
		case "Item.ModificationAgeInMonths":
		case "Item.TaggedAgeInMonths":
			return SubtractMonthsFromDate(propertyValue, utcNow);
		case "Item.CreationAgeInDays":
		case "Item.ModificationAgeInDays":
		case "Item.TaggedAgeInDays":
		case "Item.EventAgeInDays":
			return (utcNow - TimeSpan.FromDays(propertyValue)).ToString("yyyy-MM-ddT00:00:00Z");
		default:
			throw new CompliancePolicyValidationException("Property '{0}' is not recognized as a valid name", propertyName);
		}
	}

	internal static string SubtractMonthsFromDate(int months, DateTime date)
	{
		DateTime dateTime = date.AddMonths(-months);
		return FormatDate(dateTime.Year, dateTime.Month, dateTime.Day);
	}

	private static string FormatDate(int year, int month, int day)
	{
		return string.Format("{0}-{1}-{2}T00:00:00Z", year.ToString("D4"), month.ToString("D2"), day.ToString("D2"));
	}

	private static void AddResolvedClassificationKql(DataClassificationConfig entry, IClassificationRuleStore classificationStore, Dictionary<string, MapKqlPredicateValueDelegate> workloadPropertyValueMapping, string propertyName, Condition condition)
	{
		try
		{
			RuleDefinitionDetails ruleDetails = classificationStore.GetRuleDetails(entry.Id.ToString(), null);
			Value value = Value.CreateValue(entry);
			string item = workloadPropertyValueMapping[propertyName](value, ruleDetails);
			switch (condition.ConditionType)
			{
			case ConditionType.Or:
				(condition as OrCondition).SubConditions.Add(new EqualPredicate(new Property(propertyName, typeof(string)), new List<string>(1) { item }));
				break;
			case ConditionType.And:
				(condition as AndCondition).SubConditions.Add(new EqualPredicate(new Property(propertyName, typeof(string)), new List<string>(1) { item }));
				break;
			}
		}
		catch (ClassificationRuleStorePermanentException)
		{
		}
	}

	private static void AddLabelKql(DataClassificationLabelConfig labelConfig, string propertyName, Condition condition)
	{
		switch (condition.ConditionType)
		{
		case ConditionType.Or:
			(condition as OrCondition).SubConditions.Add(new EqualPredicate(new Property(propertyName, typeof(string)), new List<string>(1) { labelConfig.LabelName }));
			break;
		case ConditionType.And:
			(condition as AndCondition).SubConditions.Add(new EqualPredicate(new Property(propertyName, typeof(string)), new List<string>(1) { labelConfig.LabelName }));
			break;
		}
	}
}
