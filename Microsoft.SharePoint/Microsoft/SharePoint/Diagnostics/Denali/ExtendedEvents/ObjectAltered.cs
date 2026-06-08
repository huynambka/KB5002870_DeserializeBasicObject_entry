using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C6 RID: 10694
	internal sealed class ObjectAltered : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FD5 RID: 32725
		// (get) Token: 0x06019B43 RID: 105283 RVA: 0x0093B5E1 File Offset: 0x009397E1
		// (set) Token: 0x06019B44 RID: 105284 RVA: 0x0093B5E9 File Offset: 0x009397E9
		public uint DatabaseId { get; set; }

		// Token: 0x17007FD6 RID: 32726
		// (get) Token: 0x06019B45 RID: 105285 RVA: 0x0093B5F2 File Offset: 0x009397F2
		// (set) Token: 0x06019B46 RID: 105286 RVA: 0x0093B5FA File Offset: 0x009397FA
		public int ObjectId { get; set; }

		// Token: 0x17007FD7 RID: 32727
		// (get) Token: 0x06019B47 RID: 105287 RVA: 0x0093B603 File Offset: 0x00939803
		// (set) Token: 0x06019B48 RID: 105288 RVA: 0x0093B60B File Offset: 0x0093980B
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x17007FD8 RID: 32728
		// (get) Token: 0x06019B49 RID: 105289 RVA: 0x0093B614 File Offset: 0x00939814
		// (set) Token: 0x06019B4A RID: 105290 RVA: 0x0093B61C File Offset: 0x0093981C
		public uint IndexId { get; set; }

		// Token: 0x17007FD9 RID: 32729
		// (get) Token: 0x06019B4B RID: 105291 RVA: 0x0093B625 File Offset: 0x00939825
		// (set) Token: 0x06019B4C RID: 105292 RVA: 0x0093B62D File Offset: 0x0093982D
		public int RelatedObjectId { get; set; }

		// Token: 0x17007FDA RID: 32730
		// (get) Token: 0x06019B4D RID: 105293 RVA: 0x0093B636 File Offset: 0x00939836
		// (set) Token: 0x06019B4E RID: 105294 RVA: 0x0093B63E File Offset: 0x0093983E
		public SqlserverDdlOpcode DdlPhase { get; set; }

		// Token: 0x17007FDB RID: 32731
		// (get) Token: 0x06019B4F RID: 105295 RVA: 0x0093B647 File Offset: 0x00939847
		// (set) Token: 0x06019B50 RID: 105296 RVA: 0x0093B64F File Offset: 0x0093984F
		public long TransactionId { get; set; }

		// Token: 0x17007FDC RID: 32732
		// (get) Token: 0x06019B51 RID: 105297 RVA: 0x0093B658 File Offset: 0x00939858
		// (set) Token: 0x06019B52 RID: 105298 RVA: 0x0093B660 File Offset: 0x00939860
		public string ObjectName { get; set; }

		// Token: 0x17007FDD RID: 32733
		// (get) Token: 0x06019B53 RID: 105299 RVA: 0x0093B669 File Offset: 0x00939869
		// (set) Token: 0x06019B54 RID: 105300 RVA: 0x0093B671 File Offset: 0x00939871
		public string DatabaseName { get; set; }

		// Token: 0x17007FDE RID: 32734
		// (get) Token: 0x06019B55 RID: 105301 RVA: 0x0093B67A File Offset: 0x0093987A
		public override string EventName
		{
			get
			{
				return "sqlserver.object_altered";
			}
		}

		// Token: 0x06019B56 RID: 105302 RVA: 0x0093B684 File Offset: 0x00939884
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
