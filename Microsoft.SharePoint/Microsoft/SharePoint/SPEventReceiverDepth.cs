using System;
using System.Runtime.Remoting.Messaging;

namespace Microsoft.SharePoint
{
	// Token: 0x02001382 RID: 4994
	[Serializable]
	internal class SPEventReceiverDepth : ILogicalThreadAffinative
	{
		// Token: 0x17003C7D RID: 15485
		// (get) Token: 0x0600C7EE RID: 51182 RVA: 0x00504794 File Offset: 0x00502994
		// (set) Token: 0x0600C7EF RID: 51183 RVA: 0x0050479C File Offset: 0x0050299C
		internal int Depth { get; set; }
	}
}
