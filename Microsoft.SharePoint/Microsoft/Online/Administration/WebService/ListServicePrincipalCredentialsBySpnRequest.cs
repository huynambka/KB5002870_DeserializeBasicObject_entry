using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003DB RID: 987
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListServicePrincipalCredentialsBySpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListServicePrincipalCredentialsBySpnRequest : Request
	{
		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06002E39 RID: 11833 RVA: 0x001F4B33 File Offset: 0x001F2D33
		// (set) Token: 0x06002E3A RID: 11834 RVA: 0x001F4B3B File Offset: 0x001F2D3B
		[DataMember]
		public bool? ReturnKeyValues
		{
			get
			{
				return this.ReturnKeyValuesField;
			}
			set
			{
				this.ReturnKeyValuesField = value;
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x001F4B44 File Offset: 0x001F2D44
		// (set) Token: 0x06002E3C RID: 11836 RVA: 0x001F4B4C File Offset: 0x001F2D4C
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

		// Token: 0x04002127 RID: 8487
		private bool? ReturnKeyValuesField;

		// Token: 0x04002128 RID: 8488
		private string ServicePrincipalNameField;
	}
}
