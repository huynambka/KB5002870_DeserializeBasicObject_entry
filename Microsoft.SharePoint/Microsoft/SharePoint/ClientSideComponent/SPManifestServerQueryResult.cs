using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001062 RID: 4194
	[DataContract]
	public class SPManifestServerQueryResult
	{
		// Token: 0x0600A9D3 RID: 43475 RVA: 0x004479EE File Offset: 0x00445BEE
		public SPManifestServerQueryResult()
		{
			this.Status = SPClientSideQueryStatus.Success;
		}

		// Token: 0x1700338D RID: 13197
		// (get) Token: 0x0600A9D4 RID: 43476 RVA: 0x004479FD File Offset: 0x00445BFD
		// (set) Token: 0x0600A9D5 RID: 43477 RVA: 0x00447A05 File Offset: 0x00445C05
		[DataMember(Name = "Id")]
		public virtual string Id { get; set; }

		// Token: 0x1700338E RID: 13198
		// (get) Token: 0x0600A9D6 RID: 43478 RVA: 0x00447A0E File Offset: 0x00445C0E
		// (set) Token: 0x0600A9D7 RID: 43479 RVA: 0x00447A16 File Offset: 0x00445C16
		[DataMember(Name = "Manifest")]
		public virtual string Manifest { get; set; }

		// Token: 0x1700338F RID: 13199
		// (get) Token: 0x0600A9D8 RID: 43480 RVA: 0x00447A1F File Offset: 0x00445C1F
		// (set) Token: 0x0600A9D9 RID: 43481 RVA: 0x00447A27 File Offset: 0x00445C27
		public virtual SPClientSideQueryStatus Status { get; set; }

		// Token: 0x17003390 RID: 13200
		// (get) Token: 0x0600A9DA RID: 43482 RVA: 0x00447A30 File Offset: 0x00445C30
		// (set) Token: 0x0600A9DB RID: 43483 RVA: 0x00447A38 File Offset: 0x00445C38
		[DataMember(Name = "cdns")]
		internal IList<string> Cdns { get; set; }

		// Token: 0x17003391 RID: 13201
		// (get) Token: 0x0600A9DC RID: 43484 RVA: 0x00447A41 File Offset: 0x00445C41
		// (set) Token: 0x0600A9DD RID: 43485 RVA: 0x00447A49 File Offset: 0x00445C49
		[DataMember(Name = "key")]
		internal string Key { get; set; }

		// Token: 0x04006164 RID: 24932
		internal const string ManifestMethodName = "Manifest";

		// Token: 0x04006165 RID: 24933
		internal const string IdMethodName = "Id";

		// Token: 0x04006166 RID: 24934
		internal const string CdnsMethodName = "cdns";

		// Token: 0x04006167 RID: 24935
		internal const string KeyMethodName = "key";
	}
}
