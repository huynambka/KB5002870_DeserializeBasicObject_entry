using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200047A RID: 1146
	[DataContract(Name = "UpdateUserCredentialsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UpdateUserCredentialsResponse : Response
	{
		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x001F6290 File Offset: 0x001F4490
		// (set) Token: 0x06003103 RID: 12547 RVA: 0x001F6298 File Offset: 0x001F4498
		[DataMember]
		public bool ReturnValue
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

		// Token: 0x0400223C RID: 8764
		private bool ReturnValueField;
	}
}
