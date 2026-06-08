using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200055C RID: 1372
	[DataContract(Name = "InvalidUserLicenseException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[KnownType(typeof(InvalidSubscriptionStatusException))]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[KnownType(typeof(LicenseQuotaExceededException))]
	internal class InvalidUserLicenseException : InvalidParameterException
	{
		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06003358 RID: 13144 RVA: 0x001F75FA File Offset: 0x001F57FA
		// (set) Token: 0x06003359 RID: 13145 RVA: 0x001F7602 File Offset: 0x001F5802
		[DataMember]
		public string Account
		{
			get
			{
				return this.AccountField;
			}
			set
			{
				this.AccountField = value;
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x0600335A RID: 13146 RVA: 0x001F760B File Offset: 0x001F580B
		// (set) Token: 0x0600335B RID: 13147 RVA: 0x001F7613 File Offset: 0x001F5813
		[DataMember]
		public string Sku
		{
			get
			{
				return this.SkuField;
			}
			set
			{
				this.SkuField = value;
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x001F761C File Offset: 0x001F581C
		// (set) Token: 0x0600335D RID: 13149 RVA: 0x001F7624 File Offset: 0x001F5824
		[DataMember]
		public Guid? SubscriptionId
		{
			get
			{
				return this.SubscriptionIdField;
			}
			set
			{
				this.SubscriptionIdField = value;
			}
		}

		// Token: 0x040022F6 RID: 8950
		private string AccountField;

		// Token: 0x040022F7 RID: 8951
		private string SkuField;

		// Token: 0x040022F8 RID: 8952
		private Guid? SubscriptionIdField;
	}
}
