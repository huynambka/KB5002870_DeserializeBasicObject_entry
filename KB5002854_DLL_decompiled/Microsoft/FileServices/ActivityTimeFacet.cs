using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "activityTimes", RequiredRight = ResourceRight.None, ServerTypeId = "A46BAEC2-42EC-4F52-8D14-E9FD3C7CFBAE", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[DataContract]
internal sealed class ActivityTimeFacet
{
	[ClientCallableProperty(Name = "recordedTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public string RecordedTime { get; internal set; }

	[ClientCallableProperty(Name = "observedTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public string ObservedTime { get; internal set; }

	[ClientCallableProperty(Name = "lastRecordedTime", RequiredRight = ResourceRight.None, SetProperty = false)]
	[DataMember]
	public string LastRecordedTime { get; internal set; }

	internal ActivityTimeFacet()
	{
	}
}
