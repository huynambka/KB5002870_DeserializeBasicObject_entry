using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200094B RID: 2379
	internal class SPMimeMappingKey : SPAutoSerializingObject
	{
		// Token: 0x060062AC RID: 25260 RVA: 0x002E5DED File Offset: 0x002E3FED
		public SPMimeMappingKey()
		{
		}

		// Token: 0x060062AD RID: 25261 RVA: 0x002E5DF5 File Offset: 0x002E3FF5
		internal SPMimeMappingKey(string extension, string progId)
		{
			this.m_extension = extension;
			this.m_progId = progId;
		}

		// Token: 0x17001BE3 RID: 7139
		// (get) Token: 0x060062AE RID: 25262 RVA: 0x002E5E0B File Offset: 0x002E400B
		internal string Extension
		{
			get
			{
				return this.m_extension;
			}
		}

		// Token: 0x17001BE4 RID: 7140
		// (get) Token: 0x060062AF RID: 25263 RVA: 0x002E5E13 File Offset: 0x002E4013
		internal string ProgId
		{
			get
			{
				return this.m_progId;
			}
		}

		// Token: 0x060062B0 RID: 25264 RVA: 0x002E5E1C File Offset: 0x002E401C
		public override bool Equals(object other)
		{
			SPMimeMappingKey spmimeMappingKey = other as SPMimeMappingKey;
			return spmimeMappingKey != null && SPMimeMappingKey.s_comparerExtension.Equals(this.Extension, spmimeMappingKey.Extension) && SPMimeMappingKey.s_comparerProgId.Equals(this.ProgId, spmimeMappingKey.ProgId);
		}

		// Token: 0x060062B1 RID: 25265 RVA: 0x002E5E63 File Offset: 0x002E4063
		public override int GetHashCode()
		{
			return SPMimeMappingKey.s_comparerExtension.GetHashCode(this.Extension) ^ SPMimeMappingKey.s_comparerProgId.GetHashCode(this.ProgId);
		}

		// Token: 0x04003B02 RID: 15106
		private static IEqualityComparer<string> s_comparerExtension = StringComparer.OrdinalIgnoreCase;

		// Token: 0x04003B03 RID: 15107
		private static IEqualityComparer<string> s_comparerProgId = StringComparer.Ordinal;

		// Token: 0x04003B04 RID: 15108
		[Persisted]
		private string m_extension;

		// Token: 0x04003B05 RID: 15109
		[Persisted]
		private string m_progId;
	}
}
