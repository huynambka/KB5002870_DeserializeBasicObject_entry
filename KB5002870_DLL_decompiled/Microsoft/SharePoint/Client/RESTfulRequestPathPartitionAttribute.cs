using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
public class RESTfulRequestPathPartitionAttribute : Attribute
{
	private string partition;

	public string Partition => partition;

	public string EntityContainerFullName { get; set; }

	public ODataProtocolVersion DefaultODataProtocolVersion { get; set; }

	public string MetadataDocumentName { get; set; }

	public RESTfulRequestPathPartitionAttribute(string partition)
	{
		this.partition = partition;
	}
}
