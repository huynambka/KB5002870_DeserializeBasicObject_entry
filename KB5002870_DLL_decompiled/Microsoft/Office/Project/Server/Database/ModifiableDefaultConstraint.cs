using System;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableDefaultConstraint : ModifiableConstraint, IDefaultConstraint, IConstraint
{
	public string DefaultExpression { get; set; }

	public ModifiableDefaultConstraint(IConstraint constraint)
		: base(constraint)
	{
		if (constraint is IDefaultConstraint defaultConstraint)
		{
			DefaultExpression = defaultConstraint.DefaultExpression;
			return;
		}
		throw new ArgumentException("Object inheriting IDefaultConstraint is expected", "constraint");
	}

	public ModifiableDefaultConstraint(string constraintIdentifier, string defaultExpression)
		: base(constraintIdentifier)
	{
		DefaultExpression = defaultExpression;
	}
}
