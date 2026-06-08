using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F58 RID: 3928
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class SetUserOofSettingsRequest1
	{
		// Token: 0x06009F50 RID: 40784 RVA: 0x0040D53D File Offset: 0x0040B73D
		public SetUserOofSettingsRequest1()
		{
		}

		// Token: 0x06009F51 RID: 40785 RVA: 0x0040D545 File Offset: 0x0040B745
		public SetUserOofSettingsRequest1(SetUserOofSettingsRequest SetUserOofSettingsRequest)
		{
			this.SetUserOofSettingsRequest = SetUserOofSettingsRequest;
		}

		// Token: 0x04005BB7 RID: 23479
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public SetUserOofSettingsRequest SetUserOofSettingsRequest;
	}
}
