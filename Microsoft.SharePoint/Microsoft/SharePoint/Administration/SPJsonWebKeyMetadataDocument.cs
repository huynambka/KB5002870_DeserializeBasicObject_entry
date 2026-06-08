using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003B1 RID: 945
	[DataContract]
	internal class SPJsonWebKeyMetadataDocument
	{
		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x001F27C7 File Offset: 0x001F09C7
		// (set) Token: 0x06002D42 RID: 11586 RVA: 0x001F27CF File Offset: 0x001F09CF
		[DataMember(Name = "keys", EmitDefaultValue = false)]
		public SPJsonWebKeyMetadata[] Keys { get; set; }
	}
}
