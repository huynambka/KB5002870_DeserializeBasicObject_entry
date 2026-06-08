using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[AttributeUsage(AttributeTargets.Property, Inherited = true)]
[Serializable]
public sealed class PropertyAttribute : Attribute
{
	internal readonly string DefaultName = string.Empty;

	private string name;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string DisplayName { get; set; }

	public string Description { get; set; }

	public string DefaultValue { get; set; }

	public string ValidRange { get; set; }

	public string Example { get; set; }

	public string Role { get; set; }

	public string ExpressionResultType { get; set; }

	public PropertyAttribute()
	{
		name = DefaultName;
		DisplayName = string.Empty;
		Description = string.Empty;
		DefaultValue = string.Empty;
		ValidRange = string.Empty;
		Example = string.Empty;
		Role = string.Empty;
		ExpressionResultType = ((AbstractTypeDescriptor)BuiltInTypes.BooleanType).TypeName;
	}

	public override string ToString()
	{
		return name + "=";
	}
}
