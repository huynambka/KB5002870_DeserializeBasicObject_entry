using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004AB RID: 1195
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ResetUserPasswordByUpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ResetUserPasswordByUpnResponse : Response
	{
		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06003195 RID: 12693 RVA: 0x001F6759 File Offset: 0x001F4959
		// (set) Token: 0x06003196 RID: 12694 RVA: 0x001F6761 File Offset: 0x001F4961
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

		// Token: 0x0400226D RID: 8813
		private string ReturnValueField;
	}
}
