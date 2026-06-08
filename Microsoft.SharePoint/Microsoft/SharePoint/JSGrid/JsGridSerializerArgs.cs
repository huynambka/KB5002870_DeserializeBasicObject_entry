using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C39 RID: 7225
	[DataContract]
	internal class JsGridSerializerArgs
	{
		// Token: 0x17005752 RID: 22354
		// (get) Token: 0x06011E50 RID: 73296 RVA: 0x006E5CEB File Offset: 0x006E3EEB
		// (set) Token: 0x06011E51 RID: 73297 RVA: 0x006E5CF3 File Offset: 0x006E3EF3
		[DataMember]
		public string[] PagingInfo { get; set; }

		// Token: 0x17005753 RID: 22355
		// (get) Token: 0x06011E52 RID: 73298 RVA: 0x006E5CFC File Offset: 0x006E3EFC
		// (set) Token: 0x06011E53 RID: 73299 RVA: 0x006E5D04 File Offset: 0x006E3F04
		[DataMember]
		public int RequestType { get; set; }
	}
}
