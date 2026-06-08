using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
internal class SPClientSideWebPartComponent
{
	[DataMember]
	internal Guid ClientSideWebPartId { get; set; }

	[DataMember]
	internal string Data { get; set; }

	[DataMember]
	internal string FlightName { get; set; }

	internal SPClientSideWebPartComponent()
	{
	}
}
