using System;

namespace Microsoft.Office.Server.Search.Internal.UI;

[Serializable]
public class TemplateVariable
{
	public string Name { get; set; }

	public string Value { get; set; }

	public bool NotApplicable { get; set; }

	public bool IsComplex { get; set; }

	public TemplateVariable(string name, string value)
	{
		Name = name;
		Value = value;
	}
}
