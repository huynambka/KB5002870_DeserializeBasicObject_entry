using System;
using System.Xml;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200107B RID: 4219
	internal class SPClientSideClassicWebPartItem
	{
		// Token: 0x0600AAA5 RID: 43685 RVA: 0x0044958C File Offset: 0x0044778C
		internal SPClientSideClassicWebPartItem(XmlDocument document, string group)
		{
			this.Group = group;
			this.Document = document;
		}

		// Token: 0x170033D8 RID: 13272
		// (get) Token: 0x0600AAA6 RID: 43686 RVA: 0x004495A2 File Offset: 0x004477A2
		// (set) Token: 0x0600AAA7 RID: 43687 RVA: 0x004495AA File Offset: 0x004477AA
		internal string Group { get; private set; }

		// Token: 0x170033D9 RID: 13273
		// (get) Token: 0x0600AAA8 RID: 43688 RVA: 0x004495B3 File Offset: 0x004477B3
		// (set) Token: 0x0600AAA9 RID: 43689 RVA: 0x004495BB File Offset: 0x004477BB
		internal XmlDocument Document { get; private set; }
	}
}
