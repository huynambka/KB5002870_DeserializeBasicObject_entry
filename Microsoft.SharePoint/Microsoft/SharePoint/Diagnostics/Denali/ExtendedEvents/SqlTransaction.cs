using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A64 RID: 10852
	internal sealed class SqlTransaction : SqlDenaliExtendedEvent
	{
		// Token: 0x1700834D RID: 33613
		// (get) Token: 0x0601A2D1 RID: 107217 RVA: 0x0094360D File Offset: 0x0094180D
		// (set) Token: 0x0601A2D2 RID: 107218 RVA: 0x00943615 File Offset: 0x00941815
		public ulong Duration { get; set; }

		// Token: 0x1700834E RID: 33614
		// (get) Token: 0x0601A2D3 RID: 107219 RVA: 0x0094361E File Offset: 0x0094181E
		// (set) Token: 0x0601A2D4 RID: 107220 RVA: 0x00943626 File Offset: 0x00941826
		public SqlserverTranState TransactionState { get; set; }

		// Token: 0x1700834F RID: 33615
		// (get) Token: 0x0601A2D5 RID: 107221 RVA: 0x0094362F File Offset: 0x0094182F
		// (set) Token: 0x0601A2D6 RID: 107222 RVA: 0x00943637 File Offset: 0x00941837
		public SqlserverTranType TransactionType { get; set; }

		// Token: 0x17008350 RID: 33616
		// (get) Token: 0x0601A2D7 RID: 107223 RVA: 0x00943640 File Offset: 0x00941840
		// (set) Token: 0x0601A2D8 RID: 107224 RVA: 0x00943648 File Offset: 0x00941848
		public long TransactionId { get; set; }

		// Token: 0x17008351 RID: 33617
		// (get) Token: 0x0601A2D9 RID: 107225 RVA: 0x00943651 File Offset: 0x00941851
		// (set) Token: 0x0601A2DA RID: 107226 RVA: 0x00943659 File Offset: 0x00941859
		public string ObjectName { get; set; }

		// Token: 0x17008352 RID: 33618
		// (get) Token: 0x0601A2DB RID: 107227 RVA: 0x00943662 File Offset: 0x00941862
		// (set) Token: 0x0601A2DC RID: 107228 RVA: 0x0094366A File Offset: 0x0094186A
		public string SavepointName { get; set; }

		// Token: 0x17008353 RID: 33619
		// (get) Token: 0x0601A2DD RID: 107229 RVA: 0x00943673 File Offset: 0x00941873
		public override string EventName
		{
			get
			{
				return "sqlserver.sql_transaction";
			}
		}

		// Token: 0x0601A2DE RID: 107230 RVA: 0x0094367C File Offset: 0x0094187C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TransactionState = (SqlserverTranState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TransactionType = (SqlserverTranType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ObjectName = value;
				return;
			case 5:
				this.SavepointName = value;
				return;
			default:
				return;
			}
		}
	}
}
