using System.Data;
using System.Globalization;

namespace Microsoft.SharePoint.Administration;

public struct SPColumnDefinition
{
	private string m_Name;

	private SqlDbType m_Type;

	private int m_Size;

	private bool m_IndexInASC;

	public string Name
	{
		get
		{
			return m_Name;
		}
		internal set
		{
			m_Name = value;
		}
	}

	public SqlDbType Type
	{
		get
		{
			return m_Type;
		}
		internal set
		{
			m_Type = value;
		}
	}

	public int Size
	{
		get
		{
			return m_Size;
		}
		internal set
		{
			m_Size = value;
		}
	}

	internal string TypeName
	{
		get
		{
			string text = Type.ToString();
			if (Size == -1)
			{
				return text + "(max)";
			}
			if (Size != 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2] { text, Size });
			}
			return text;
		}
	}

	internal bool IndexInASC => m_IndexInASC;

	public SPColumnDefinition(string name, SqlDbType type, int size)
		: this(name, type, size, indexInASC: true)
	{
	}

	public SPColumnDefinition(string name, SqlDbType type)
		: this(name, type, 0)
	{
	}

	internal SPColumnDefinition(string name, SqlDbType type, int size, bool indexInASC)
	{
		m_Name = name;
		m_Type = type;
		m_Size = size;
		m_IndexInASC = indexInASC;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is SPColumnDefinition sPColumnDefinition))
		{
			return false;
		}
		if (Name == sPColumnDefinition.Name && Type == sPColumnDefinition.Type)
		{
			return Size == sPColumnDefinition.Size;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { Name, TypeName });
	}
}
