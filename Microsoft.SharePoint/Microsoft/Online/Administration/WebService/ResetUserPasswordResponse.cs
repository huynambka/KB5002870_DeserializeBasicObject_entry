using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004AA RID: 1194
	[DataContract(Name = "ResetUserPasswordResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ResetUserPasswordResponse : Response
	{
		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06003192 RID: 12690 RVA: 0x001F6740 File Offset: 0x001F4940
		// (set) Token: 0x06003193 RID: 12691 RVA: 0x001F6748 File Offset: 0x001F4948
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

		// Token: 0x0400226C RID: 8812
		private string ReturnValueField;
	}
}
