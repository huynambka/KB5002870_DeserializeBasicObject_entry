using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000486 RID: 1158
	[DataContract(Name = "ListServicePrincipalCredentialsByAppPrincipalIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListServicePrincipalCredentialsByAppPrincipalIdResponse : Response
	{
		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06003126 RID: 12582 RVA: 0x001F63BC File Offset: 0x001F45BC
		// (set) Token: 0x06003127 RID: 12583 RVA: 0x001F63C4 File Offset: 0x001F45C4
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

		// Token: 0x04002248 RID: 8776
		private ServicePrincipalCredential[] ReturnValueField;
	}
}
