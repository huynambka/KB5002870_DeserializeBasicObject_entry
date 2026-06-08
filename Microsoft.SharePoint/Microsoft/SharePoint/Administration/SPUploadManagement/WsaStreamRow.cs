using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C9 RID: 713
	[DataContract]
	internal class WsaStreamRow
	{
		// Token: 0x0600235E RID: 9054 RVA: 0x001E84F8 File Offset: 0x001E66F8
		internal WsaStreamRow(params object[] values)
		{
			this.Tic = Ticks.GetTicks32();
			this.Vals = new object[values.Length];
			for (int i = 0; i < values.Length; i++)
			{
				this.Vals[i] = values[i];
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x001E853D File Offset: 0x001E673D
		// (set) Token: 0x06002360 RID: 9056 RVA: 0x001E8545 File Offset: 0x001E6745
		[DataMember(IsRequired = true)]
		internal uint Tic { get; set; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x001E854E File Offset: 0x001E674E
		// (set) Token: 0x06002362 RID: 9058 RVA: 0x001E8556 File Offset: 0x001E6756
		[DataMember(IsRequired = true)]
		internal object[] Vals { get; set; }
	}
}
