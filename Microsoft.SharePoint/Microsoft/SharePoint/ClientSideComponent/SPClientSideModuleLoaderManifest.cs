using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001065 RID: 4197
	[DataContract]
	public class SPClientSideModuleLoaderManifest : SPClientSideComponentManifest
	{
		// Token: 0x170033A4 RID: 13220
		// (get) Token: 0x0600AA06 RID: 43526 RVA: 0x00447EAF File Offset: 0x004460AF
		internal override IEnumerable<string> ExternalUrlDomains
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600AA07 RID: 43527 RVA: 0x00447EB4 File Offset: 0x004460B4
		internal override SPClientSideComponentManifest DeepCopy()
		{
			SPClientSideComponentManifest spclientSideComponentManifest = new SPClientSideModuleLoaderManifest();
			this.DeepCopyInternal(spclientSideComponentManifest);
			return spclientSideComponentManifest;
		}
	}
}
