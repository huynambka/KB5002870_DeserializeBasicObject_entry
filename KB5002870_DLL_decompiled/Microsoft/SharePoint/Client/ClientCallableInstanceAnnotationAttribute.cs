using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Property)]
public class ClientCallableInstanceAnnotationAttribute : Attribute
{
	public bool AlwaysReturn { get; set; }

	public string AppliesTo { get; private set; }

	public string Description { get; private set; }

	public string FullName => Namespace + "." + Name;

	public string Name { get; private set; }

	public string Namespace { get; private set; }

	public ClientCallableInstanceAnnotationAttribute(string termNamespace, string termName, string termDescription, string termAppliesTo)
	{
		AppliesTo = termAppliesTo;
		Description = termDescription;
		Name = termName;
		Namespace = termNamespace;
	}
}
