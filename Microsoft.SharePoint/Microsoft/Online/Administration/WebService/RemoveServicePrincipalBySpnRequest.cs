using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003CF RID: 975
	[DebuggerStepThrough]
	[DataContract(Name = "RemoveServicePrincipalBySpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveServicePrincipalBySpnRequest : Request
	{
		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06002E03 RID: 11779 RVA: 0x001F496E File Offset: 0x001F2B6E
		// (set) Token: 0x06002E04 RID: 11780 RVA: 0x001F4976 File Offset: 0x001F2B76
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

		// Token: 0x04002112 RID: 8466
		private string ServicePrincipalNameField;
	}
}
