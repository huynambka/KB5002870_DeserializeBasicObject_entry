using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[DataContract]
public class AzureSubmitResult
{
	[DataMember(Name = "status")]
	public string status;
}
