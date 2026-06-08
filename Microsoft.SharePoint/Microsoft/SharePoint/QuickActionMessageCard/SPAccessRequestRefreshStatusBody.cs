using System;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard
{
	// Token: 0x020011E5 RID: 4581
	[ClientCallableType(ServerTypeId = "{A02B2338-C933-4364-98F1-D3D9BE85B3BE}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
	internal class SPAccessRequestRefreshStatusBody
	{
		// Token: 0x17003716 RID: 14102
		// (get) Token: 0x0600B6D4 RID: 46804 RVA: 0x00495967 File Offset: 0x00493B67
		// (set) Token: 0x0600B6D5 RID: 46805 RVA: 0x0049596F File Offset: 0x00493B6F
		[ClientCallableProperty(Name = "refreshStatus")]
		[JsonProperty(PropertyName = "refreshStatus")]
		public SPAccessRequestRefreshStatus RefreshStatus { get; set; }
	}
}
