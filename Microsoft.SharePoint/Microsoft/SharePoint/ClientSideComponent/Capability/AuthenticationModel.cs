using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.SharePoint.ClientSideComponent.Capability
{
	// Token: 0x02001074 RID: 4212
	[JsonConverter(typeof(StringEnumConverter))]
	public enum AuthenticationModel
	{
		// Token: 0x040061C2 RID: 25026
		OpenIDConnect,
		// Token: 0x040061C3 RID: 25027
		Federated
	}
}
