using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200297A RID: 10618
	internal sealed class HobtSchemaMgrFactory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D4F RID: 32079
		// (get) Token: 0x060195EB RID: 103915 RVA: 0x00935749 File Offset: 0x00933949
		// (set) Token: 0x060195EC RID: 103916 RVA: 0x00935751 File Offset: 0x00933951
		public ushort SchemaMgrDatabaseId { get; set; }

		// Token: 0x17007D50 RID: 32080
		// (get) Token: 0x060195ED RID: 103917 RVA: 0x0093575A File Offset: 0x0093395A
		// (set) Token: 0x060195EE RID: 103918 RVA: 0x00935762 File Offset: 0x00933962
		public uint Version { get; set; }

		// Token: 0x17007D51 RID: 32081
		// (get) Token: 0x060195EF RID: 103919 RVA: 0x0093576B File Offset: 0x0093396B
		// (set) Token: 0x060195F0 RID: 103920 RVA: 0x00935773 File Offset: 0x00933973
		public SqlserverHobtSchemaMgrOperation Operation { get; set; }

		// Token: 0x17007D52 RID: 32082
		// (get) Token: 0x060195F1 RID: 103921 RVA: 0x0093577C File Offset: 0x0093397C
		// (set) Token: 0x060195F2 RID: 103922 RVA: 0x00935784 File Offset: 0x00933984
		public string SchemaMgrAddr { get; set; }

		// Token: 0x17007D53 RID: 32083
		// (get) Token: 0x060195F3 RID: 103923 RVA: 0x0093578D File Offset: 0x0093398D
		public override string EventName
		{
			get
			{
				return "sqlserver.hobt_schema_mgr_factory";
			}
		}

		// Token: 0x060195F4 RID: 103924 RVA: 0x00935794 File Offset: 0x00933994
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SchemaMgrDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Version = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Operation = (SqlserverHobtSchemaMgrOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SchemaMgrAddr = value;
				return;
			default:
				return;
			}
		}
	}
}
