using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000562 RID: 1378
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "TenantNotPartnerTypeException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class TenantNotPartnerTypeException : InvalidParameterException
	{
		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06003374 RID: 13172 RVA: 0x001F76E5 File Offset: 0x001F58E5
		// (set) Token: 0x06003375 RID: 13173 RVA: 0x001F76ED File Offset: 0x001F58ED
		[DataMember]
		public string PartnerId
		{
			get
			{
				return this.PartnerIdField;
			}
			set
			{
				this.PartnerIdField = value;
			}
		}

		// Token: 0x04002301 RID: 8961
		private string PartnerIdField;
	}
}
