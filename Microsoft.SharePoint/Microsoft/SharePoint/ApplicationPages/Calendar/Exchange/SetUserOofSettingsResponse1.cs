using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F59 RID: 3929
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class SetUserOofSettingsResponse1
	{
		// Token: 0x06009F52 RID: 40786 RVA: 0x0040D554 File Offset: 0x0040B754
		public SetUserOofSettingsResponse1()
		{
		}

		// Token: 0x06009F53 RID: 40787 RVA: 0x0040D55C File Offset: 0x0040B75C
		public SetUserOofSettingsResponse1(ServerVersionInfo ServerVersionInfo, SetUserOofSettingsResponse SetUserOofSettingsResponse)
		{
			this.ServerVersionInfo = ServerVersionInfo;
			this.SetUserOofSettingsResponse = SetUserOofSettingsResponse;
		}

		// Token: 0x04005BB8 RID: 23480
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ServerVersionInfo ServerVersionInfo;

		// Token: 0x04005BB9 RID: 23481
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public SetUserOofSettingsResponse SetUserOofSettingsResponse;
	}
}
