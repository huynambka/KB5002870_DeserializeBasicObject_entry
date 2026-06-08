using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038AB RID: 14507
	[DataContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
	internal class AppMngMapEntryData
	{
		// Token: 0x1700A8E1 RID: 43233
		// (get) Token: 0x060219DD RID: 137693 RVA: 0x00BBB2A0 File Offset: 0x00BB94A0
		// (set) Token: 0x060219DE RID: 137694 RVA: 0x00BBB2A8 File Offset: 0x00BB94A8
		[DataMember]
		public byte[] CompositeKeyStart { get; set; }

		// Token: 0x1700A8E2 RID: 43234
		// (get) Token: 0x060219DF RID: 137695 RVA: 0x00BBB2B1 File Offset: 0x00BB94B1
		// (set) Token: 0x060219E0 RID: 137696 RVA: 0x00BBB2B9 File Offset: 0x00BB94B9
		[DataMember]
		public byte[] CompositeKeyEnd { get; set; }

		// Token: 0x1700A8E3 RID: 43235
		// (get) Token: 0x060219E1 RID: 137697 RVA: 0x00BBB2C2 File Offset: 0x00BB94C2
		// (set) Token: 0x060219E2 RID: 137698 RVA: 0x00BBB2CA File Offset: 0x00BB94CA
		[DataMember]
		public string ConnectionString { get; set; }

		// Token: 0x1700A8E4 RID: 43236
		// (get) Token: 0x060219E3 RID: 137699 RVA: 0x00BBB2D3 File Offset: 0x00BB94D3
		// (set) Token: 0x060219E4 RID: 137700 RVA: 0x00BBB2DB File Offset: 0x00BB94DB
		[DataMember]
		public bool IsSqlAzure { get; set; }
	}
}
