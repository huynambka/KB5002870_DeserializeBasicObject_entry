using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C7 RID: 10695
	internal sealed class ObjectCreated : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FDF RID: 32735
		// (get) Token: 0x06019B58 RID: 105304 RVA: 0x0093B753 File Offset: 0x00939953
		// (set) Token: 0x06019B59 RID: 105305 RVA: 0x0093B75B File Offset: 0x0093995B
		public uint DatabaseId { get; set; }

		// Token: 0x17007FE0 RID: 32736
		// (get) Token: 0x06019B5A RID: 105306 RVA: 0x0093B764 File Offset: 0x00939964
		// (set) Token: 0x06019B5B RID: 105307 RVA: 0x0093B76C File Offset: 0x0093996C
		public int ObjectId { get; set; }

		// Token: 0x17007FE1 RID: 32737
		// (get) Token: 0x06019B5C RID: 105308 RVA: 0x0093B775 File Offset: 0x00939975
		// (set) Token: 0x06019B5D RID: 105309 RVA: 0x0093B77D File Offset: 0x0093997D
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x17007FE2 RID: 32738
		// (get) Token: 0x06019B5E RID: 105310 RVA: 0x0093B786 File Offset: 0x00939986
		// (set) Token: 0x06019B5F RID: 105311 RVA: 0x0093B78E File Offset: 0x0093998E
		public uint IndexId { get; set; }

		// Token: 0x17007FE3 RID: 32739
		// (get) Token: 0x06019B60 RID: 105312 RVA: 0x0093B797 File Offset: 0x00939997
		// (set) Token: 0x06019B61 RID: 105313 RVA: 0x0093B79F File Offset: 0x0093999F
		public int RelatedObjectId { get; set; }

		// Token: 0x17007FE4 RID: 32740
		// (get) Token: 0x06019B62 RID: 105314 RVA: 0x0093B7A8 File Offset: 0x009399A8
		// (set) Token: 0x06019B63 RID: 105315 RVA: 0x0093B7B0 File Offset: 0x009399B0
		public SqlserverDdlOpcode DdlPhase { get; set; }

		// Token: 0x17007FE5 RID: 32741
		// (get) Token: 0x06019B64 RID: 105316 RVA: 0x0093B7B9 File Offset: 0x009399B9
		// (set) Token: 0x06019B65 RID: 105317 RVA: 0x0093B7C1 File Offset: 0x009399C1
		public long TransactionId { get; set; }

		// Token: 0x17007FE6 RID: 32742
		// (get) Token: 0x06019B66 RID: 105318 RVA: 0x0093B7CA File Offset: 0x009399CA
		// (set) Token: 0x06019B67 RID: 105319 RVA: 0x0093B7D2 File Offset: 0x009399D2
		public string ObjectName { get; set; }

		// Token: 0x17007FE7 RID: 32743
		// (get) Token: 0x06019B68 RID: 105320 RVA: 0x0093B7DB File Offset: 0x009399DB
		// (set) Token: 0x06019B69 RID: 105321 RVA: 0x0093B7E3 File Offset: 0x009399E3
		public string DatabaseName { get; set; }

		// Token: 0x17007FE8 RID: 32744
		// (get) Token: 0x06019B6A RID: 105322 RVA: 0x0093B7EC File Offset: 0x009399EC
		public override string EventName
		{
			get
			{
				return "sqlserver.object_created";
			}
		}

		// Token: 0x06019B6B RID: 105323 RVA: 0x0093B7F4 File Offset: 0x009399F4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RelatedObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DdlPhase = (SqlserverDdlOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ObjectName = value;
				return;
			case 8:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
