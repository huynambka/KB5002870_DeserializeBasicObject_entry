using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004AD RID: 1197
	[DebuggerStepThrough]
	[DataContract(Name = "GetUserByUpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserByUpnResponse : Response
	{
		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x0600319B RID: 12699 RVA: 0x001F678B File Offset: 0x001F498B
		// (set) Token: 0x0600319C RID: 12700 RVA: 0x001F6793 File Offset: 0x001F4993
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

		// Token: 0x0400226F RID: 8815
		private User ReturnValueField;
	}
}
