using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileFragmentId : SPByteArray
{
	public static int MaxSize = 8;

	public SPFileFragmentId(byte[] bytes)
		: base(bytes, MaxSize, copy: true)
	{
	}

	public SPFileFragmentId(SPFileFragmentId id)
		: this(id.m_bytes)
	{
	}

	internal SPFileFragmentId(SqlDataReader dr, int offset)
		: this(BitConverter.GetBytes(dr.GetInt64(offset)))
	{
	}

	internal SPFileFragmentId(SqlParameter param)
		: this(BitConverter.GetBytes((long)param.Value))
	{
	}

	internal static void BindToSqlCommand(SqlCommand cmd, string paramName, SPFileFragmentId fragmentId)
	{
		if (fragmentId == null)
		{
			cmd.Parameters.Add(paramName, SqlDbType.BigInt).Value = DBNull.Value;
		}
		else
		{
			cmd.Parameters.Add(paramName, SqlDbType.BigInt).Value = fragmentId.privateToInt64();
		}
	}

	internal long privateToInt64()
	{
		return BitConverter.ToInt64(m_bytes, 0);
	}
}
