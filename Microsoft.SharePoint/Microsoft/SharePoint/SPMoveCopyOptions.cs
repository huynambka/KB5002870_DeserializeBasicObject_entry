using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001549 RID: 5449
	[ClientCallableType(ServerTypeId = "{b3ff81b8-6cec-4ad3-ae27-9d5cff515d8e}", ValueObject = true, Name = "MoveCopyOptions")]
	[SubsetCallableType]
	public class SPMoveCopyOptions
	{
		// Token: 0x17004478 RID: 17528
		// (get) Token: 0x0600DF42 RID: 57154 RVA: 0x0058116D File Offset: 0x0057F36D
		// (set) Token: 0x0600DF43 RID: 57155 RVA: 0x00581175 File Offset: 0x0057F375
		[ClientCallable]
		public bool KeepBoth { get; set; }
	}
}
