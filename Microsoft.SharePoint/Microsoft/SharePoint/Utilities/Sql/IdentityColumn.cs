using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC8 RID: 11464
	[Serializable]
	internal class IdentityColumn : Column
	{
		// Token: 0x0601BCCA RID: 113866 RVA: 0x00974042 File Offset: 0x00972242
		public IdentityColumn(string name, SqlDbType type)
			: this(name, type, "1,1", false)
		{
		}

		// Token: 0x0601BCCB RID: 113867 RVA: 0x00974052 File Offset: 0x00972252
		public IdentityColumn(string name, SqlDbType type, string initVals, bool nullable)
			: base(name, type, 0, nullable, null)
		{
			this.m_initVals = initVals;
		}

		// Token: 0x0601BCCC RID: 113868 RVA: 0x00974067 File Offset: 0x00972267
		internal override string ToStringWithNoNullNoDefault()
		{
			return base.ToStringWithNoNullNoDefault() + " IDENTITY(" + this.m_initVals + ")";
		}

		// Token: 0x04017493 RID: 95379
		private string m_initVals;
	}
}
