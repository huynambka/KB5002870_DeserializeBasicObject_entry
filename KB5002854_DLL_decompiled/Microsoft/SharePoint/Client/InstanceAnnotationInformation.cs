namespace Microsoft.SharePoint.Client;

public sealed class InstanceAnnotationInformation
{
	public bool AlwaysReturn { get; set; }

	public string AppliesTo { get; set; }

	public string Description { get; set; }

	public string FullName => Namespace + "." + Name;

	public string Name { get; set; }

	public string Namespace { get; set; }

	public string Type { get; set; }
}
