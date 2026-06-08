using System;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class ConstantInfoAttribute : Attribute
{
	public string Description { get; private set; }

	public ConstantInfoAttribute(string description)
	{
		Description = description;
	}
}
