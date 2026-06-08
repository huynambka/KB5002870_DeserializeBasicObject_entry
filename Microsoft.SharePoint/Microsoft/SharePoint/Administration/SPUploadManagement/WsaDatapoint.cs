using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C7 RID: 711
	[DataContract]
	internal class WsaDatapoint
	{
		// Token: 0x06002350 RID: 9040 RVA: 0x001E844D File Offset: 0x001E664D
		internal WsaDatapoint(uint id, uint value)
		{
			this.Id = id;
			this.Val = value;
			this.Tic = Ticks.GetTicks32();
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002351 RID: 9041 RVA: 0x001E846E File Offset: 0x001E666E
		// (set) Token: 0x06002352 RID: 9042 RVA: 0x001E8476 File Offset: 0x001E6676
		[DataMember(IsRequired = true)]
		internal uint Id { get; set; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x001E847F File Offset: 0x001E667F
		// (set) Token: 0x06002354 RID: 9044 RVA: 0x001E8487 File Offset: 0x001E6687
		[DataMember(IsRequired = true)]
		internal uint Val { get; set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x001E8490 File Offset: 0x001E6690
		// (set) Token: 0x06002356 RID: 9046 RVA: 0x001E8498 File Offset: 0x001E6698
		[DataMember(IsRequired = true)]
		internal uint Tic { get; set; }
	}
}
