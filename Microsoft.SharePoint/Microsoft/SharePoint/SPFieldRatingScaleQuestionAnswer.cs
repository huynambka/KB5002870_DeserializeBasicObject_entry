using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001421 RID: 5153
	[ClientCallableType(Name = "FieldRatingScaleQuestionAnswer", ServerTypeId = "9b88fe8e-47cd-4ddc-9d66-0d12d70dde28", ValueObject = true)]
	internal class SPFieldRatingScaleQuestionAnswer
	{
		// Token: 0x17003EBD RID: 16061
		// (get) Token: 0x0600CEE2 RID: 52962 RVA: 0x00529AEE File Offset: 0x00527CEE
		// (set) Token: 0x0600CEE3 RID: 52963 RVA: 0x00529AF6 File Offset: 0x00527CF6
		[ClientCallable]
		public string Question { get; set; }

		// Token: 0x17003EBE RID: 16062
		// (get) Token: 0x0600CEE4 RID: 52964 RVA: 0x00529AFF File Offset: 0x00527CFF
		// (set) Token: 0x0600CEE5 RID: 52965 RVA: 0x00529B07 File Offset: 0x00527D07
		[ClientCallable]
		public int Answer { get; set; }
	}
}
