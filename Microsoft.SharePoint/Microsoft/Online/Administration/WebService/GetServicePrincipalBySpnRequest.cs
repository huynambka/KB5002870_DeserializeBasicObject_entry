using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D2 RID: 978
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetServicePrincipalBySpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetServicePrincipalBySpnRequest : Request
	{
		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x001F49B9 File Offset: 0x001F2BB9
		// (set) Token: 0x06002E0D RID: 11789 RVA: 0x001F49C1 File Offset: 0x001F2BC1
		[DataMember]
		public string ServicePrincipalName
		{
			get
			{
				return this.ServicePrincipalNameField;
			}
			set
			{
				this.ServicePrincipalNameField = value;
			}
		}

		// Token: 0x04002115 RID: 8469
		private string ServicePrincipalNameField;
	}
}
