using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004AE RID: 1198
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetUserByUpnForStrongAuthenticationResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetUserByUpnForStrongAuthenticationResponse : Response
	{
		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x0600319E RID: 12702 RVA: 0x001F67A4 File Offset: 0x001F49A4
		// (set) Token: 0x0600319F RID: 12703 RVA: 0x001F67AC File Offset: 0x001F49AC
		[DataMember]
		public User ReturnValue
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

		// Token: 0x04002270 RID: 8816
		private User ReturnValueField;
	}
}
