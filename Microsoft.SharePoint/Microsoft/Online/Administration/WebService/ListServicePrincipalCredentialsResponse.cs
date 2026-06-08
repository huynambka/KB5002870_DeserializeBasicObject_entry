using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000485 RID: 1157
	[DataContract(Name = "ListServicePrincipalCredentialsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class ListServicePrincipalCredentialsResponse : Response
	{
		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06003123 RID: 12579 RVA: 0x001F63A3 File Offset: 0x001F45A3
		// (set) Token: 0x06003124 RID: 12580 RVA: 0x001F63AB File Offset: 0x001F45AB
		[DataMember]
		public ServicePrincipalCredential[] ReturnValue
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

		// Token: 0x04002247 RID: 8775
		private ServicePrincipalCredential[] ReturnValueField;
	}
}
