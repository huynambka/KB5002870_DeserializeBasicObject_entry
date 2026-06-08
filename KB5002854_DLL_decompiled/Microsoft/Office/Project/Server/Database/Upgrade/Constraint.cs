using System;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class Constraint : IEquatable<Constraint>
{
	public string ConstraintIdentifier { get; private set; }

	protected Constraint(IConstraint constraint)
	{
		ConstraintIdentifier = constraint.ConstraintIdentifier;
	}

	protected Constraint(string constraintIdentifier)
	{
		ConstraintIdentifier = constraintIdentifier;
	}

	public static Constraint CreateInstance(IConstraint constraint)
	{
		if (constraint is INullableConstraint nullableConstraint)
		{
			return new NullableConstraint(nullableConstraint);
		}
		if (constraint is IUniqueConstraint uniqueConstraint)
		{
			return new UniqueConstraint(uniqueConstraint);
		}
		if (constraint is IDefaultConstraint defaultConstraint)
		{
			return new DefaultConstraint(defaultConstraint);
		}
		throw new InvalidOperationException("unknown constraint type: " + constraint.GetType().FullName);
	}

	public static Constraint CreateInstance(string constraintType, int indexType)
	{
		return constraintType switch
		{
			"PK" => new UniqueConstraint(indexType, isPrimaryKey: true), 
			"UQ" => new UniqueConstraint(indexType, isPrimaryKey: false), 
			_ => throw new InvalidOperationException("unknown constraint type: constraint type " + constraintType + ", index type " + indexType), 
		};
	}

	public bool Equals(Constraint other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		Constraint other = obj as Constraint;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
