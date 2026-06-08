using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002037 RID: 8247
	internal class MessageType
	{
		// Token: 0x060144DC RID: 83164 RVA: 0x007DBAD0 File Offset: 0x007D9CD0
		internal MessageType(SandboxMessageType aType, bool aIsStart, bool aIsCallFailed)
		{
			this.type = aType;
			this.isStart = aIsStart;
			this.isCallFailed = aIsCallFailed;
		}

		// Token: 0x0400D4AC RID: 54444
		internal SandboxMessageType type;

		// Token: 0x0400D4AD RID: 54445
		internal bool isStart;

		// Token: 0x0400D4AE RID: 54446
		internal bool isCallFailed;
	}
}
