using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "PopularQuery", ServerTypeId = "{CEA115D6-87EC-4e1c-AA4A-B8D44D6CD10D}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class PopularQuery
{
	[ClientCallable]
	[DataMember]
	public string QueryText { get; set; }

	[ClientCallable]
	[DataMember]
	public int QueryCount { get; set; }

	[ClientCallable]
	[DataMember]
	public int ClickCount { get; set; }

	[ClientCallable]
	[DataMember]
	public int LCID { get; set; }
}
