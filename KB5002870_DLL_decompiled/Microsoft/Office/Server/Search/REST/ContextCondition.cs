using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "ContextCondition", ServerTypeId = "{d1d5434c-02e4-4e69-81cd-3f4e1a07937d}", SampleUrl = "{apiroot}/searchsetting/getpromotedresultqueryrules", ValueObject = true)]
public sealed class ContextCondition
{
	[ClientCallable]
	[DataMember]
	public string ContextConditionType { get; set; }

	[ClientCallable]
	[DataMember]
	public Guid SourceId { get; set; }
}
