using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000487 RID: 1159
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListServicePrincipalCredentialsBySpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListServicePrincipalCredentialsBySpnResponse : Response
	{
		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x001F63D5 File Offset: 0x001F45D5
		// (set) Token: 0x0600312A RID: 12586 RVA: 0x001F63DD File Offset: 0x001F45DD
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

		// Token: 0x04002249 RID: 8777
		private ServicePrincipalCredential[] ReturnValueField;
	}
}
