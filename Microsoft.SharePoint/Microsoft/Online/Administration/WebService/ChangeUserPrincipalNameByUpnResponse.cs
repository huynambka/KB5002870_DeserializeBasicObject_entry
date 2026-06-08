using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A9 RID: 1193
	[DataContract(Name = "ChangeUserPrincipalNameByUpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ChangeUserPrincipalNameByUpnResponse : Response
	{
		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x0600318F RID: 12687 RVA: 0x001F6727 File Offset: 0x001F4927
		// (set) Token: 0x06003190 RID: 12688 RVA: 0x001F672F File Offset: 0x001F492F
		[DataMember]
		public string ReturnValue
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

		// Token: 0x0400226B RID: 8811
		private string ReturnValueField;
	}
}
