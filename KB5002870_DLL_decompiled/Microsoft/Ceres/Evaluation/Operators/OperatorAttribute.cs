using System;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators;

[AttributeUsage(AttributeTargets.Class, Inherited = true)]
[Serializable]
public sealed class OperatorAttribute : NamedPlugInAttribute
{
	public const int MaxEdges = int.MaxValue;

	public string PrimaryPropertyNames { get; set; }

	public int MinInputCount { get; set; }

	public int MaxInputCount { get; set; }

	public int MinOutputCount { get; set; }

	public int MaxOutputCount { get; set; }

	[Obsolete("Will soon be removed. Use InputOutputRelation instead.")]
	public bool ChangesResultStructure { get; set; }

	public InputOutputRelation InputOutputRelation { get; set; }

	public OperatorAttribute(string name)
		: base(name)
	{
		MinInputCount = 1;
		MaxInputCount = 1;
		MinOutputCount = 1;
		MaxOutputCount = 1;
		ChangesResultStructure = true;
		InputOutputRelation = InputOutputRelation.Identity;
	}
}
