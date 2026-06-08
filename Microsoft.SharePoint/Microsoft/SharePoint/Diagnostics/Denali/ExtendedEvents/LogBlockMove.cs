using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200299A RID: 10650
	internal sealed class LogBlockMove : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EDE RID: 32478
		// (get) Token: 0x06019929 RID: 104745 RVA: 0x009391F9 File Offset: 0x009373F9
		// (set) Token: 0x0601992A RID: 104746 RVA: 0x00939201 File Offset: 0x00937401
		public uint DatabaseId { get; set; }

		// Token: 0x17007EDF RID: 32479
		// (get) Token: 0x0601992B RID: 104747 RVA: 0x0093920A File Offset: 0x0093740A
		// (set) Token: 0x0601992C RID: 104748 RVA: 0x00939212 File Offset: 0x00937412
		public ulong LogBlockId { get; set; }

		// Token: 0x17007EE0 RID: 32480
		// (get) Token: 0x0601992D RID: 104749 RVA: 0x0093921B File Offset: 0x0093741B
		// (set) Token: 0x0601992E RID: 104750 RVA: 0x00939223 File Offset: 0x00937423
		public ushort OldWeight { get; set; }

		// Token: 0x17007EE1 RID: 32481
		// (get) Token: 0x0601992F RID: 104751 RVA: 0x0093922C File Offset: 0x0093742C
		// (set) Token: 0x06019930 RID: 104752 RVA: 0x00939234 File Offset: 0x00937434
		public ushort NewWeight { get; set; }

		// Token: 0x17007EE2 RID: 32482
		// (get) Token: 0x06019931 RID: 104753 RVA: 0x0093923D File Offset: 0x0093743D
		// (set) Token: 0x06019932 RID: 104754 RVA: 0x00939245 File Offset: 0x00937445
		public byte NewPosition { get; set; }

		// Token: 0x17007EE3 RID: 32483
		// (get) Token: 0x06019933 RID: 104755 RVA: 0x0093924E File Offset: 0x0093744E
		public override string EventName
		{
			get
			{
				return "sqlserver.log_block_move";
			}
		}

		// Token: 0x06019934 RID: 104756 RVA: 0x00939258 File Offset: 0x00937458
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.OldWeight = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.NewWeight = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.NewPosition = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
