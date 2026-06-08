using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001069 RID: 4201
	[DataContract]
	public class SPClientSideMultiVersionManifest<T> : SPClientSideMultiVersionManifest where T : SPClientSideComponentManifest
	{
		// Token: 0x170033B1 RID: 13233
		// (get) Token: 0x0600AA28 RID: 43560 RVA: 0x004483D8 File Offset: 0x004465D8
		// (set) Token: 0x0600AA29 RID: 43561 RVA: 0x004483E0 File Offset: 0x004465E0
		[DataMember(Name = "versions")]
		public Dictionary<string, T> Versions { get; set; }
	}
}
