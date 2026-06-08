using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000563 RID: 1379
	[DebuggerStepThrough]
	[DataContract(Name = "ServiceIsNotOfferedException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ServiceIsNotOfferedException : InvalidParameterException
	{
		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003377 RID: 13175 RVA: 0x001F76FE File Offset: 0x001F58FE
		// (set) Token: 0x06003378 RID: 13176 RVA: 0x001F7706 File Offset: 0x001F5906
		[DataMember]
		public Guid PartnerId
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

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003379 RID: 13177 RVA: 0x001F770F File Offset: 0x001F590F
		// (set) Token: 0x0600337A RID: 13178 RVA: 0x001F7717 File Offset: 0x001F5917
		[DataMember]
		public AuthorizedService Service
		{
			get
			{
				return this.ServiceField;
			}
			set
			{
				this.ServiceField = value;
			}
		}

		// Token: 0x04002302 RID: 8962
		private Guid PartnerIdField;

		// Token: 0x04002303 RID: 8963
		private AuthorizedService ServiceField;
	}
}
