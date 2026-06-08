using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200105D RID: 4189
	[DataContract]
	internal class SPClientSideComponentModulePath
	{
		// Token: 0x17003380 RID: 13184
		// (get) Token: 0x0600A9B7 RID: 43447 RVA: 0x004477B0 File Offset: 0x004459B0
		// (set) Token: 0x0600A9B8 RID: 43448 RVA: 0x004477B8 File Offset: 0x004459B8
		[DataMember(Name = "default")]
		public string Default { get; set; }

		// Token: 0x17003381 RID: 13185
		// (get) Token: 0x0600A9B9 RID: 43449 RVA: 0x004477C1 File Offset: 0x004459C1
		// (set) Token: 0x0600A9BA RID: 43450 RVA: 0x004477C9 File Offset: 0x004459C9
		[DataMember(Name = "debug")]
		public string Debug { get; set; }
	}
}
