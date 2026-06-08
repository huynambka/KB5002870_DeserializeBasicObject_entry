using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011B6 RID: 4534
	[ClientCallableType(ServerTypeId = "{3314041B-E208-4492-A0E9-A275FA3F6204}", ValueObject = true)]
	[DataContract]
	[SubsetCallableType]
	[Serializable]
	public class IngestionTaskKey
	{
		// Token: 0x170036BA RID: 14010
		// (get) Token: 0x0600B58B RID: 46475 RVA: 0x0048F8EC File Offset: 0x0048DAEC
		// (set) Token: 0x0600B58C RID: 46476 RVA: 0x0048F8F4 File Offset: 0x0048DAF4
		[ClientCallable]
		[DataMember]
		public string IngestionTableAccountName { get; set; }

		// Token: 0x170036BB RID: 14011
		// (get) Token: 0x0600B58D RID: 46477 RVA: 0x0048F8FD File Offset: 0x0048DAFD
		// (set) Token: 0x0600B58E RID: 46478 RVA: 0x0048F905 File Offset: 0x0048DB05
		[DataMember]
		[ClientCallable]
		public string IngestionTableAccountKey { get; set; }

		// Token: 0x170036BC RID: 14012
		// (get) Token: 0x0600B58F RID: 46479 RVA: 0x0048F90E File Offset: 0x0048DB0E
		// (set) Token: 0x0600B590 RID: 46480 RVA: 0x0048F916 File Offset: 0x0048DB16
		[DataMember]
		[ClientCallable]
		public string JobId { get; set; }

		// Token: 0x170036BD RID: 14013
		// (get) Token: 0x0600B591 RID: 46481 RVA: 0x0048F91F File Offset: 0x0048DB1F
		// (set) Token: 0x0600B592 RID: 46482 RVA: 0x0048F927 File Offset: 0x0048DB27
		[ClientCallable]
		[DataMember]
		public string TaskId { get; set; }

		// Token: 0x170036BE RID: 14014
		// (get) Token: 0x0600B593 RID: 46483 RVA: 0x0048F930 File Offset: 0x0048DB30
		// (set) Token: 0x0600B594 RID: 46484 RVA: 0x0048F938 File Offset: 0x0048DB38
		[ClientCallable]
		[DataMember]
		public string TenantName { get; set; }
	}
}
