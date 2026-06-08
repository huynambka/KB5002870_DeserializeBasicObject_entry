using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000630 RID: 1584
	[DataContract(Namespace = "http://pinpoint.microsoft.com/ns/2011/05/ApplicationIdentityData/Service", Name = "ApplicationIdentityData")]
	internal class SPMarketplaceApplicationIdentityData
	{
		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06003EEA RID: 16106 RVA: 0x001FFAD7 File Offset: 0x001FDCD7
		// (set) Token: 0x06003EEB RID: 16107 RVA: 0x001FFADF File Offset: 0x001FDCDF
		[DataMember]
		public string AccountId { get; set; }

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x001FFAE8 File Offset: 0x001FDCE8
		// (set) Token: 0x06003EED RID: 16109 RVA: 0x001FFAF0 File Offset: 0x001FDCF0
		[DataMember]
		public string ApplicationClientId { get; set; }

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06003EEE RID: 16110 RVA: 0x001FFAF9 File Offset: 0x001FDCF9
		// (set) Token: 0x06003EEF RID: 16111 RVA: 0x001FFB01 File Offset: 0x001FDD01
		[DataMember]
		public string ApplicationIdentityId { get; set; }

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x001FFB0A File Offset: 0x001FDD0A
		// (set) Token: 0x06003EF1 RID: 16113 RVA: 0x001FFB12 File Offset: 0x001FDD12
		[DataMember]
		public string DisplayName { get; set; }

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x001FFB1B File Offset: 0x001FDD1B
		// (set) Token: 0x06003EF3 RID: 16115 RVA: 0x001FFB23 File Offset: 0x001FDD23
		[DataMember]
		public string Domain { get; set; }

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06003EF4 RID: 16116 RVA: 0x001FFB2C File Offset: 0x001FDD2C
		// (set) Token: 0x06003EF5 RID: 16117 RVA: 0x001FFB34 File Offset: 0x001FDD34
		[DataMember]
		public string RedirectUri { get; set; }
	}
}
