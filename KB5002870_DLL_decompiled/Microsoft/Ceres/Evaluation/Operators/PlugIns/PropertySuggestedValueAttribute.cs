using System;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class PropertySuggestedValueAttribute : Attribute
{
	public string Value { get; set; }

	public string Explanation { get; set; }

	public PropertySuggestedValueAttribute()
	{
		Value = string.Empty;
		Explanation = string.Empty;
	}
}
