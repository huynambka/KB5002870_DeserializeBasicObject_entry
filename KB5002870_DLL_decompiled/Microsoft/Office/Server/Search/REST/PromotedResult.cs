using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "PromotedResults", ServerTypeId = "{eb8e9d33-5adf-40dc-883a-e4e862070e71}", SampleUrl = "{apiroot}/searchsetting/getpromotedresultqueryrules", ValueObject = true)]
public sealed class PromotedResult
{
	[ClientCallable]
	[DataMember]
	public string Title { get; set; }

	[ClientCallable]
	[DataMember]
	public string Description { get; set; }

	[ClientCallable]
	[DataMember]
	public string Url { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime LastModifiedTime { get; set; }

	[ClientCallable]
	[DataMember]
	public bool IsVisual { get; set; }
}
