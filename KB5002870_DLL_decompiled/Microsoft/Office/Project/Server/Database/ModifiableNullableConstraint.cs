using System;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableNullableConstraint : ModifiableConstraint, INullableConstraint, IConstraint
{
	public bool Nullable { get; set; }

	public ModifiableNullableConstraint(IConstraint constraint)
		: base(constraint)
	{
		if (constraint is INullableConstraint nullableConstraint)
		{
			Nullable = nullableConstraint.Nullable;
			return;
		}
		throw new ArgumentException("Object inheriting INullableConstraint is expected", "constraint");
	}

	public ModifiableNullableConstraint(string constraintIdentifier, bool nullable)
		: base(constraintIdentifier)
	{
		Nullable = nullable;
	}
}
