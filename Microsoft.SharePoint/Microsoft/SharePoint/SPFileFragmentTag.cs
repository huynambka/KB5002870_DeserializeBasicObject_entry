using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001472 RID: 5234
	internal class SPFileFragmentTag : SPByteArray
	{
		// Token: 0x0600D38A RID: 54154 RVA: 0x0053E828 File Offset: 0x0053CA28
		public SPFileFragmentTag(byte[] bytes)
			: base(bytes, SPFileFragmentTag.MaxSize, true)
		{
		}

		// Token: 0x0600D38B RID: 54155 RVA: 0x0053E837 File Offset: 0x0053CA37
		public SPFileFragmentTag(SPFileFragmentTag tag)
			: base(tag.m_bytes, SPFileFragmentTag.MaxSize, true)
		{
		}

		// Token: 0x0600D38C RID: 54156 RVA: 0x0053E84B File Offset: 0x0053CA4B
		internal SPFileFragmentTag(SqlDataReader dr, int offset)
			: this(dr.GetSqlBytes(offset).Buffer)
		{
		}

		// Token: 0x0600D38D RID: 54157 RVA: 0x0053E85F File Offset: 0x0053CA5F
		internal static void BindToSqlCommand(SqlCommand cmd, string paramName, SPFileFragmentTag tag)
		{
			if (tag == null)
			{
				cmd.Parameters.Add(paramName, SqlDbType.VarBinary).Value = DBNull.Value;
				return;
			}
			cmd.Parameters.Add(paramName, SqlDbType.VarBinary).Value = tag.m_bytes;
		}

		// Token: 0x04008635 RID: 34357
		public static int MaxSize = 40;
	}
}
