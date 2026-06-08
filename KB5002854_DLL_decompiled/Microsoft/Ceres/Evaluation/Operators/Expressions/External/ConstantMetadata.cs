using System;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.External;

[Serializable]
public class ConstantMetadata
{
	public string Name { get; private set; }

	public string ConstantType { get; private set; }

	internal ConstantMetadata(string name, string type)
	{
		Name = name;
		ConstantType = type;
	}

	public override string ToString()
	{
		return Name + " : " + ConstantType;
	}
}
