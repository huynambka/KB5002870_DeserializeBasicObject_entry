using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200098A RID: 2442
	internal class SPProductVersionRow
	{
		// Token: 0x060064FD RID: 25853 RVA: 0x002F8D64 File Offset: 0x002F6F64
		internal SPProductVersionRow(SqlDataReader reader)
		{
			this.ServerId = reader.GetGuid(0);
			this.Product = reader.GetString(1);
			this.Version = new Version(reader.GetString(2));
			if (!reader.IsDBNull(3))
			{
				this.PatchableUnit = reader.GetString(3);
			}
			if (!reader.IsDBNull(4))
			{
				this.PatchableUnitName = reader.GetString(4);
			}
			if (!reader.IsDBNull(5))
			{
				this.PatchName = reader.GetString(5);
			}
			if (!reader.IsDBNull(6))
			{
				this.PatchUrl = reader.GetString(6);
			}
			if (!reader.IsDBNull(7))
			{
				this.Flags = reader.GetInt32(7);
			}
			if (!reader.IsDBNull(8))
			{
				this.CustomData = reader.GetString(8);
			}
		}

		// Token: 0x060064FE RID: 25854 RVA: 0x002F8E5E File Offset: 0x002F705E
		internal SPProductVersionRow()
		{
		}

		// Token: 0x04003C2C RID: 15404
		internal Guid ServerId;

		// Token: 0x04003C2D RID: 15405
		internal string Product;

		// Token: 0x04003C2E RID: 15406
		internal Version Version;

		// Token: 0x04003C2F RID: 15407
		internal string PatchableUnit = "";

		// Token: 0x04003C30 RID: 15408
		internal string PatchableUnitName = "";

		// Token: 0x04003C31 RID: 15409
		internal string PatchName = "";

		// Token: 0x04003C32 RID: 15410
		internal string PatchUrl = "";

		// Token: 0x04003C33 RID: 15411
		internal int Flags;

		// Token: 0x04003C34 RID: 15412
		internal string CustomData = "";
	}
}
