using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002167 RID: 8551
	[ClientCallableType(ServerTypeId = "65AB7214-194D-4DED-B1C9-0A2E01E30C81", Name = "WebAppExtUrlPair", ValueObject = true, IsBeta = true)]
	[SubsetCallableType]
	public class WebAppExtUrlPair
	{
		// Token: 0x17006434 RID: 25652
		// (get) Token: 0x06014E3A RID: 85562 RVA: 0x0080CB81 File Offset: 0x0080AD81
		// (set) Token: 0x06014E3B RID: 85563 RVA: 0x0080CB89 File Offset: 0x0080AD89
		[ClientCallable]
		public string Ext { get; set; }

		// Token: 0x17006435 RID: 25653
		// (get) Token: 0x06014E3C RID: 85564 RVA: 0x0080CB92 File Offset: 0x0080AD92
		// (set) Token: 0x06014E3D RID: 85565 RVA: 0x0080CB9A File Offset: 0x0080AD9A
		[ClientCallable]
		public string WacUrl { get; set; }
	}
}
