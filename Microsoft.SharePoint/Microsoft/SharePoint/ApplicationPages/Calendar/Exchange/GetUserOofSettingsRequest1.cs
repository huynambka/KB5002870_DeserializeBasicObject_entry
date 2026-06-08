using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F56 RID: 3926
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	internal class GetUserOofSettingsRequest1
	{
		// Token: 0x06009F4C RID: 40780 RVA: 0x0040D508 File Offset: 0x0040B708
		public GetUserOofSettingsRequest1()
		{
		}

		// Token: 0x06009F4D RID: 40781 RVA: 0x0040D510 File Offset: 0x0040B710
		public GetUserOofSettingsRequest1(GetUserOofSettingsRequest GetUserOofSettingsRequest)
		{
			this.GetUserOofSettingsRequest = GetUserOofSettingsRequest;
		}

		// Token: 0x04005BB4 RID: 23476
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetUserOofSettingsRequest GetUserOofSettingsRequest;
	}
}
