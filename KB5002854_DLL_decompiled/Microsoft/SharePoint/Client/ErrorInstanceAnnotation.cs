using System;

namespace Microsoft.SharePoint.Client;

[Serializable]
public sealed class ErrorInstanceAnnotation
{
	public string Namespace { get; set; }

	public string Name { get; set; }

	public object Value { get; set; }

	public ErrorInstanceAnnotation(string nameSpace, string name, object value)
	{
		Namespace = nameSpace;
		Name = name;
		Value = value;
	}
}
