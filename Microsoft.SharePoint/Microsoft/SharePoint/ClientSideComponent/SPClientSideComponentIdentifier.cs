using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200107E RID: 4222
	[ClientCallableType(Name = "SPClientSideComponentIdentifier", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, ServerTypeId = "{B8E5DEF1-DE2D-403C-AF1B-0F5B87233AA3}")]
	public class SPClientSideComponentIdentifier
	{
		// Token: 0x0600AACC RID: 43724 RVA: 0x0044A526 File Offset: 0x00448726
		[ClientCallable]
		public SPClientSideComponentIdentifier()
		{
		}

		// Token: 0x0600AACD RID: 43725 RVA: 0x0044A52E File Offset: 0x0044872E
		public SPClientSideComponentIdentifier(string id, string version = null)
		{
			this.Id = id;
			this.Version = version;
		}

		// Token: 0x170033DC RID: 13276
		// (get) Token: 0x0600AACE RID: 43726 RVA: 0x0044A544 File Offset: 0x00448744
		// (set) Token: 0x0600AACF RID: 43727 RVA: 0x0044A54C File Offset: 0x0044874C
		[ClientCallable(Name = "id")]
		public string Id { get; set; }

		// Token: 0x170033DD RID: 13277
		// (get) Token: 0x0600AAD0 RID: 43728 RVA: 0x0044A555 File Offset: 0x00448755
		// (set) Token: 0x0600AAD1 RID: 43729 RVA: 0x0044A55D File Offset: 0x0044875D
		[ClientCallable(Name = "version")]
		public string Version { get; set; }
	}
}
