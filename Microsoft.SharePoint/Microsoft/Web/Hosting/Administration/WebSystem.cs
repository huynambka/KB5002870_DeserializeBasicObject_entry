using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D11 RID: 3345
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class WebSystem
	{
		// Token: 0x17002AC5 RID: 10949
		// (get) Token: 0x06008EC8 RID: 36552 RVA: 0x003E2369 File Offset: 0x003E0569
		// (set) Token: 0x06008EC9 RID: 36553 RVA: 0x003E2371 File Offset: 0x003E0571
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002AC6 RID: 10950
		// (get) Token: 0x06008ECA RID: 36554 RVA: 0x003E237A File Offset: 0x003E057A
		// (set) Token: 0x06008ECB RID: 36555 RVA: 0x003E2382 File Offset: 0x003E0582
		[DataMember]
		public string Username { get; set; }

		// Token: 0x17002AC7 RID: 10951
		// (get) Token: 0x06008ECC RID: 36556 RVA: 0x003E238B File Offset: 0x003E058B
		// (set) Token: 0x06008ECD RID: 36557 RVA: 0x003E2393 File Offset: 0x003E0593
		[DataMember]
		public string Password { get; set; }

		// Token: 0x17002AC8 RID: 10952
		// (get) Token: 0x06008ECE RID: 36558 RVA: 0x003E239C File Offset: 0x003E059C
		// (set) Token: 0x06008ECF RID: 36559 RVA: 0x003E23A4 File Offset: 0x003E05A4
		[DataMember]
		public string FileShare { get; set; }

		// Token: 0x17002AC9 RID: 10953
		// (get) Token: 0x06008ED0 RID: 36560 RVA: 0x003E23AD File Offset: 0x003E05AD
		// (set) Token: 0x06008ED1 RID: 36561 RVA: 0x003E23B5 File Offset: 0x003E05B5
		[DataMember]
		public string PublishingDns { get; set; }

		// Token: 0x17002ACA RID: 10954
		// (get) Token: 0x06008ED2 RID: 36562 RVA: 0x003E23BE File Offset: 0x003E05BE
		// (set) Token: 0x06008ED3 RID: 36563 RVA: 0x003E23C6 File Offset: 0x003E05C6
		[DataMember]
		public string FtpDns { get; set; }

		// Token: 0x17002ACB RID: 10955
		// (get) Token: 0x06008ED4 RID: 36564 RVA: 0x003E23CF File Offset: 0x003E05CF
		// (set) Token: 0x06008ED5 RID: 36565 RVA: 0x003E23D7 File Offset: 0x003E05D7
		[DataMember]
		public string ParkingPage { get; set; }

		// Token: 0x17002ACC RID: 10956
		// (get) Token: 0x06008ED6 RID: 36566 RVA: 0x003E23E0 File Offset: 0x003E05E0
		// (set) Token: 0x06008ED7 RID: 36567 RVA: 0x003E23E8 File Offset: 0x003E05E8
		[DataMember]
		public string ParkingPageContent { get; set; }

		// Token: 0x17002ACD RID: 10957
		// (get) Token: 0x06008ED8 RID: 36568 RVA: 0x003E23F1 File Offset: 0x003E05F1
		// (set) Token: 0x06008ED9 RID: 36569 RVA: 0x003E23F9 File Offset: 0x003E05F9
		[DataMember]
		public string StorageDomain { get; set; }
	}
}
