using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class PredicateCondition : PredicateConditionCommon
{
	private Property property;

	private Value value;

	public override Property Property
	{
		get
		{
			return property;
		}
		protected set
		{
			property = value;
		}
	}

	public Value Value
	{
		get
		{
			return value;
		}
		protected set
		{
			this.value = value;
		}
	}

	protected PredicateCondition()
	{
	}

	protected PredicateCondition(Property property, List<string> entries)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		if (entries == null || entries.Any((string entry) => entry == null))
		{
			throw new ArgumentNullException("entries");
		}
		this.property = property;
		value = BuildValue(entries) ?? Value.Empty;
	}

	protected PredicateCondition(Property property, List<List<KeyValuePair<string, string>>> entries)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		if (entries == null || entries.Any((List<KeyValuePair<string, string>> entry) => entry == null))
		{
			throw new ArgumentNullException("entries");
		}
		this.property = property;
		value = BuildValue(entries);
	}

	protected PredicateCondition(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		property = Property.CreateProperty(conditionData, creationContext);
		if (property == null)
		{
			throw new CompliancePolicyValidationException("property  must be specified");
		}
		if (conditionData.KeyValueEntries == null && conditionData.TextEntries == null)
		{
			throw new CompliancePolicyValidationException("entries must be specified");
		}
		if ((conditionData.KeyValueEntries != null && conditionData.KeyValueEntries.Any((List<KeyValuePair<string, string>> entry) => entry == null)) || (conditionData.TextEntries != null && conditionData.TextEntries.Any((string entry) => entry == null)))
		{
			throw new CompliancePolicyValidationException("entries can't contain null values");
		}
		if (conditionData.TextEntries != null && conditionData.KeyValueEntries != null && conditionData.TextEntries.Any() && conditionData.KeyValueEntries.Any())
		{
			throw new CompliancePolicyValidationException("Either key values enteries or text entries should be present");
		}
		if (conditionData.TextEntries != null && conditionData.TextEntries.Any())
		{
			value = BuildValue(conditionData.TextEntries) ?? Value.Empty;
		}
		else if (conditionData.KeyValueEntries != null && conditionData.KeyValueEntries.Any())
		{
			value = BuildValue(conditionData.KeyValueEntries);
		}
		if (value == null)
		{
			throw new CompliancePolicyValidationException("entries must be specified");
		}
	}

	protected override IEnumerable<string> GetMatchingResults(PolicyEvaluationContext context)
	{
		object obj = ((Value == null) ? string.Empty : Value.GetValue(context));
		List<string> list;
		if (obj != null && PolicyUtils.IsTypeCollection(obj.GetType()))
		{
			IEnumerable enumerable = (IEnumerable)obj;
			list = new List<string>(enumerable.Cast<object>().Count());
			foreach (object item in enumerable)
			{
				list.Add(item.ToString());
			}
		}
		else
		{
			List<string> list2 = new List<string>();
			list2.Add((obj == null) ? "null" : obj.ToString());
			list = list2;
		}
		return list;
	}

	protected virtual Value BuildValue(List<string> entries)
	{
		return Value.CreateValue((property == null) ? typeof(string) : property.Type, entries);
	}

	protected virtual Value BuildValue(List<List<KeyValuePair<string, string>>> entries)
	{
		return Value.CreateValue(entries);
	}

	protected int CompareComparablePropertyAndValue(PolicyEvaluationContext context)
	{
		if (Property.IsComparableTo(Value))
		{
			object obj = Property.GetValue(context);
			object obj2 = Value.GetValue(context);
			if (!(obj2 is IComparable))
			{
				throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' contains an invalid property '{Property.Name}'");
			}
			return ((IComparable)obj).CompareTo(obj2);
		}
		throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' is in inconsitent state due to unknown property '{property.Name}'");
	}

	protected bool CompareEquatablePropertyAndValue(PolicyEvaluationContext context)
	{
		if (Property.IsEquatableTo(Value))
		{
			object obj = Property.GetValue(context);
			object obj2 = Value.GetValue(context);
			if (obj == null && obj2 == null)
			{
				return true;
			}
			if (obj == null || obj2 == null)
			{
				return false;
			}
			if (!Argument.IsTypeEquatable(obj2.GetType()))
			{
				throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' contains an invalid property '{Property.Name}'");
			}
			return obj.Equals(obj2);
		}
		throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' is in inconsitent state due to unknown property '{property.Name}'");
	}
}
