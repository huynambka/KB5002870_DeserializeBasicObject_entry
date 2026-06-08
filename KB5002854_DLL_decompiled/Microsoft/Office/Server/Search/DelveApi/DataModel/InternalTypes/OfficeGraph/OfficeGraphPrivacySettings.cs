using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;

[DataContract]
internal class OfficeGraphPrivacySettings
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public bool ActivitySharingDisabledForTenant { get; set; }

	[DataMember]
	public bool ActivitySharingDisabledForUser { get; set; }
}
