using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000480 RID: 1152
	[DebuggerStepThrough]
	[DataContract(Name = "GetServicePrincipalResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetServicePrincipalResponse : Response
	{
		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x001F6326 File Offset: 0x001F4526
		// (set) Token: 0x06003115 RID: 12565 RVA: 0x001F632E File Offset: 0x001F452E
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

		// Token: 0x04002242 RID: 8770
		private ServicePrincipal ReturnValueField;
	}
}
