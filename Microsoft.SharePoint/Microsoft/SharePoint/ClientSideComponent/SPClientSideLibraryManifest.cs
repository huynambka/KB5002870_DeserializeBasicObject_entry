using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001064 RID: 4196
	[DataContract]
	public class SPClientSideLibraryManifest : SPClientSideComponentManifest
	{
		// Token: 0x170033A3 RID: 13219
		// (get) Token: 0x0600AA03 RID: 43523 RVA: 0x00447E86 File Offset: 0x00446086
		internal override IEnumerable<string> ExternalUrlDomains
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600AA04 RID: 43524 RVA: 0x00447E8C File Offset: 0x0044608C
		internal override SPClientSideComponentManifest DeepCopy()
		{
			SPClientSideComponentManifest spclientSideComponentManifest = new SPClientSideLibraryManifest();
			this.DeepCopyInternal(spclientSideComponentManifest);
			return spclientSideComponentManifest;
		}
	}
}
