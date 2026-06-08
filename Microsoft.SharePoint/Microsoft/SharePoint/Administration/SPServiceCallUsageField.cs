using System;
using System.Data;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B6B RID: 2923
	internal sealed class SPServiceCallUsageField
	{
		// Token: 0x06007C97 RID: 31895 RVA: 0x00392AFD File Offset: 0x00390CFD
		internal SPServiceCallUsageField(int columnIndex, string name, SqlDbType sqlDataType)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this.m_ColumnIndex = columnIndex;
			this.m_Name = name;
			this.m_SqlDataType = sqlDataType;
		}

		// Token: 0x17002432 RID: 9266
		// (get) Token: 0x06007C98 RID: 31896 RVA: 0x00392B2D File Offset: 0x00390D2D
		internal int ColumnIndex
		{
			get
			{
				return SPUsageEntry.CommonColumnCount + this.m_ColumnIndex;
			}
		}

		// Token: 0x17002433 RID: 9267
		// (get) Token: 0x06007C99 RID: 31897 RVA: 0x00392B3B File Offset: 0x00390D3B
		internal string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17002434 RID: 9268
		// (get) Token: 0x06007C9A RID: 31898 RVA: 0x00392B43 File Offset: 0x00390D43
		internal SqlDbType SqlDataType
		{
			get
			{
				return this.m_SqlDataType;
			}
		}

		// Token: 0x06007C9B RID: 31899 RVA: 0x00392B4C File Offset: 0x00390D4C
		internal SPColumnDefinition GetColumnDefinition()
		{
			SPColumnDefinition spcolumnDefinition = default(SPColumnDefinition);
			if (SqlDbType.NVarChar == this.m_SqlDataType || SqlDbType.VarChar == this.m_SqlDataType)
			{
				spcolumnDefinition = new SPColumnDefinition(this.m_Name, this.m_SqlDataType, 256);
			}
			else
			{
				spcolumnDefinition = new SPColumnDefinition(this.m_Name, this.m_SqlDataType);
			}
			return spcolumnDefinition;
		}

		// Token: 0x04004621 RID: 17953
		private const int StringSize = 256;

		// Token: 0x04004622 RID: 17954
		private int m_ColumnIndex;

		// Token: 0x04004623 RID: 17955
		private string m_Name;

		// Token: 0x04004624 RID: 17956
		private SqlDbType m_SqlDataType;
	}
}
