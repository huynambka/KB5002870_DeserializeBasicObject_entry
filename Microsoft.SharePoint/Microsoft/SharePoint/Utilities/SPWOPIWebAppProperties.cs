using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002169 RID: 8553
	[ClientCallableType(ServerTypeId = "E6E88CA4-B529-4E87-9199-AEAA3F9D0CF9", Name = "WopiWebAppProperties", ValueObject = true, IsBeta = true)]
	[SubsetCallableType]
	public class SPWOPIWebAppProperties
	{
		// Token: 0x17006438 RID: 25656
		// (get) Token: 0x06014E44 RID: 85572 RVA: 0x0080CBD5 File Offset: 0x0080ADD5
		// (set) Token: 0x06014E45 RID: 85573 RVA: 0x0080CBDD File Offset: 0x0080ADDD
		[ClientCallable]
		public string App { get; set; }

		// Token: 0x17006439 RID: 25657
		// (get) Token: 0x06014E46 RID: 85574 RVA: 0x0080CBE6 File Offset: 0x0080ADE6
		// (set) Token: 0x06014E47 RID: 85575 RVA: 0x0080CBEE File Offset: 0x0080ADEE
		[ClientCallable]
		public string BootstrapperUrl { get; set; }

		// Token: 0x1700643A RID: 25658
		// (get) Token: 0x06014E48 RID: 85576 RVA: 0x0080CBF7 File Offset: 0x0080ADF7
		// (set) Token: 0x06014E49 RID: 85577 RVA: 0x0080CBFF File Offset: 0x0080ADFF
		[ClientCallable]
		public List<SPWebAppUrlsByAction> ListByAction { get; set; }
	}
}
