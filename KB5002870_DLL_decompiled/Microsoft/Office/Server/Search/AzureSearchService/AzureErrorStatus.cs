using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[DataContract]
public class AzureErrorStatus
{
	[DataMember(Name = "code")]
	public string code;

	[DataMember(Name = "message")]
	public string message;
}
