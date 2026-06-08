using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E0 RID: 10720
	internal sealed class PreconnectStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x170080B2 RID: 32946
		// (get) Token: 0x06019D17 RID: 105751 RVA: 0x0093D603 File Offset: 0x0093B803
		// (set) Token: 0x06019D18 RID: 105752 RVA: 0x0093D60B File Offset: 0x0093B80B
		public SqlserverPreconnectType PreconnectType { get; set; }

		// Token: 0x170080B3 RID: 32947
		// (get) Token: 0x06019D19 RID: 105753 RVA: 0x0093D614 File Offset: 0x0093B814
		// (set) Token: 0x06019D1A RID: 105754 RVA: 0x0093D61C File Offset: 0x0093B81C
		public uint DatabaseId { get; set; }

		// Token: 0x170080B4 RID: 32948
		// (get) Token: 0x06019D1B RID: 105755 RVA: 0x0093D625 File Offset: 0x0093B825
		// (set) Token: 0x06019D1C RID: 105756 RVA: 0x0093D62D File Offset: 0x0093B82D
		public int ObjectId { get; set; }

		// Token: 0x170080B5 RID: 32949
		// (get) Token: 0x06019D1D RID: 105757 RVA: 0x0093D636 File Offset: 0x0093B836
		// (set) Token: 0x06019D1E RID: 105758 RVA: 0x0093D63E File Offset: 0x0093B83E
		public SqlserverObjectType ObjectType { get; set; }

		// Token: 0x170080B6 RID: 32950
		// (get) Token: 0x06019D1F RID: 105759 RVA: 0x0093D647 File Offset: 0x0093B847
		// (set) Token: 0x06019D20 RID: 105760 RVA: 0x0093D64F File Offset: 0x0093B84F
		public string ObjectName { get; set; }

		// Token: 0x170080B7 RID: 32951
		// (get) Token: 0x06019D21 RID: 105761 RVA: 0x0093D658 File Offset: 0x0093B858
		// (set) Token: 0x06019D22 RID: 105762 RVA: 0x0093D660 File Offset: 0x0093B860
		public string DatabaseName { get; set; }

		// Token: 0x170080B8 RID: 32952
		// (get) Token: 0x06019D23 RID: 105763 RVA: 0x0093D669 File Offset: 0x0093B869
		public override string EventName
		{
			get
			{
				return "sqlserver.preconnect_starting";
			}
		}

		// Token: 0x06019D24 RID: 105764 RVA: 0x0093D670 File Offset: 0x0093B870
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PreconnectType = (SqlserverPreconnectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ObjectName = value;
				return;
			case 5:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
