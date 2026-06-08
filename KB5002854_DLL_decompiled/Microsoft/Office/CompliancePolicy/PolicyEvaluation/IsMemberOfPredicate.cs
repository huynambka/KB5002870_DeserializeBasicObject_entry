using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class IsMemberOfPredicate : PredicateCondition
{
	private static readonly Version minVersion = new Version("1.00.0003.000");

	public override string Name => "isMemberOf";

	public override Version MinimumVersion => minVersion;

	public IsMemberOfPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
		if (!entries.Any())
		{
			throw new ArgumentException("entries can not be empty");
		}
	}

	public IsMemberOfPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		object obj = Property.GetValue(context);
		object obj2 = base.Value.GetValue(context);
		if (obj == null && obj2 == null)
		{
			return true;
		}
		if (obj == null || obj2 == null)
		{
			return false;
		}
		if (!Argument.IsTypeEquatable(obj2.GetType()) && !Argument.IsTypeEquatableCollection(obj2.GetType()))
		{
			throw new CompliancePolicyValidationException($"Rule '{context.CurrentRule.Name}' contains an invalid property '{Property.Name}'");
		}
		if (obj.GetType() == typeof(string) || Argument.IsTypeCollectionOfType(obj.GetType(), typeof(string)))
		{
			List<string> list = obj as List<string>;
			if (list == null)
			{
				list = new List<string>();
				list.Add(obj as string);
			}
			List<string> list2 = obj2 as List<string>;
			if (list2 == null)
			{
				list2 = new List<string>();
				list2.Add(obj2 as string);
			}
			if (list != null && list2 != null)
			{
				foreach (string item in list)
				{
					foreach (string item2 in list2)
					{
						if (IsMemberOf(item, item2))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		throw new NotImplementedException();
	}

	public virtual bool IsMemberOf(string userId, string groupId)
	{
		return false;
	}

	internal static IsMemberOfPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		return new IsMemberOfPredicate(conditionData, creationContext, loader);
	}
}
