using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C8 RID: 10696
	internal sealed class ObjectDeleted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FE9 RID: 32745
		// (get) Token: 0x06019B6D RID: 105325 RVA: 0x0093B8C3 File Offset: 0x00939AC3
		// (set) Token: 0x06019B6E RID: 105326 RVA: 0x0093B8CB File Offset: 0x00939ACB
		public uint DatabaseId { get; set; }

		// Token: 0x17007FEA RID: 32746
		// (get) Token: 0x06019B6F RID: 105327 RVA: 0x0093B8D4 File Offset: 0x00939AD4
		// (set) Token: 0x06019B70 RID: 105328 RVA: 0x0093B8DC File Offset: 0x00939ADC
		public int ObjectId { get; set; }

		// Token: 0x17007FEB RID: 32747
		// (get) Token: 0x06019B71 RID: 105329 RVA: 0x0093B8E5 File Offset: 0x00939AE5
		// (set) Token: 0x06019B72 RID: 105330 RVA: 0x0093B8ED File Offset: 0x00939AED
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x17007FEC RID: 32748
		// (get) Token: 0x06019B73 RID: 105331 RVA: 0x0093B8F6 File Offset: 0x00939AF6
		// (set) Token: 0x06019B74 RID: 105332 RVA: 0x0093B8FE File Offset: 0x00939AFE
		public uint IndexId { get; set; }

		// Token: 0x17007FED RID: 32749
		// (get) Token: 0x06019B75 RID: 105333 RVA: 0x0093B907 File Offset: 0x00939B07
		// (set) Token: 0x06019B76 RID: 105334 RVA: 0x0093B90F File Offset: 0x00939B0F
		public int RelatedObjectId { get; set; }

		// Token: 0x17007FEE RID: 32750
		// (get) Token: 0x06019B77 RID: 105335 RVA: 0x0093B918 File Offset: 0x00939B18
		// (set) Token: 0x06019B78 RID: 105336 RVA: 0x0093B920 File Offset: 0x00939B20
		public SqlserverDdlOpcode DdlPhase { get; set; }

		// Token: 0x17007FEF RID: 32751
		// (get) Token: 0x06019B79 RID: 105337 RVA: 0x0093B929 File Offset: 0x00939B29
		// (set) Token: 0x06019B7A RID: 105338 RVA: 0x0093B931 File Offset: 0x00939B31
		public long TransactionId { get; set; }

		// Token: 0x17007FF0 RID: 32752
		// (get) Token: 0x06019B7B RID: 105339 RVA: 0x0093B93A File Offset: 0x00939B3A
		// (set) Token: 0x06019B7C RID: 105340 RVA: 0x0093B942 File Offset: 0x00939B42
		public string ObjectName { get; set; }

		// Token: 0x17007FF1 RID: 32753
		// (get) Token: 0x06019B7D RID: 105341 RVA: 0x0093B94B File Offset: 0x00939B4B
		// (set) Token: 0x06019B7E RID: 105342 RVA: 0x0093B953 File Offset: 0x00939B53
		public string DatabaseName { get; set; }

		// Token: 0x17007FF2 RID: 32754
		// (get) Token: 0x06019B7F RID: 105343 RVA: 0x0093B95C File Offset: 0x00939B5C
		public override string EventName
		{
			get
			{
				return "sqlserver.object_deleted";
			}
		}

		// Token: 0x06019B80 RID: 105344 RVA: 0x0093B964 File Offset: 0x00939B64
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
