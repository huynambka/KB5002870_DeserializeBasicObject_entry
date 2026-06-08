using System;
using System.Data;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPUsageColumnDefinition
{
	private string m_name;

	private SqlDbType m_type;

	private int m_length = -1;

	private int m_position;

	public string Name => m_name;

	public SqlDbType Type => m_type;

	public int Length => m_length;

	public int Position => m_position;

	public SPUsageColumnDefinition(string name, SqlDbType type, int length, int position)
	{
		if (string.IsNullOrEmpty(name))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7648221u, ULSCat.msoulscat_WSS_General, "name", typeof(ArgumentNullException));
		}
		m_name = name;
		m_type = type;
		m_length = length;
		m_position = position;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || typeof(string) != obj.GetType())
		{
			return false;
		}
		string strB = (string)obj;
		if (string.Compare(m_name, strB, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	public static bool operator ==(SPUsageColumnDefinition compare1, SPUsageColumnDefinition compare2)
	{
		if ((object)compare1 == null && (object)compare2 == null)
		{
			return true;
		}
		if (((object)compare1 == null && (object)compare2 != null) || ((object)compare1 != null && (object)compare2 == null))
		{
			return false;
		}
		return compare1.Equals(compare2.Name);
	}

	public static bool operator !=(SPUsageColumnDefinition compare1, SPUsageColumnDefinition compare2)
	{
		if ((object)compare1 == null && (object)compare2 == null)
		{
			return false;
		}
		if (((object)compare1 == null && (object)compare2 != null) || ((object)compare1 != null && (object)compare2 == null))
		{
			return true;
		}
		return !compare1.Equals(compare2.Name);
	}

	public override int GetHashCode()
	{
		return m_name.GetHashCode();
	}
}
