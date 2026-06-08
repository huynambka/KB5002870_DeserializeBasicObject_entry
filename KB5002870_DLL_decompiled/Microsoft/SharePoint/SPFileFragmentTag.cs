using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileFragmentTag : SPByteArray
{
	public static int MaxSize = 40;

	public SPFileFragmentTag(byte[] bytes)
		: base(bytes, MaxSize, copy: true)
	{
	}

	public SPFileFragmentTag(SPFileFragmentTag tag)
		: base(tag.m_bytes, MaxSize, copy: true)
	{
	}

	internal SPFileFragmentTag(SqlDataReader dr, int offset)
		: this(dr.GetSqlBytes(offset).Buffer)
	{
	}

	internal static void BindToSqlCommand(SqlCommand cmd, string paramName, SPFileFragmentTag tag)
	{
		if (tag == null)
		{
			cmd.Parameters.Add(paramName, SqlDbType.VarBinary).Value = DBNull.Value;
		}
		else
		{
			cmd.Parameters.Add(paramName, SqlDbType.VarBinary).Value = tag.m_bytes;
		}
	}
}
