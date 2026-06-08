using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B1 RID: 10673
	internal sealed class LogreaderProcessTextInfo : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F7D RID: 32637
		// (get) Token: 0x06019A7E RID: 105086 RVA: 0x0093A943 File Offset: 0x00938B43
		// (set) Token: 0x06019A7F RID: 105087 RVA: 0x0093A94B File Offset: 0x00938B4B
		public SqlserverLogOp LogOperation { get; set; }

		// Token: 0x17007F7E RID: 32638
		// (get) Token: 0x06019A80 RID: 105088 RVA: 0x0093A954 File Offset: 0x00938B54
		// (set) Token: 0x06019A81 RID: 105089 RVA: 0x0093A95C File Offset: 0x00938B5C
		public ulong RowsetId { get; set; }

		// Token: 0x17007F7F RID: 32639
		// (get) Token: 0x06019A82 RID: 105090 RVA: 0x0093A965 File Offset: 0x00938B65
		// (set) Token: 0x06019A83 RID: 105091 RVA: 0x0093A96D File Offset: 0x00938B6D
		public ulong TextPointerTimestamp { get; set; }

		// Token: 0x17007F80 RID: 32640
		// (get) Token: 0x06019A84 RID: 105092 RVA: 0x0093A976 File Offset: 0x00938B76
		// (set) Token: 0x06019A85 RID: 105093 RVA: 0x0093A97E File Offset: 0x00938B7E
		public ushort TextPointerFileId { get; set; }

		// Token: 0x17007F81 RID: 32641
		// (get) Token: 0x06019A86 RID: 105094 RVA: 0x0093A987 File Offset: 0x00938B87
		// (set) Token: 0x06019A87 RID: 105095 RVA: 0x0093A98F File Offset: 0x00938B8F
		public uint TextPointerPageId { get; set; }

		// Token: 0x17007F82 RID: 32642
		// (get) Token: 0x06019A88 RID: 105096 RVA: 0x0093A998 File Offset: 0x00938B98
		// (set) Token: 0x06019A89 RID: 105097 RVA: 0x0093A9A0 File Offset: 0x00938BA0
		public ushort TextPointerSlotId { get; set; }

		// Token: 0x17007F83 RID: 32643
		// (get) Token: 0x06019A8A RID: 105098 RVA: 0x0093A9A9 File Offset: 0x00938BA9
		// (set) Token: 0x06019A8B RID: 105099 RVA: 0x0093A9B1 File Offset: 0x00938BB1
		public int Coloffset { get; set; }

		// Token: 0x17007F84 RID: 32644
		// (get) Token: 0x06019A8C RID: 105100 RVA: 0x0093A9BA File Offset: 0x00938BBA
		// (set) Token: 0x06019A8D RID: 105101 RVA: 0x0093A9C2 File Offset: 0x00938BC2
		public uint TextInfoFlags { get; set; }

		// Token: 0x17007F85 RID: 32645
		// (get) Token: 0x06019A8E RID: 105102 RVA: 0x0093A9CB File Offset: 0x00938BCB
		// (set) Token: 0x06019A8F RID: 105103 RVA: 0x0093A9D3 File Offset: 0x00938BD3
		public ulong TextSize { get; set; }

		// Token: 0x17007F86 RID: 32646
		// (get) Token: 0x06019A90 RID: 105104 RVA: 0x0093A9DC File Offset: 0x00938BDC
		// (set) Token: 0x06019A91 RID: 105105 RVA: 0x0093A9E4 File Offset: 0x00938BE4
		public ulong Offset { get; set; }

		// Token: 0x17007F87 RID: 32647
		// (get) Token: 0x06019A92 RID: 105106 RVA: 0x0093A9ED File Offset: 0x00938BED
		// (set) Token: 0x06019A93 RID: 105107 RVA: 0x0093A9F5 File Offset: 0x00938BF5
		public ulong OldSize { get; set; }

		// Token: 0x17007F88 RID: 32648
		// (get) Token: 0x06019A94 RID: 105108 RVA: 0x0093A9FE File Offset: 0x00938BFE
		// (set) Token: 0x06019A95 RID: 105109 RVA: 0x0093AA06 File Offset: 0x00938C06
		public ulong NewSize { get; set; }

		// Token: 0x17007F89 RID: 32649
		// (get) Token: 0x06019A96 RID: 105110 RVA: 0x0093AA0F File Offset: 0x00938C0F
		// (set) Token: 0x06019A97 RID: 105111 RVA: 0x0093AA17 File Offset: 0x00938C17
		public string CurrentLsn { get; set; }

		// Token: 0x17007F8A RID: 32650
		// (get) Token: 0x06019A98 RID: 105112 RVA: 0x0093AA20 File Offset: 0x00938C20
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_process_text_info";
			}
		}

		// Token: 0x06019A99 RID: 105113 RVA: 0x0093AA28 File Offset: 0x00938C28
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogOperation = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TextPointerTimestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TextPointerFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TextPointerPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TextPointerSlotId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Coloffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TextInfoFlags = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TextSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.OldSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.NewSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.CurrentLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
