using System;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

[AttributeUsage(AttributeTargets.Parameter)]
public sealed class FunctionParameterInfoAttribute : Attribute
{
	public string Name { get; private set; }

	public string Description { get; private set; }

	public FunctionParameterInfoAttribute(string description, string name)
	{
		Name = name;
		Description = description;
	}
}
