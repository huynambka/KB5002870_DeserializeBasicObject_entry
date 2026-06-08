using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006DE RID: 1758
	internal abstract class TaskSuccess
	{
		// Token: 0x060044BB RID: 17595
		internal abstract bool? GetSuccess();

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x060044BC RID: 17596 RVA: 0x0021DE91 File Offset: 0x0021C091
		// (set) Token: 0x060044BD RID: 17597 RVA: 0x0021DE99 File Offset: 0x0021C099
		internal SPAppInstanceErrorDetails FailureReason { get; set; }
	}
}
