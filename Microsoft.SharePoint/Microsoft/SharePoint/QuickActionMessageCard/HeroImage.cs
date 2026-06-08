using System;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard
{
	// Token: 0x020011E2 RID: 4578
	[ClientCallableType(ServerTypeId = "{EDB2B3C0-1B2F-4F67-B2A8-C350007E4712}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
	internal class HeroImage
	{
		// Token: 0x1700370A RID: 14090
		// (get) Token: 0x0600B6B8 RID: 46776 RVA: 0x00495864 File Offset: 0x00493A64
		// (set) Token: 0x0600B6B9 RID: 46777 RVA: 0x0049586C File Offset: 0x00493A6C
		[ClientCallableProperty(Name = "image")]
		[JsonProperty(PropertyName = "image")]
		internal string Image { get; set; }
	}
}
