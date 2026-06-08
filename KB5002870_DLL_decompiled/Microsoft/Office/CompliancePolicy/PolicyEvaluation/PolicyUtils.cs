using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public static class PolicyUtils
{
	public const string DefaultLocaleName = "en-us";

	public const string DefaultLocaleKeyName = "default";

	public static readonly CultureInfo DefaultCulture = new CultureInfo("en-us");

	private static readonly List<Type> restrictiveBaseActions = new List<Type>
	{
		typeof(BlockAccessAction),
		typeof(EncryptAction)
	};

	private static readonly IDictionary<ConditionType, Func<Condition, IEnumerable<Condition>>> nonLeafConditionTypesTable = new Dictionary<ConditionType, Func<Condition, IEnumerable<Condition>>>
	{
		{
			ConditionType.And,
			(Condition condition) => ((AndCondition)condition).SubConditions
		},
		{
			ConditionType.Or,
			(Condition condition) => ((OrCondition)condition).SubConditions
		},
		{
			ConditionType.Not,
			(Condition condition) => new Condition[1] { ((NotCondition)condition).SubCondition }
		},
		{
			ConditionType.DynamicQuery,
			(Condition condition) => new Condition[1] { ((QueryPredicate)condition).SubCondition }
		}
	};

	private static readonly IReadOnlyDictionary<Mode, RuleMode> ruleModeMapping = new Dictionary<Mode, RuleMode>
	{
		{
			Mode.Audit,
			RuleMode.Audit
		},
		{
			Mode.AuditAndNotify,
			RuleMode.AuditAndNotify
		},
		{
			Mode.Deleted,
			RuleMode.PendingDeletion
		},
		{
			Mode.PendingDeletion,
			RuleMode.PendingDeletion
		},
		{
			Mode.Enforce,
			RuleMode.Enforce
		}
	};

	public static RuleMode ToUpeMode(this Mode mode)
	{
		return ruleModeMapping[mode];
	}

	public static Condition LookUpCondition(Condition rootCondition, Type targetConditionType)
	{
		ArgumentValidator.ThrowIfNull("rootCondition", rootCondition);
		ArgumentValidator.ThrowIfNull("targetConditionType", targetConditionType);
		if (!targetConditionType.IsSubclassOf(typeof(Condition)))
		{
			throw new ArgumentException("targetCondition is not Condition type: " + targetConditionType);
		}
		return InternalLookUpCondition(rootCondition, targetConditionType);
	}

	public static IDictionary<Condition, int> LookUpConditionWithNotCondition(Condition rootCondition, Type targetConditionType)
	{
		ArgumentValidator.ThrowIfNull("rootCondition", rootCondition);
		ArgumentValidator.ThrowIfNull("targetConditionType", targetConditionType);
		if (!targetConditionType.IsSubclassOf(typeof(Condition)))
		{
			throw new ArgumentException("targetCondition is not Condition type: " + targetConditionType);
		}
		IDictionary<Condition, int> dictionary = new Dictionary<Condition, int>();
		int currentNotHits = ((rootCondition is NotCondition) ? 1 : 0);
		InternalLookUpConditionWithNotCondition(rootCondition, targetConditionType, dictionary, currentNotHits);
		return dictionary;
	}

	public static List<Condition> GetSubConditions(Condition predicate)
	{
		List<Condition> result = null;
		Type type = predicate.GetType();
		if (type == typeof(AndCondition))
		{
			result = ((AndCondition)predicate).SubConditions;
		}
		if (type == typeof(OrCondition))
		{
			result = ((OrCondition)predicate).SubConditions;
		}
		if (type == typeof(NotCondition))
		{
			List<Condition> list = new List<Condition>(1);
			list.Add(((NotCondition)predicate).SubCondition);
			result = list;
		}
		return result;
	}

	public static HashSet<Guid> GetClassificationsFromCondition(Condition predicate)
	{
		List<Guid> list = new List<Guid>(4);
		List<Condition> subConditions = GetSubConditions(predicate);
		if (subConditions != null)
		{
			foreach (Condition item in subConditions)
			{
				list.AddRange(GetClassificationsFromCondition(item));
			}
			return new HashSet<Guid>(list);
		}
		if (predicate is ContentContainsSensitiveInformationPredicate)
		{
			ContentContainsSensitiveInformationPredicate contentContainsSensitiveInformationPredicate = (ContentContainsSensitiveInformationPredicate)predicate;
			return new HashSet<Guid>(contentContainsSensitiveInformationPredicate.ClassificationConfigList.Select((DataClassificationConfig c) => c.Id).Distinct());
		}
		return new HashSet<Guid>();
	}

	public static List<string> GenerateMatchedLabels(IEnumerable<string> labelsResults, PolicyRule rule)
	{
		if (labelsResults != null && labelsResults.Any())
		{
			List<string> labelsFromCondition = GetLabelsFromCondition(rule.Condition);
			return labelsResults.Intersect(labelsFromCondition, StringComparer.CurrentCultureIgnoreCase).ToList();
		}
		return new List<string>();
	}

	public static List<string> GetLabelsFromCondition(Condition predicate)
	{
		List<string> list = new List<string>();
		List<Condition> subConditions = GetSubConditions(predicate);
		if (subConditions != null)
		{
			foreach (Condition item in subConditions)
			{
				list.AddRange(GetLabelsFromCondition(item));
			}
			return list;
		}
		if (predicate is ContentContainsSensitiveInformationPredicate { ClassificationGroupConfig: not null } contentContainsSensitiveInformationPredicate)
		{
			return contentContainsSensitiveInformationPredicate.ClassificationGroupConfig.Select((DataClassificationGroupConfig c) => c.LabelConfig).SelectMany((IDictionary<string, DataClassificationLabelConfig> x) => x.Keys).ToList();
		}
		return new List<string>();
	}

	public static Dictionary<Guid, string> GetMatchingClassifications(PolicyEvaluationContext context)
	{
		return GetMatchingClassifications(context, CultureInfo.CreateSpecificCulture("en-us"));
	}

	public static Dictionary<Guid, string> GetMatchingClassifications(PolicyEvaluationContext context, CultureInfo languageLocale)
	{
		HashSet<Guid> classificationsFromCondition = GetClassificationsFromCondition(context.CurrentRule.Condition);
		IEnumerable<Guid> source = context.SourceItem.ClassificationDiscovered.Keys.Intersect(classificationsFromCondition);
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		foreach (Guid item in source.Distinct())
		{
			bool flag = false;
			try
			{
				string ruleId = item.ToString("D");
				RuleDefinitionDetails ruleDetails = context.ClassificationStore.GetRuleDetails(ruleId, languageLocale.Name);
				if (ruleDetails != null && ruleDetails.LocalizableDetails != null)
				{
					KeyValuePair<string, CLASSIFICATION_DEFINITION_DETAILS> keyValuePair = ruleDetails.LocalizableDetails.FirstOrDefault();
					if (keyValuePair.Key != null)
					{
						dictionary.Add(item, keyValuePair.Value.DefinitionName);
						flag = true;
					}
				}
				if (!flag)
				{
					context.TraceAndLogError(null, "Classification name resolution failed. GetRuleDetails API returned no data for classification resolution failed for classification ID: '{0}'", item);
				}
			}
			catch (ClassificationRuleStorePermanentException ex)
			{
				context.TraceAndLogError(ex, "Classification resolution failed for classification ID: '{0}', Error details: '{1}'", item, ex.Message);
			}
			if (!flag)
			{
				string value = item.ToString("D");
				dictionary.Add(item, value);
			}
		}
		return dictionary;
	}

	public static RuleTag CreateSingleValueRuleTag(string tagName, string tagValue)
	{
		RuleTag ruleTag = new RuleTag(tagName, "nonSerializableType");
		ruleTag.Data[tagName] = tagValue;
		return ruleTag;
	}

	public static Dictionary<string, string> CreateSingleValueRuleTagForDto(string tagName, string tagValue)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(3);
		dictionary["name"] = tagName;
		dictionary["type"] = "nonSerializableType";
		dictionary[tagName] = tagValue;
		return dictionary;
	}

	public static string GetSingleValueRuleTagValue(PolicyRule rule, string tagName)
	{
		string result = null;
		RuleTag ruleTag = rule.GetTags("nonSerializableType").FirstOrDefault((RuleTag t) => t.Name == tagName);
		if (ruleTag != null && ruleTag.Data.ContainsKey(tagName))
		{
			result = ruleTag.Data[tagName];
		}
		return result;
	}

	public static bool IsRestrictiveAction(Action action)
	{
		return restrictiveBaseActions.Any((Type p) => p.IsAssignableFrom(action.GetType()));
	}

	public static void SaveComplianceItem(ComplianceItem item)
	{
		if (!item.IsDeleted)
		{
			if (item.ComplianceItemProperties != null)
			{
				item.ComplianceItemProperties.LastPolicyEvaluatedTimeUtc = DateTime.UtcNow;
				item.ComplianceItemProperties.IsDirty = true;
			}
			if (item.IsDirty)
			{
				item.Save();
			}
		}
	}

	public static RuleOverrideOptions GetRuleOverrideOptions(PolicyRule rule)
	{
		RuleOverrideOptions result = RuleOverrideOptions.None;
		if (rule.Actions.FirstOrDefault((Action p) => p is NotifyUserAction) is NotifyUserAction notifyUserAction)
		{
			result = notifyUserAction.OverrideOption;
		}
		return result;
	}

	public static IEnumerable<Action> GetEffectiveActions(PolicyRule rule)
	{
		List<Action> list = new List<Action>((rule.Actions != null) ? rule.Actions.Count : 0);
		if (rule.Enabled == RuleState.Enabled)
		{
			switch (rule.Mode)
			{
			case RuleMode.Enforce:
				list.AddRange(rule.Actions);
				break;
			case RuleMode.Audit:
			case RuleMode.AuditAndNotify:
			{
				if (rule.Mode == RuleMode.AuditAndNotify)
				{
					Action action = rule.Actions.FirstOrDefault((Action p) => p is NotifyUserAction);
					if (action != null)
					{
						list.Add(action);
					}
				}
				Action action2 = rule.Actions.FirstOrDefault((Action p) => p is GenerateIncidentReportAction);
				if (action2 != null)
				{
					list.Add(action2);
				}
				break;
			}
			}
		}
		return list;
	}

	public static T GetLocalizedValue<T>(IDictionary<string, T> localizedObjects)
	{
		return GetLocalizedValue(localizedObjects, null);
	}

	public static T GetLocalizedValue<T>(IDictionary<string, T> localizedObjects, CultureInfo culture)
	{
		if (culture == null)
		{
			culture = DefaultCulture;
		}
		if (!localizedObjects.Any())
		{
			return default(T);
		}
		Dictionary<string, T> dictionary = new Dictionary<string, T>(localizedObjects, StringComparer.OrdinalIgnoreCase);
		int num = 5;
		while (num-- > 0)
		{
			if (dictionary.ContainsKey(culture.Name))
			{
				return dictionary[culture.Name];
			}
			culture = culture.Parent;
			if (culture.Equals(CultureInfo.InvariantCulture))
			{
				break;
			}
		}
		if (dictionary.ContainsKey("default"))
		{
			return dictionary["default"];
		}
		if (dictionary.ContainsKey(DefaultCulture.Name))
		{
			return dictionary[DefaultCulture.Name];
		}
		if (!DefaultCulture.Parent.Equals(CultureInfo.InvariantCulture) && dictionary.ContainsKey(DefaultCulture.Parent.Name))
		{
			return dictionary[DefaultCulture.Parent.Name];
		}
		return dictionary.FirstOrDefault().Value;
	}

	public static bool CompareGuidValues(object leftValue, object rightValue)
	{
		if (leftValue == null && rightValue == null)
		{
			return true;
		}
		if (leftValue == null || rightValue == null)
		{
			return false;
		}
		Guid? guid = leftValue as Guid?;
		if (guid.HasValue)
		{
			Guid? guid2 = rightValue as Guid?;
			if (guid2.HasValue)
			{
				return guid.Equals(guid2);
			}
			if (rightValue is IEnumerable<Guid> collection)
			{
				return MatchAny(collection, guid.Value);
			}
		}
		if (leftValue is IEnumerable<Guid> enumerable)
		{
			Guid? guid3 = rightValue as Guid?;
			if (guid3.HasValue)
			{
				return MatchAny(enumerable, guid3.Value);
			}
			if (rightValue is IEnumerable<Guid> listY)
			{
				return MatchAny(enumerable, listY);
			}
		}
		throw new CompliancePolicyException("Only Guid values are supported!");
	}

	public static string DateTimeToUtcString(DateTime input)
	{
		return input.ToUniversalTime().ToString("u", CultureInfo.InvariantCulture);
	}

	public static bool TryParseNullableDateTimeUtc(string input, out DateTime? outputDate)
	{
		if (string.IsNullOrEmpty(input))
		{
			outputDate = null;
			return true;
		}
		if (DateTime.TryParse(input, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AssumeUniversal, out var result))
		{
			outputDate = result;
			return true;
		}
		outputDate = null;
		return false;
	}

	public static bool TryParseBool(string input, bool defaultValue, out bool output)
	{
		if (string.IsNullOrEmpty(input))
		{
			output = defaultValue;
			return true;
		}
		if (bool.TryParse(input, out output))
		{
			return true;
		}
		output = defaultValue;
		return false;
	}

	public static bool IsTypeCollection(Type type)
	{
		if (type != typeof(string))
		{
			return type.GetInterface(typeof(IEnumerable).FullName) != null;
		}
		return false;
	}

	public static KeyValuePair<string, string>? GetKeyValuePair(this IEnumerable<KeyValuePair<string, string>> collection, string key)
	{
		return collection?.Where((KeyValuePair<string, string> x) => string.Equals(key, x.Key, StringComparison.OrdinalIgnoreCase)).Cast<KeyValuePair<string, string>?>().FirstOrDefault();
	}

	internal static int CompareRestrictiveActions(this PolicyRule thisRule, PolicyRule otherRule)
	{
		IEnumerable<int> source = from p in restrictiveBaseActions
			where thisRule.Actions.Any(p.IsInstanceOfType)
			select restrictiveBaseActions.IndexOf(p);
		IEnumerable<int> source2 = from p in restrictiveBaseActions
			where otherRule.Actions.Any(p.IsInstanceOfType)
			select restrictiveBaseActions.IndexOf(p);
		int num = (source.Any() ? source.Min() : restrictiveBaseActions.Count);
		int num2 = (source2.Any() ? source2.Min() : restrictiveBaseActions.Count);
		return num2 - num;
	}

	internal static PolicyRule ConvertStorageRuleToUpeRule(PolicyRuleConfig storageRule, RuleParser ruleParser, PolicyDefinitionConfig policy)
	{
		PolicyRule rule = ruleParser.GetRule(storageRule.RuleBlob);
		if (rule != null)
		{
			StampStoragePropertiesOnUpeRule(rule, storageRule, policy);
		}
		return rule;
	}

	internal static void StampStoragePropertiesOnUpeRule(PolicyRule upeRule, PolicyRuleConfig storageRule, PolicyDefinitionConfig policy)
	{
		upeRule.AddTag(CreateSingleValueRuleTag("policyId", policy.Identity.ToString()));
		upeRule.AddTag(CreateSingleValueRuleTag("policyName", policy.Name));
		upeRule.ImmutableId = storageRule.Identity;
		upeRule.Priority = storageRule.Priority;
		upeRule.Mode = policy.Mode.ToUpeMode();
		upeRule.WhenChangedUtc = storageRule.WhenChangedUTC;
		upeRule.ApplicableWorkload = storageRule.Workload;
		if (!policy.Enabled)
		{
			upeRule.Enabled = RuleState.Disabled;
		}
		else
		{
			upeRule.Enabled = ((!storageRule.Enabled) ? RuleState.Disabled : RuleState.Enabled);
		}
	}

	internal static RulePackageData ConvertStorageRuleToUpeRule(PolicyRuleConfig storageRule, PolicyDefinitionConfig policy)
	{
		RulePackageData rulePackage = new RuleDataParser(new Version(int.MaxValue, 0, 0, 0)).GetRulePackage(storageRule.RuleBlob);
		RuleState state = ((!policy.Enabled || !storageRule.Enabled) ? RuleState.Disabled : RuleState.Enabled);
		rulePackage.Rule.RuleTags.Add(CreateSingleValueRuleTagForDto("policyId", policy.Identity.ToString()));
		rulePackage.Rule.RuleTags.Add(CreateSingleValueRuleTagForDto("policyName", policy.Name));
		rulePackage.Rule.AttributeData["id"] = storageRule.Identity.ToString();
		rulePackage.Rule.AttributeData["mode"] = policy.Mode.ToUpeMode().ToString();
		rulePackage.Rule.AttributeData["enabled"] = RuleConstants.StringFromRuleState(state);
		return rulePackage;
	}

	internal static Condition InternalLookUpCondition(Condition rootCondition, Type targetConditionType)
	{
		if (rootCondition.GetType() == targetConditionType || rootCondition.GetType().IsSubclassOf(targetConditionType))
		{
			return rootCondition;
		}
		if (nonLeafConditionTypesTable.Keys.Contains(rootCondition.ConditionType))
		{
			IEnumerable<Condition> enumerable = nonLeafConditionTypesTable[rootCondition.ConditionType](rootCondition);
			foreach (Condition item in enumerable)
			{
				Condition condition = InternalLookUpCondition(item, targetConditionType);
				if (condition != null)
				{
					return condition;
				}
			}
			return null;
		}
		return null;
	}

	internal static void InternalLookUpConditionWithNotCondition(Condition rootCondition, Type targetConditionType, IDictionary<Condition, int> map, int currentNotHits)
	{
		if (rootCondition.GetType() == targetConditionType || rootCondition.GetType().IsSubclassOf(targetConditionType))
		{
			map.Add(rootCondition, currentNotHits);
		}
		else
		{
			if (!nonLeafConditionTypesTable.Keys.Contains(rootCondition.ConditionType))
			{
				return;
			}
			IEnumerable<Condition> enumerable = nonLeafConditionTypesTable[rootCondition.ConditionType](rootCondition);
			foreach (Condition item in enumerable)
			{
				int currentNotHits2 = ((item is NotCondition) ? (currentNotHits + 1) : currentNotHits);
				InternalLookUpConditionWithNotCondition(item, targetConditionType, map, currentNotHits2);
			}
		}
	}

	internal static bool CompareStringValues(object leftValue, object rightValue, IStringComparer comparer)
	{
		if (leftValue == null && rightValue == null)
		{
			return true;
		}
		if (leftValue == null || rightValue == null)
		{
			return false;
		}
		if (leftValue is string text)
		{
			if (rightValue is string y)
			{
				return comparer.Equals(text, y);
			}
			if (rightValue is IEnumerable<string> stringCollection)
			{
				return MatchAny(stringCollection, text, comparer);
			}
		}
		if (leftValue is IEnumerable<string> enumerable)
		{
			if (rightValue is string str)
			{
				return MatchAny(enumerable, str, comparer);
			}
			if (rightValue is IEnumerable<string> listY)
			{
				return MatchAny(enumerable, listY, comparer);
			}
		}
		throw new CompliancePolicyException("Only string values are supported!");
	}

	internal static bool CompareValues(object leftValue, object rightValue)
	{
		if (leftValue == null && rightValue == null)
		{
			return true;
		}
		if (leftValue == null || rightValue == null)
		{
			return false;
		}
		bool flag = IsTypeCollection(leftValue.GetType());
		bool flag2 = IsTypeCollection(rightValue.GetType());
		if (!flag)
		{
			if (!flag2)
			{
				return leftValue.Equals(rightValue);
			}
			return MatchAny((IEnumerable)rightValue, leftValue);
		}
		if (!flag2)
		{
			return MatchAny((IEnumerable)leftValue, rightValue);
		}
		return CollectionMatchAny((IEnumerable)leftValue, (IEnumerable)rightValue);
	}

	internal static bool MatchAny<T>(IEnumerable<T> collection, T item)
	{
		return collection?.Any((T entry) => entry.Equals(item)) ?? false;
	}

	internal static bool MatchAny<T>(IEnumerable<T> listX, IEnumerable<T> listY)
	{
		if (listX == null || listY == null)
		{
			return false;
		}
		return (from x in listX
			from y in listY
			where x.Equals(y)
			select x).Any();
	}

	internal static bool MatchAny(IEnumerable<string> stringCollection, string str, IStringComparer comparer)
	{
		return stringCollection?.Any((string entry) => comparer.Equals(entry, str)) ?? false;
	}

	internal static bool MatchAny(IEnumerable<string> listX, IEnumerable<string> listY, IStringComparer comparer)
	{
		if (listX == null || listY == null)
		{
			return false;
		}
		return (from x in listX
			from y in listY
			where comparer.Equals(x, y)
			select x).Any();
	}

	internal static bool ContainsNonNullOrEmptyValue(IDictionary<string, string> dictionary, string key)
	{
		if (dictionary.ContainsKey(key))
		{
			return !string.IsNullOrEmpty(dictionary[key]);
		}
		return false;
	}

	internal static List<RuleTag> ConstructRuleTags(List<Dictionary<string, string>> tags)
	{
		List<RuleTag> list = new List<RuleTag>(tags?.Count ?? 0);
		if (tags != null)
		{
			foreach (Dictionary<string, string> tag in tags)
			{
				string value = null;
				string value2 = null;
				if (!tag.TryGetValue("name", out value) || !tag.TryGetValue("type", out value2))
				{
					throw new CompliancePolicyValidationException("Rule tag must contain a name and a type.");
				}
				if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(value2))
				{
					throw new CompliancePolicyValidationException("Rule tag must contain non-null or empty name and type.");
				}
				RuleTag ruleTag = new RuleTag(value, value2);
				foreach (KeyValuePair<string, string> item in tag)
				{
					if (!string.Equals(item.Key, "name") && !string.Equals(item.Key, "type"))
					{
						ruleTag.Data.Add(item.Key, item.Value);
					}
				}
				list.Add(ruleTag);
			}
		}
		return list;
	}

	private static bool MatchAny(IEnumerable collection, object item)
	{
		foreach (object item2 in collection)
		{
			if (item2 != null && item2.Equals(item))
			{
				return true;
			}
		}
		return false;
	}

	private static bool CollectionMatchAny(IEnumerable collection1, IEnumerable collection2)
	{
		foreach (object item in collection1)
		{
			foreach (object item2 in collection2)
			{
				if (item == null && item2 == null)
				{
					return true;
				}
				if (item != null && item.Equals(item2))
				{
					return true;
				}
			}
		}
		return false;
	}
}
