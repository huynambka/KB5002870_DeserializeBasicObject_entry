using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileFragmentPartition : SPByteArray
{
	public static int MaxSize = 1;

	public SPFileFragmentPartition(byte[] bytes)
		: base(bytes, MaxSize, copy: true)
	{
	}

	public SPFileFragmentPartition(SPFileFragmentPartition part)
		: base(part.m_bytes, MaxSize, copy: true)
	{
	}

	internal SPFileFragmentPartition(SqlDataReader dr, int offset)
		: this(new byte[1] { dr.GetByte(offset) })
	{
	}

	internal static void BindToSqlCommand(SqlCommand cmd, string paramName, SPFileFragmentPartition part)
	{
		cmd.Parameters.Add(paramName, SqlDbType.TinyInt).Value = part.m_bytes[0];
	}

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
			int num = partitions[i].m_bytes[0];
			text = text2 + num;
		}
		return text;
	}

	internal byte privateToByte()
	{
		return m_bytes[0];
	}
}
