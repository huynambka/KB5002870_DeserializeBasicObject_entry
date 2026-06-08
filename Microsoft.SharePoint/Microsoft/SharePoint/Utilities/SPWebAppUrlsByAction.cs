using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002168 RID: 8552
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "073E22D2-B763-4F8E-B3B0-8DC1E425AC62", Name = "WebAppUrlsByAction", ValueObject = true, IsBeta = true)]
	public class SPWebAppUrlsByAction
	{
		// Token: 0x17006436 RID: 25654
		// (get) Token: 0x06014E3F RID: 85567 RVA: 0x0080CBAB File Offset: 0x0080ADAB
		// (set) Token: 0x06014E40 RID: 85568 RVA: 0x0080CBB3 File Offset: 0x0080ADB3
		[ClientCallable]
		public string Action { get; set; }

		// Token: 0x17006437 RID: 25655
		// (get) Token: 0x06014E41 RID: 85569 RVA: 0x0080CBBC File Offset: 0x0080ADBC
		// (set) Token: 0x06014E42 RID: 85570 RVA: 0x0080CBC4 File Offset: 0x0080ADC4
		[ClientCallable]
		public List<WebAppExtUrlPair> UrlsByExt { get; set; }
	}
}
