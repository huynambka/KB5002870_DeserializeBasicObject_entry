using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BC7 RID: 11207
	internal sealed class UserSettable : SqlExtendedEvent
	{
		// Token: 0x17008A16 RID: 35350
		// (get) Token: 0x0601B187 RID: 110983 RVA: 0x0095326B File Offset: 0x0095146B
		// (set) Token: 0x0601B188 RID: 110984 RVA: 0x00953273 File Offset: 0x00951473
		public ulong Count { get; set; }

		// Token: 0x17008A17 RID: 35351
		// (get) Token: 0x0601B189 RID: 110985 RVA: 0x0095327C File Offset: 0x0095147C
		// (set) Token: 0x0601B18A RID: 110986 RVA: 0x00953284 File Offset: 0x00951484
		public long Increment { get; set; }

		// Token: 0x17008A18 RID: 35352
		// (get) Token: 0x0601B18B RID: 110987 RVA: 0x0095328D File Offset: 0x0095148D
		// (set) Token: 0x0601B18C RID: 110988 RVA: 0x00953295 File Offset: 0x00951495
		public ulong UserCounter { get; set; }

		// Token: 0x17008A19 RID: 35353
		// (get) Token: 0x0601B18D RID: 110989 RVA: 0x0095329E File Offset: 0x0095149E
		public override string EventName
		{
			get
			{
				return "sqlserver.user_settable";
			}
		}

		// Token: 0x0601B18E RID: 110990 RVA: 0x009532A8 File Offset: 0x009514A8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.UserCounter = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
