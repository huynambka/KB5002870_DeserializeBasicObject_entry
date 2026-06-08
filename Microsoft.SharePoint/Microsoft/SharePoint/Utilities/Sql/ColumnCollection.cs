using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE3 RID: 11491
	[Serializable]
	internal class ColumnCollection
	{
		// Token: 0x0601BD10 RID: 113936 RVA: 0x00974AA2 File Offset: 0x00972CA2
		public ColumnCollection(params string[] columns)
		{
			if (columns != null && columns.Length > 0)
			{
				this.m_columns = new List<string>(columns).AsReadOnly();
			}
		}

		// Token: 0x1700911D RID: 37149
		// (get) Token: 0x0601BD11 RID: 113937 RVA: 0x00974AC4 File Offset: 0x00972CC4
		public IList<string> Columns
		{
			get
			{
				return this.m_columns;
			}
		}

		// Token: 0x0601BD12 RID: 113938 RVA: 0x00974ACC File Offset: 0x00972CCC
		public override string ToString()
		{
			IList<string> columns = this.Columns;
			if (columns != null && columns.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in columns)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",\r\n        ");
					}
					stringBuilder.Append(text);
				}
				return stringBuilder.ToString();
			}
			return "*";
		}

		// Token: 0x1700911E RID: 37150
		// (get) Token: 0x0601BD13 RID: 113939 RVA: 0x00974B50 File Offset: 0x00972D50
		public static ColumnCollection AllColumns
		{
			get
			{
				return ColumnCollection.s_columnsAll;
			}
		}

		// Token: 0x040174A9 RID: 95401
		private static ColumnCollection s_columnsAll = new ColumnCollection(new string[0]);

		// Token: 0x040174AA RID: 95402
		private IList<string> m_columns;
	}
}
