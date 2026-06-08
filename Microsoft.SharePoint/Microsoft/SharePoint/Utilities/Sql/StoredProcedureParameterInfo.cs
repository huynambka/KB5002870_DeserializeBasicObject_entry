using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02000185 RID: 389
	internal class StoredProcedureParameterInfo
	{
		// Token: 0x06001742 RID: 5954 RVA: 0x001973FB File Offset: 0x001955FB
		public StoredProcedureParameterInfo(string name, CustomType custType, bool output, bool hasDefault)
			: this(name, custType.Type, custType.Size, output, hasDefault)
		{
			this.m_typeName = custType.Name;
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0019741F File Offset: 0x0019561F
		public StoredProcedureParameterInfo(string name, TableValuedParameter tvpType)
			: this(name, SqlDbType.Structured, 0, false, false)
		{
			this.m_typeName = tvpType.Name;
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x0019743C File Offset: 0x0019563C
		public StoredProcedureParameterInfo(string name, SqlDbType dbType, int size, bool output, bool hasDefault)
		{
			this.m_name = name;
			this.m_dbType = dbType;
			this.m_size = size;
			this.m_output = output;
			this.m_typeName = Enum.GetName(typeof(SqlDbType), dbType);
			this.m_hasDefault = hasDefault;
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x0019748F File Offset: 0x0019568F
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00197497 File Offset: 0x00195697
		public SqlDbType DbType
		{
			get
			{
				return this.m_dbType;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x0019749F File Offset: 0x0019569F
		public int Size
		{
			get
			{
				return this.m_size;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x001974A7 File Offset: 0x001956A7
		public bool Output
		{
			get
			{
				return this.m_output;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x001974AF File Offset: 0x001956AF
		public bool HasDefault
		{
			get
			{
				return this.m_hasDefault;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x001974B7 File Offset: 0x001956B7
		public string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x04000ACA RID: 2762
		private string m_name;

		// Token: 0x04000ACB RID: 2763
		private SqlDbType m_dbType;

		// Token: 0x04000ACC RID: 2764
		private int m_size;

		// Token: 0x04000ACD RID: 2765
		private bool m_output;

		// Token: 0x04000ACE RID: 2766
		private string m_typeName;

		// Token: 0x04000ACF RID: 2767
		private bool m_hasDefault;
	}
}
