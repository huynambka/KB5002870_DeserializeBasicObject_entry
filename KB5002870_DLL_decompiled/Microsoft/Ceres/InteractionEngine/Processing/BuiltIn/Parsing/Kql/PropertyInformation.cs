using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public class PropertyInformation
{
	public string Name { get; set; }

	public Type Type { get; set; }

	public PropertyInformation(string name, Type type)
	{
		Name = name;
		Type = type;
	}
}
