using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001471 RID: 5233
	internal class SPFileFragmentId : SPByteArray
	{
		// Token: 0x0600D383 RID: 54147 RVA: 0x0053E789 File Offset: 0x0053C989
		public SPFileFragmentId(byte[] bytes)
			: base(bytes, SPFileFragmentId.MaxSize, true)
		{
		}

		// Token: 0x0600D384 RID: 54148 RVA: 0x0053E798 File Offset: 0x0053C998
		public SPFileFragmentId(SPFileFragmentId id)
			: this(id.m_bytes)
		{
		}

		// Token: 0x0600D385 RID: 54149 RVA: 0x0053E7A6 File Offset: 0x0053C9A6
		internal SPFileFragmentId(SqlDataReader dr, int offset)
			: this(BitConverter.GetBytes(dr.GetInt64(offset)))
		{
		}

		// Token: 0x0600D386 RID: 54150 RVA: 0x0053E7BA File Offset: 0x0053C9BA
		internal SPFileFragmentId(SqlParameter param)
			: this(BitConverter.GetBytes((long)param.Value))
		{
		}

		// Token: 0x0600D387 RID: 54151 RVA: 0x0053E7D2 File Offset: 0x0053C9D2
		internal static void BindToSqlCommand(SqlCommand cmd, string paramName, SPFileFragmentId fragmentId)
		{
			if (fragmentId == null)
			{
				cmd.Parameters.Add(paramName, SqlDbType.BigInt).Value = DBNull.Value;
				return;
			}
			cmd.Parameters.Add(paramName, SqlDbType.BigInt).Value = fragmentId.privateToInt64();
		}

		// Token: 0x0600D388 RID: 54152 RVA: 0x0053E812 File Offset: 0x0053CA12
		internal long privateToInt64()
		{
			return BitConverter.ToInt64(this.m_bytes, 0);
		}

		// Token: 0x04008634 RID: 34356
		public static int MaxSize = 8;
	}
}
