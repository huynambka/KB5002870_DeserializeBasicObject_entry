using System;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class GraphValidatorAttribute : Attribute
{
	public string Name { get; private set; }

	public bool IsFailFast { get; set; }

	public bool IsMandatory { get; set; }

	public GraphValidatorAttribute(string name)
	{
		Name = name;
	}
}
