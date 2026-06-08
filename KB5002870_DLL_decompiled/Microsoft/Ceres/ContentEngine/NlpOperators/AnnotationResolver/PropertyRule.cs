using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;

namespace Microsoft.Ceres.ContentEngine.NlpOperators.AnnotationResolver;

[Serializable]
public class PropertyRule : EqualityComparer<PropertyRule>
{
	[Tuple(TuplePosition = 0)]
	public string Entity { get; set; }

	[Tuple(TuplePosition = 1)]
	public string Rule { get; set; }

	public PropertyRule()
	{
	}

	public PropertyRule(string entity, string rule)
	{
		Entity = entity;
		Rule = rule;
	}

	public override bool Equals(PropertyRule x, PropertyRule y)
	{
		if (x == null && y == null)
		{
			return true;
		}
		if (x == null || y == null)
		{
			return false;
		}
		return x.Equals(y);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is PropertyRule propertyRule))
		{
			return false;
		}
		if (object.Equals(propertyRule.Entity, Entity))
		{
			return object.Equals(propertyRule.Rule, Rule);
		}
		return false;
	}

	public override int GetHashCode(PropertyRule obj)
	{
		return obj.GetHashCode();
	}

	public override int GetHashCode()
	{
		if (Entity != null || Rule != null)
		{
			return (Entity + Rule).GetHashCode();
		}
		return 0;
	}
}
