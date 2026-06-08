using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC0 RID: 11456
	[Serializable]
	internal class CustomType
	{
		// Token: 0x170090FD RID: 37117
		// (get) Token: 0x0601BC84 RID: 113796 RVA: 0x0097315C File Offset: 0x0097135C
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170090FE RID: 37118
		// (get) Token: 0x0601BC85 RID: 113797 RVA: 0x00973164 File Offset: 0x00971364
		public SqlDbType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x170090FF RID: 37119
		// (get) Token: 0x0601BC86 RID: 113798 RVA: 0x0097316C File Offset: 0x0097136C
		public int Size
		{
			get
			{
				return this.m_size;
			}
		}

		// Token: 0x0601BC87 RID: 113799 RVA: 0x00973174 File Offset: 0x00971374
		public CustomType(string name, SqlDbType type, int size)
		{
			this.m_type = type;
			this.m_size = size;
			this.m_name = name;
			SqlSchema.ValidateSqlDbType(type, this.m_size);
		}

		// Token: 0x04017463 RID: 95331
		private SqlDbType m_type;

		// Token: 0x04017464 RID: 95332
		private string m_name;

		// Token: 0x04017465 RID: 95333
		private int m_size;
	}
}
