using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x0200151B RID: 5403
	internal class SPRowset
	{
		// Token: 0x170043F6 RID: 17398
		// (get) Token: 0x0600DCD2 RID: 56530 RVA: 0x0056EFF9 File Offset: 0x0056D1F9
		public virtual uint ColumnCount
		{
			get
			{
				return (uint)this.ColumnNames.Length;
			}
		}

		// Token: 0x170043F7 RID: 17399
		// (get) Token: 0x0600DCD3 RID: 56531 RVA: 0x0056F003 File Offset: 0x0056D203
		public virtual uint RowCount
		{
			get
			{
				return (uint)this.Rows.Count;
			}
		}

		// Token: 0x04008B3B RID: 35643
		public List<object[]> Rows = new List<object[]>();

		// Token: 0x04008B3C RID: 35644
		public string[] ColumnNames;

		// Token: 0x04008B3D RID: 35645
		public ushort[] ColumnTypes;

		// Token: 0x04008B3E RID: 35646
		public ushort[] DataTypes;

		// Token: 0x04008B3F RID: 35647
		public int[] DataLengths;
	}
}
