using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200298A RID: 10634
	internal sealed class LatchSuspendEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x17007DF6 RID: 32246
		// (get) Token: 0x06019749 RID: 104265 RVA: 0x00937009 File Offset: 0x00935209
		// (set) Token: 0x0601974A RID: 104266 RVA: 0x00937011 File Offset: 0x00935211
		public string Address { get; set; }

		// Token: 0x17007DF7 RID: 32247
		// (get) Token: 0x0601974B RID: 104267 RVA: 0x0093701A File Offset: 0x0093521A
		// (set) Token: 0x0601974C RID: 104268 RVA: 0x00937022 File Offset: 0x00935222
		public SqlserverLatchMode Mode { get; set; }

		// Token: 0x17007DF8 RID: 32248
		// (get) Token: 0x0601974D RID: 104269 RVA: 0x0093702B File Offset: 0x0093522B
		// (set) Token: 0x0601974E RID: 104270 RVA: 0x00937033 File Offset: 0x00935233
		public SqlserverLatchClass Class { get; set; }

		// Token: 0x17007DF9 RID: 32249
		// (get) Token: 0x0601974F RID: 104271 RVA: 0x0093703C File Offset: 0x0093523C
		// (set) Token: 0x06019750 RID: 104272 RVA: 0x00937044 File Offset: 0x00935244
		public uint KeepCount { get; set; }

		// Token: 0x17007DFA RID: 32250
		// (get) Token: 0x06019751 RID: 104273 RVA: 0x0093704D File Offset: 0x0093524D
		// (set) Token: 0x06019752 RID: 104274 RVA: 0x00937055 File Offset: 0x00935255
		public uint SharedCount { get; set; }

		// Token: 0x17007DFB RID: 32251
		// (get) Token: 0x06019753 RID: 104275 RVA: 0x0093705E File Offset: 0x0093525E
		// (set) Token: 0x06019754 RID: 104276 RVA: 0x00937066 File Offset: 0x00935266
		public uint UpdateCount { get; set; }

		// Token: 0x17007DFC RID: 32252
		// (get) Token: 0x06019755 RID: 104277 RVA: 0x0093706F File Offset: 0x0093526F
		// (set) Token: 0x06019756 RID: 104278 RVA: 0x00937077 File Offset: 0x00935277
		public uint ExclusiveCount { get; set; }

		// Token: 0x17007DFD RID: 32253
		// (get) Token: 0x06019757 RID: 104279 RVA: 0x00937080 File Offset: 0x00935280
		// (set) Token: 0x06019758 RID: 104280 RVA: 0x00937088 File Offset: 0x00935288
		public uint DestroyCount { get; set; }

		// Token: 0x17007DFE RID: 32254
		// (get) Token: 0x06019759 RID: 104281 RVA: 0x00937091 File Offset: 0x00935291
		// (set) Token: 0x0601975A RID: 104282 RVA: 0x00937099 File Offset: 0x00935299
		public bool HasWaiters { get; set; }

		// Token: 0x17007DFF RID: 32255
		// (get) Token: 0x0601975B RID: 104283 RVA: 0x009370A2 File Offset: 0x009352A2
		// (set) Token: 0x0601975C RID: 104284 RVA: 0x009370AA File Offset: 0x009352AA
		public bool IsSuperlatch { get; set; }

		// Token: 0x17007E00 RID: 32256
		// (get) Token: 0x0601975D RID: 104285 RVA: 0x009370B3 File Offset: 0x009352B3
		// (set) Token: 0x0601975E RID: 104286 RVA: 0x009370BB File Offset: 0x009352BB
		public bool IsPoisoned { get; set; }

		// Token: 0x17007E01 RID: 32257
		// (get) Token: 0x0601975F RID: 104287 RVA: 0x009370C4 File Offset: 0x009352C4
		// (set) Token: 0x06019760 RID: 104288 RVA: 0x009370CC File Offset: 0x009352CC
		public bool Success { get; set; }

		// Token: 0x17007E02 RID: 32258
		// (get) Token: 0x06019761 RID: 104289 RVA: 0x009370D5 File Offset: 0x009352D5
		// (set) Token: 0x06019762 RID: 104290 RVA: 0x009370DD File Offset: 0x009352DD
		public ulong Duration { get; set; }

		// Token: 0x17007E03 RID: 32259
		// (get) Token: 0x06019763 RID: 104291 RVA: 0x009370E6 File Offset: 0x009352E6
		// (set) Token: 0x06019764 RID: 104292 RVA: 0x009370EE File Offset: 0x009352EE
		public uint DatabaseId { get; set; }

		// Token: 0x17007E04 RID: 32260
		// (get) Token: 0x06019765 RID: 104293 RVA: 0x009370F7 File Offset: 0x009352F7
		// (set) Token: 0x06019766 RID: 104294 RVA: 0x009370FF File Offset: 0x009352FF
		public ushort FileId { get; set; }

		// Token: 0x17007E05 RID: 32261
		// (get) Token: 0x06019767 RID: 104295 RVA: 0x00937108 File Offset: 0x00935308
		// (set) Token: 0x06019768 RID: 104296 RVA: 0x00937110 File Offset: 0x00935310
		public uint PageId { get; set; }

		// Token: 0x17007E06 RID: 32262
		// (get) Token: 0x06019769 RID: 104297 RVA: 0x00937119 File Offset: 0x00935319
		public override string EventName
		{
			get
			{
				return "sqlserver.latch_suspend_end";
			}
		}

		// Token: 0x0601976A RID: 104298 RVA: 0x00937120 File Offset: 0x00935320
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Address = value;
				return;
			case 1:
				this.Mode = (SqlserverLatchMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Class = (SqlserverLatchClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.KeepCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SharedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.UpdateCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ExclusiveCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.DestroyCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.HasWaiters = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.IsSuperlatch = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.IsPoisoned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
