using System;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class NullableConstraint : Constraint, IEquatable<NullableConstraint>
{
	public bool Nullable { get; private set; }

	public NullableConstraint(INullableConstraint nullableConstraint)
		: base(nullableConstraint)
	{
		Nullable = nullableConstraint.Nullable;
	}

	public NullableConstraint(bool isNullable, string constraintIdentifier)
		: base(constraintIdentifier)
	{
		Nullable = isNullable;
	}

	public bool Equals(NullableConstraint other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (Nullable != other.Nullable)
		{
			return false;
		}
		return Equals((Constraint)other);
	}

	public override bool Equals(object obj)
	{
		NullableConstraint other = obj as NullableConstraint;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int hashCode = base.GetHashCode();
		return hashCode ^ Nullable.GetHashCode();
	}
}
