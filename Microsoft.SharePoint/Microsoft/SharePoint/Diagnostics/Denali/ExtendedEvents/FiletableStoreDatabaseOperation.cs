using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002823 RID: 10275
	internal sealed class FiletableStoreDatabaseOperation : SqlDenaliExtendedEvent
	{
		// Token: 0x170074EE RID: 29934
		// (get) Token: 0x060183D2 RID: 99282 RVA: 0x009223EA File Offset: 0x009205EA
		// (set) Token: 0x060183D3 RID: 99283 RVA: 0x009223F2 File Offset: 0x009205F2
		public ulong Duration { get; set; }

		// Token: 0x170074EF RID: 29935
		// (get) Token: 0x060183D4 RID: 99284 RVA: 0x009223FB File Offset: 0x009205FB
		// (set) Token: 0x060183D5 RID: 99285 RVA: 0x00922403 File Offset: 0x00920603
		public DateTime StartTimestamp { get; set; }

		// Token: 0x170074F0 RID: 29936
		// (get) Token: 0x060183D6 RID: 99286 RVA: 0x0092240C File Offset: 0x0092060C
		// (set) Token: 0x060183D7 RID: 99287 RVA: 0x00922414 File Offset: 0x00920614
		public DateTime EndTimestamp { get; set; }

		// Token: 0x170074F1 RID: 29937
		// (get) Token: 0x060183D8 RID: 99288 RVA: 0x0092241D File Offset: 0x0092061D
		// (set) Token: 0x060183D9 RID: 99289 RVA: 0x00922425 File Offset: 0x00920625
		public FilestreamFiletableStoreDbOperationType OperationType { get; set; }

		// Token: 0x170074F2 RID: 29938
		// (get) Token: 0x060183DA RID: 99290 RVA: 0x0092242E File Offset: 0x0092062E
		// (set) Token: 0x060183DB RID: 99291 RVA: 0x00922436 File Offset: 0x00920636
		public FilestreamFiletableStorePhase OperationPhase { get; set; }

		// Token: 0x170074F3 RID: 29939
		// (get) Token: 0x060183DC RID: 99292 RVA: 0x0092243F File Offset: 0x0092063F
		// (set) Token: 0x060183DD RID: 99293 RVA: 0x00922447 File Offset: 0x00920647
		public uint DatabaseId { get; set; }

		// Token: 0x170074F4 RID: 29940
		// (get) Token: 0x060183DE RID: 99294 RVA: 0x00922450 File Offset: 0x00920650
		// (set) Token: 0x060183DF RID: 99295 RVA: 0x00922458 File Offset: 0x00920658
		public short ConfigVersion { get; set; }

		// Token: 0x170074F5 RID: 29941
		// (get) Token: 0x060183E0 RID: 99296 RVA: 0x00922461 File Offset: 0x00920661
		// (set) Token: 0x060183E1 RID: 99297 RVA: 0x00922469 File Offset: 0x00920669
		public FilestreamFiletableDatabaseNonTransactedAccessLevel NonTransactedAccessLevel { get; set; }

		// Token: 0x170074F6 RID: 29942
		// (get) Token: 0x060183E2 RID: 99298 RVA: 0x00922472 File Offset: 0x00920672
		// (set) Token: 0x060183E3 RID: 99299 RVA: 0x0092247A File Offset: 0x0092067A
		public DateTime CreationTime { get; set; }

		// Token: 0x170074F7 RID: 29943
		// (get) Token: 0x060183E4 RID: 99300 RVA: 0x00922483 File Offset: 0x00920683
		// (set) Token: 0x060183E5 RID: 99301 RVA: 0x0092248B File Offset: 0x0092068B
		public DateTime LastWriteTime { get; set; }

		// Token: 0x170074F8 RID: 29944
		// (get) Token: 0x060183E6 RID: 99302 RVA: 0x00922494 File Offset: 0x00920694
		// (set) Token: 0x060183E7 RID: 99303 RVA: 0x0092249C File Offset: 0x0092069C
		public string DatabaseDirectoryName { get; set; }

		// Token: 0x170074F9 RID: 29945
		// (get) Token: 0x060183E8 RID: 99304 RVA: 0x009224A5 File Offset: 0x009206A5
		public override string EventName
		{
			get
			{
				return "filestream.filetable_store_database_operation";
			}
		}

		// Token: 0x060183E9 RID: 99305 RVA: 0x009224AC File Offset: 0x009206AC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.OperationType = (FilestreamFiletableStoreDbOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.OperationPhase = (FilestreamFiletableStorePhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ConfigVersion = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.NonTransactedAccessLevel = (FilestreamFiletableDatabaseNonTransactedAccessLevel)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.DatabaseDirectoryName = value;
				return;
			default:
				return;
			}
		}
	}
}
