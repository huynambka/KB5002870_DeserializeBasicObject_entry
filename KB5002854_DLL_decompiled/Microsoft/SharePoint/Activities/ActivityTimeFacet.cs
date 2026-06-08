using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "248717D0-28EE-4F72-BB1F-945CBC78E44E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class ActivityTimeFacet
{
	[ClientCallable(Name = "recordedTime")]
	[DataMember]
	public string RecordedTime { get; internal set; }

	[ClientCallable(Name = "lastRecordedTime")]
	[DataMember]
	public string LastRecordedTime { get; internal set; }

	[ClientCallable(Name = "observedTime")]
	[DataMember]
	public string ObservedTime { get; internal set; }
}
