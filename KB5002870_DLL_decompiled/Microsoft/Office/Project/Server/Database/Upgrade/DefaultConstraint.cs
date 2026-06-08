using System;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class DefaultConstraint : Constraint, IEquatable<DefaultConstraint>
{
	public string DefaultExpression { get; private set; }

	public DefaultConstraint(IDefaultConstraint defaultConstraint)
		: base(defaultConstraint)
	{
		DefaultExpression = defaultConstraint.DefaultExpression;
	}

	public DefaultConstraint(string defaultExpression, string constraintIdentifier)
		: base(constraintIdentifier)
	{
		DefaultExpression = defaultExpression;
	}

	public bool Equals(DefaultConstraint other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (DefaultExpression != other.DefaultExpression)
		{
			return false;
		}
		return Equals((Constraint)other);
	}

	public override bool Equals(object obj)
	{
		DefaultConstraint other = obj as DefaultConstraint;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int hashCode = base.GetHashCode();
		return hashCode ^ DefaultExpression.GetHashCode();
	}
}
