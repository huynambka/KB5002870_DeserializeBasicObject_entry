using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[DataContract]
public class AzureMetadata
{
	[DataMember(Name = "status")]
	public string status;

	[DataMember(Name = "error")]
	public AzureErrorStatus error;
}
