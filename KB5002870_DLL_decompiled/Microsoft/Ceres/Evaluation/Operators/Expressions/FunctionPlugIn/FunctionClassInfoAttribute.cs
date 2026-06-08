using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

[AttributeUsage(AttributeTargets.Class)]
public sealed class FunctionClassInfoAttribute : Attribute
{
	private readonly IList<FunctionInfoAttribute> functions = new List<FunctionInfoAttribute>();

	public Type FunctionType { get; private set; }

	public string Description { get; private set; }

	public int NumberOfFunctions => functions.Count;

	public FunctionInfoAttribute this[int index] => functions[index];

	public FunctionClassInfoAttribute(Type functionType, string description)
	{
		FunctionType = functionType;
		Description = description;
	}

	public void AddFunction(FunctionInfoAttribute att)
	{
		functions.Add(att);
	}
}
