using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F42 RID: 3906
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class MoveItemResponse
	{
		// Token: 0x06009F26 RID: 40742 RVA: 0x0040D20F File Offset: 0x0040B40F
		public MoveItemResponse()
		{
		}

		// Token: 0x06009F27 RID: 40743 RVA: 0x0040D217 File Offset: 0x0040B417
		public MoveItemResponse(ServerVersionInfo ServerVersionInfo, MoveItemResponseType MoveItemResponse1)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.MoveItemResponse1 = MoveItemResponse1;
		}

		// Token: 0x04005B72 RID: 23410
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005B73 RID: 23411
		[MessageBodyMember(Name = "MoveItemResponse", Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public MoveItemResponseType MoveItemResponse1;
	}
}
