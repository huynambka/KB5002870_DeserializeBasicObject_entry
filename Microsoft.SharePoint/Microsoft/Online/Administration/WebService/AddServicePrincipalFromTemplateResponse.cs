using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200047F RID: 1151
	[DataContract(Name = "AddServicePrincipalFromTemplateResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddServicePrincipalFromTemplateResponse : Response
	{
		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x001F630D File Offset: 0x001F450D
		// (set) Token: 0x06003112 RID: 12562 RVA: 0x001F6315 File Offset: 0x001F4515
		[DataMember]
		public ServicePrincipal ReturnValue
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

		// Token: 0x04002241 RID: 8769
		private ServicePrincipal ReturnValueField;
	}
}
