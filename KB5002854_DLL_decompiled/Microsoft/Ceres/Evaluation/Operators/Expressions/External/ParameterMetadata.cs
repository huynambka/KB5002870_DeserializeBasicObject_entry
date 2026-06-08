using System;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.External;

[Serializable]
public class ParameterMetadata
{
	public string Name { get; private set; }

	public string ParameterType { get; private set; }

	internal ParameterMetadata(string name, string type)
	{
		Name = name;
		ParameterType = type;
	}
}
