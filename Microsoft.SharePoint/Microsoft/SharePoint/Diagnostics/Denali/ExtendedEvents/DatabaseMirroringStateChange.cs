using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028DE RID: 10462
	internal sealed class DatabaseMirroringStateChange : SqlDenaliExtendedEvent
	{
		// Token: 0x170079DB RID: 31195
		// (get) Token: 0x06018E67 RID: 101991 RVA: 0x0092D973 File Offset: 0x0092BB73
		// (set) Token: 0x06018E68 RID: 101992 RVA: 0x0092D97B File Offset: 0x0092BB7B
		public SqlserverDbMirrorState NewState { get; set; }

		// Token: 0x170079DC RID: 31196
		// (get) Token: 0x06018E69 RID: 101993 RVA: 0x0092D984 File Offset: 0x0092BB84
		// (set) Token: 0x06018E6A RID: 101994 RVA: 0x0092D98C File Offset: 0x0092BB8C
		public SqlserverDbMirrorState PriorState { get; set; }

		// Token: 0x170079DD RID: 31197
		// (get) Token: 0x06018E6B RID: 101995 RVA: 0x0092D995 File Offset: 0x0092BB95
		// (set) Token: 0x06018E6C RID: 101996 RVA: 0x0092D99D File Offset: 0x0092BB9D
		public uint DatabaseId { get; set; }

		// Token: 0x170079DE RID: 31198
		// (get) Token: 0x06018E6D RID: 101997 RVA: 0x0092D9A6 File Offset: 0x0092BBA6
		// (set) Token: 0x06018E6E RID: 101998 RVA: 0x0092D9AE File Offset: 0x0092BBAE
		public string DatabaseName { get; set; }

		// Token: 0x170079DF RID: 31199
		// (get) Token: 0x06018E6F RID: 101999 RVA: 0x0092D9B7 File Offset: 0x0092BBB7
		// (set) Token: 0x06018E70 RID: 102000 RVA: 0x0092D9BF File Offset: 0x0092BBBF
		public string StateChangeDesc { get; set; }

		// Token: 0x170079E0 RID: 31200
		// (get) Token: 0x06018E71 RID: 102001 RVA: 0x0092D9C8 File Offset: 0x0092BBC8
		public override string EventName
		{
			get
			{
				return "sqlserver.database_mirroring_state_change";
			}
		}

		// Token: 0x06018E72 RID: 102002 RVA: 0x0092D9D0 File Offset: 0x0092BBD0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NewState = (SqlserverDbMirrorState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PriorState = (SqlserverDbMirrorState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseName = value;
				return;
			case 4:
				this.StateChangeDesc = value;
				return;
			default:
				return;
			}
		}
	}
}
