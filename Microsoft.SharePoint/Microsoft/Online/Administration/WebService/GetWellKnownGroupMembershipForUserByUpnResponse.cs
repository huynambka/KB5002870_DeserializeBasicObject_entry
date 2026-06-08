using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C4 RID: 1220
	[DataContract(Name = "GetWellKnownGroupMembershipForUserByUpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetWellKnownGroupMembershipForUserByUpnResponse : Response
	{
		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x001F69CA File Offset: 0x001F4BCA
		// (set) Token: 0x060031E1 RID: 12769 RVA: 0x001F69D2 File Offset: 0x001F4BD2
		[DataMember]
		public string[] ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x04002286 RID: 8838
		private string[] ReturnValueField;
	}
}
