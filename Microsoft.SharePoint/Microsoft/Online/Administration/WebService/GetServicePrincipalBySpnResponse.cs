using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000482 RID: 1154
	[DataContract(Name = "GetServicePrincipalBySpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetServicePrincipalBySpnResponse : Response
	{
		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x0600311A RID: 12570 RVA: 0x001F6358 File Offset: 0x001F4558
		// (set) Token: 0x0600311B RID: 12571 RVA: 0x001F6360 File Offset: 0x001F4560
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

		// Token: 0x04002244 RID: 8772
		private ServicePrincipal ReturnValueField;
	}
}
