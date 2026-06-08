using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001725 RID: 5925
	[ClientCallableType(Name = "WebRequestInfo", ServerTypeId = "{71aa825d-bc12-422d-a177-d2e63fe68cd9}", ValueObject = true)]
	internal class SPWebRequestInfo
	{
		// Token: 0x17004B96 RID: 19350
		// (get) Token: 0x0600F50D RID: 62733 RVA: 0x005FC4D8 File Offset: 0x005FA6D8
		// (set) Token: 0x0600F50E RID: 62734 RVA: 0x005FC4E0 File Offset: 0x005FA6E0
		[ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallable]
		public string Url { get; set; }

		// Token: 0x17004B97 RID: 19351
		// (get) Token: 0x0600F50F RID: 62735 RVA: 0x005FC4E9 File Offset: 0x005FA6E9
		// (set) Token: 0x0600F510 RID: 62736 RVA: 0x005FC4F1 File Offset: 0x005FA6F1
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string Method { get; set; }

		// Token: 0x17004B98 RID: 19352
		// (get) Token: 0x0600F511 RID: 62737 RVA: 0x005FC4FA File Offset: 0x005FA6FA
		// (set) Token: 0x0600F512 RID: 62738 RVA: 0x005FC502 File Offset: 0x005FA702
		[ClientCallable]
		public Dictionary<string, string> Headers { get; internal set; }

		// Token: 0x17004B99 RID: 19353
		// (get) Token: 0x0600F513 RID: 62739 RVA: 0x005FC50B File Offset: 0x005FA70B
		// (set) Token: 0x0600F514 RID: 62740 RVA: 0x005FC513 File Offset: 0x005FA713
		[ClientCallable]
		public string Body { get; set; }
	}
}
