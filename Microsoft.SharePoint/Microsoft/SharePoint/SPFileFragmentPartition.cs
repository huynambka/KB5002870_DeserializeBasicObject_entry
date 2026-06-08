using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001473 RID: 5235
	internal class SPFileFragmentPartition : SPByteArray
	{
		// Token: 0x0600D38F RID: 54159 RVA: 0x0053E8A5 File Offset: 0x0053CAA5
		public SPFileFragmentPartition(byte[] bytes)
			: base(bytes, SPFileFragmentPartition.MaxSize, true)
		{
		}

		// Token: 0x0600D390 RID: 54160 RVA: 0x0053E8B4 File Offset: 0x0053CAB4
		public SPFileFragmentPartition(SPFileFragmentPartition part)
			: base(part.m_bytes, SPFileFragmentPartition.MaxSize, true)
		{
		}

		// Token: 0x0600D391 RID: 54161 RVA: 0x0053E8C8 File Offset: 0x0053CAC8
		internal SPFileFragmentPartition(SqlDataReader dr, int offset)
			: this(new byte[] { dr.GetByte(offset) })
		{
		}

		// Token: 0x0600D392 RID: 54162 RVA: 0x0053E8ED File Offset: 0x0053CAED
		internal static void BindToSqlCommand(SqlCommand cmd, string paramName, SPFileFragmentPartition part)
		{
			cmd.Parameters.Add(paramName, SqlDbType.TinyInt).Value = part.m_bytes[0];
		}

		// Token: 0x0600D393 RID: 54163 RVA: 0x0053E910 File Offset: 0x0053CB10
		internal static string ArrayToString(SPFileFragmentPartition[] partitions)
		{
			if (partitions == null || partitions.Length == 0)
			{
				throw SPUtility.GetStandardArgumentNullException("partitions");
			}
			string text = string.Empty;
			for (int i = 0; i < partitions.Length; i++)
			{
				if (i != 0)
				{
					text += ",";
				}
				string text2 = text;
				int num = (int)partitions[i].m_bytes[0];
				text = text2 + num.ToString();
			}
			return text;
		}

		// Token: 0x0600D394 RID: 54164 RVA: 0x0053E96D File Offset: 0x0053CB6D
		internal byte privateToByte()
		{
			return this.m_bytes[0];
		}

		// Token: 0x04008636 RID: 34358
		public static int MaxSize = 1;
	}
}
