using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200106A RID: 4202
	[DataContract]
	internal class SPClientSideWebPartComponent
	{
		// Token: 0x0600AA2B RID: 43563 RVA: 0x004483F1 File Offset: 0x004465F1
		internal SPClientSideWebPartComponent()
		{
		}

		// Token: 0x170033B2 RID: 13234
		// (get) Token: 0x0600AA2C RID: 43564 RVA: 0x004483F9 File Offset: 0x004465F9
		// (set) Token: 0x0600AA2D RID: 43565 RVA: 0x00448401 File Offset: 0x00446601
		[DataMember]
		internal Guid ClientSideWebPartId { get; set; }

		// Token: 0x170033B3 RID: 13235
		// (get) Token: 0x0600AA2E RID: 43566 RVA: 0x0044840A File Offset: 0x0044660A
		// (set) Token: 0x0600AA2F RID: 43567 RVA: 0x00448412 File Offset: 0x00446612
		[DataMember]
		internal string Data { get; set; }

		// Token: 0x170033B4 RID: 13236
		// (get) Token: 0x0600AA30 RID: 43568 RVA: 0x0044841B File Offset: 0x0044661B
		// (set) Token: 0x0600AA31 RID: 43569 RVA: 0x00448423 File Offset: 0x00446623
		[DataMember]
		internal string FlightName { get; set; }
	}
}
