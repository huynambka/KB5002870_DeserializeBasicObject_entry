using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F57 RID: 3927
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class GetUserOofSettingsResponse1
	{
		// Token: 0x06009F4E RID: 40782 RVA: 0x0040D51F File Offset: 0x0040B71F
		public GetUserOofSettingsResponse1()
		{
		}

		// Token: 0x06009F4F RID: 40783 RVA: 0x0040D527 File Offset: 0x0040B727
		public GetUserOofSettingsResponse1(ServerVersionInfo ServerVersionInfo, GetUserOofSettingsResponse GetUserOofSettingsResponse)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.GetUserOofSettingsResponse = GetUserOofSettingsResponse;
		}

		// Token: 0x04005BB5 RID: 23477
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005BB6 RID: 23478
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetUserOofSettingsResponse GetUserOofSettingsResponse;
	}
}
