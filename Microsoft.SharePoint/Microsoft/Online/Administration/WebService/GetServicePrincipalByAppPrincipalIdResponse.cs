using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000481 RID: 1153
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetServicePrincipalByAppPrincipalIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetServicePrincipalByAppPrincipalIdResponse : Response
	{
		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x001F633F File Offset: 0x001F453F
		// (set) Token: 0x06003118 RID: 12568 RVA: 0x001F6347 File Offset: 0x001F4547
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

		// Token: 0x04002243 RID: 8771
		private ServicePrincipal ReturnValueField;
	}
}
