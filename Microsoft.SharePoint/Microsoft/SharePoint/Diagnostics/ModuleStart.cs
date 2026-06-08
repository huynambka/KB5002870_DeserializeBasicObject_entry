using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB1 RID: 11185
	internal sealed class ModuleStart : SqlExtendedEvent
	{
		// Token: 0x17008997 RID: 35223
		// (get) Token: 0x0601B073 RID: 110707 RVA: 0x00951F79 File Offset: 0x00950179
		// (set) Token: 0x0601B074 RID: 110708 RVA: 0x00951F81 File Offset: 0x00950181
		public ushort SourceDatabaseId { get; set; }

		// Token: 0x17008998 RID: 35224
		// (get) Token: 0x0601B075 RID: 110709 RVA: 0x00951F8A File Offset: 0x0095018A
		// (set) Token: 0x0601B076 RID: 110710 RVA: 0x00951F92 File Offset: 0x00950192
		public int ObjectId { get; set; }

		// Token: 0x17008999 RID: 35225
		// (get) Token: 0x0601B077 RID: 110711 RVA: 0x00951F9B File Offset: 0x0095019B
		// (set) Token: 0x0601B078 RID: 110712 RVA: 0x00951FA3 File Offset: 0x009501A3
		public string ObjectType { get; set; }

		// Token: 0x1700899A RID: 35226
		// (get) Token: 0x0601B079 RID: 110713 RVA: 0x00951FAC File Offset: 0x009501AC
		// (set) Token: 0x0601B07A RID: 110714 RVA: 0x00951FB4 File Offset: 0x009501B4
		public string ObjectName { get; set; }

		// Token: 0x1700899B RID: 35227
		// (get) Token: 0x0601B07B RID: 110715 RVA: 0x00951FBD File Offset: 0x009501BD
		public override string EventName
		{
			get
			{
				return "sqlserver.module_start";
			}
		}

		// Token: 0x0601B07C RID: 110716 RVA: 0x00951FC4 File Offset: 0x009501C4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SourceDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectType = value;
				return;
			case 3:
				this.ObjectName = value;
				return;
			default:
				return;
			}
		}
	}
}
