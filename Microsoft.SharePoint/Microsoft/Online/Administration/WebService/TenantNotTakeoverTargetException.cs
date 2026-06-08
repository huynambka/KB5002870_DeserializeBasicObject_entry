using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000564 RID: 1380
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "TenantNotTakeoverTargetException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class TenantNotTakeoverTargetException : InvalidParameterException
	{
		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x0600337C RID: 13180 RVA: 0x001F7728 File Offset: 0x001F5928
		// (set) Token: 0x0600337D RID: 13181 RVA: 0x001F7730 File Offset: 0x001F5930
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

		// Token: 0x04002304 RID: 8964
		private string PartnerIdField;
	}
}
