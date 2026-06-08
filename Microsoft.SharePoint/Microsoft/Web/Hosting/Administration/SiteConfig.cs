using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D04 RID: 3332
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class SiteConfig
	{
		// Token: 0x17002AA4 RID: 10916
		// (get) Token: 0x06008E74 RID: 36468 RVA: 0x003E20A3 File Offset: 0x003E02A3
		// (set) Token: 0x06008E75 RID: 36469 RVA: 0x003E20AB File Offset: 0x003E02AB
		[DataMember(IsRequired = false)]
		public int? NumberOfWorkers { get; set; }

		// Token: 0x17002AA5 RID: 10917
		// (get) Token: 0x06008E76 RID: 36470 RVA: 0x003E20B4 File Offset: 0x003E02B4
		// (set) Token: 0x06008E77 RID: 36471 RVA: 0x003E20BC File Offset: 0x003E02BC
		[DataMember(IsRequired = false)]
		public string[] DefaultDocuments { get; set; }

		// Token: 0x17002AA6 RID: 10918
		// (get) Token: 0x06008E78 RID: 36472 RVA: 0x003E20C5 File Offset: 0x003E02C5
		// (set) Token: 0x06008E79 RID: 36473 RVA: 0x003E20CD File Offset: 0x003E02CD
		[DataMember(IsRequired = false)]
		public string NetFrameworkVersion { get; set; }

		// Token: 0x17002AA7 RID: 10919
		// (get) Token: 0x06008E7A RID: 36474 RVA: 0x003E20D6 File Offset: 0x003E02D6
		// (set) Token: 0x06008E7B RID: 36475 RVA: 0x003E20DE File Offset: 0x003E02DE
		[DataMember(IsRequired = false)]
		public string PhpVersion { get; set; }

		// Token: 0x17002AA8 RID: 10920
		// (get) Token: 0x06008E7C RID: 36476 RVA: 0x003E20E7 File Offset: 0x003E02E7
		// (set) Token: 0x06008E7D RID: 36477 RVA: 0x003E20EF File Offset: 0x003E02EF
		[DataMember(IsRequired = false)]
		public bool? RequestTracingEnabled { get; set; }

		// Token: 0x17002AA9 RID: 10921
		// (get) Token: 0x06008E7E RID: 36478 RVA: 0x003E20F8 File Offset: 0x003E02F8
		// (set) Token: 0x06008E7F RID: 36479 RVA: 0x003E2100 File Offset: 0x003E0300
		[DataMember(IsRequired = false)]
		public string PublishingPassword { get; set; }

		// Token: 0x17002AAA RID: 10922
		// (get) Token: 0x06008E80 RID: 36480 RVA: 0x003E2109 File Offset: 0x003E0309
		// (set) Token: 0x06008E81 RID: 36481 RVA: 0x003E2111 File Offset: 0x003E0311
		[DataMember(IsRequired = false)]
		public NameValuePropertyBag AppSettings { get; set; }

		// Token: 0x17002AAB RID: 10923
		// (get) Token: 0x06008E82 RID: 36482 RVA: 0x003E211A File Offset: 0x003E031A
		// (set) Token: 0x06008E83 RID: 36483 RVA: 0x003E2122 File Offset: 0x003E0322
		[DataMember(IsRequired = false)]
		public NameValuePropertyBag SqlConnectionStrings { get; set; }

		// Token: 0x17002AAC RID: 10924
		// (get) Token: 0x06008E84 RID: 36484 RVA: 0x003E212B File Offset: 0x003E032B
		// (set) Token: 0x06008E85 RID: 36485 RVA: 0x003E2133 File Offset: 0x003E0333
		[DataMember(IsRequired = false)]
		public NameValuePropertyBag MySqlConnectionStrings { get; set; }
	}
}
