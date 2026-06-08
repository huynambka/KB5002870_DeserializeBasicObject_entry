using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200168C RID: 5772
	internal class SPRowData
	{
		// Token: 0x170047BF RID: 18367
		// (get) Token: 0x0600EAAD RID: 60077 RVA: 0x005BD55C File Offset: 0x005BB75C
		public virtual uint ColumnCount
		{
			get
			{
				return (uint)this.ColumnNames.Length;
			}
		}

		// Token: 0x170047C0 RID: 18368
		// (get) Token: 0x0600EAAF RID: 60079 RVA: 0x005BD56F File Offset: 0x005BB76F
		// (set) Token: 0x0600EAAE RID: 60078 RVA: 0x005BD566 File Offset: 0x005BB766
		public object[] Row
		{
			get
			{
				return this.ObjectValues;
			}
			set
			{
				this.ObjectValues = value;
			}
		}

		// Token: 0x04009372 RID: 37746
		public object[] ObjectValues;

		// Token: 0x04009373 RID: 37747
		public string[] ColumnNames;

		// Token: 0x04009374 RID: 37748
		public ushort[] ColumnTypes;

		// Token: 0x04009375 RID: 37749
		public ushort[] DataTypes;

		// Token: 0x04009376 RID: 37750
		public int[] DataLengths;
	}
}
