using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "PrimaryCityTime", ServerTypeId = "{C159D8DC-3CE2-4257-9C16-18592EF588AD}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal class PrimaryCityTime
{
	[ClientCallable]
	[DataMember(Name = "location")]
	public string Location { get; set; }

	[ClientCallable]
	[DataMember(Name = "time")]
	public string Time { get; set; }

	[ClientCallable]
	[DataMember(Name = "utcOffset")]
	public string UtcOffset { get; set; }
}
