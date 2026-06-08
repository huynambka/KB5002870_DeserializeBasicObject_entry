using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.IR;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Internal;

[DataContract]
internal class SPTrackedItemUpdatesRequest
{
	[ClientCallableProperty]
	[DataMember]
	internal string UserLogin { get; set; }

	[ClientCallableProperty]
	[DataMember]
	internal string UserEmail { get; set; }

	[ClientCallableProperty]
	[DataMember]
	internal string TrackedItemsAsJson { get; set; }

	[ClientCallableProperty]
	[DataMember]
	internal DateTime TimeStamp { get; set; }

	internal List<IRReference> TrackedItems => JsonConvert.DeserializeObject<List<IRReference>>(TrackedItemsAsJson);
}
