using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

[AttributeUsage(AttributeTargets.Method)]
public sealed class FunctionInfoAttribute : Attribute
{
	private readonly IList<FunctionParameterInfoAttribute> parameters = new List<FunctionParameterInfoAttribute>();

	public string Description { get; private set; }

	public FunctionParameterInfoAttribute this[int index] => parameters[index];

	public int ParameterCount => parameters.Count;

	public FunctionInfoAttribute(string description)
	{
		Description = description;
	}

	public void AddFunctionParameter(FunctionParameterInfoAttribute parameter)
	{
		parameters.Add(parameter);
	}
}
