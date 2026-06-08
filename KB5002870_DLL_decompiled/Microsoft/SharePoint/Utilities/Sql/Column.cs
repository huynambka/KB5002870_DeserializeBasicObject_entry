using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
public class Column
{
	private string m_name;

	private SqlDbType m_baseType;

	private CustomType m_custType;

	private int m_size;

	private bool m_nullable;

	private string m_defaultExp;

	private string m_defaultConstraintName;

	private bool m_hasDefaultExpression;

	private byte m_precision;

	private byte m_scale;

	internal string DefaultExpression => m_defaultExp;

	internal string DefaultConstraintName => m_defaultConstraintName;

	internal string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	internal bool Nullable => m_nullable;

	internal SqlDbType BaseType => m_baseType;

	internal int Size
	{
		get
		{
			return m_size;
		}
		set
		{
			m_size = value;
		}
	}

	internal byte Scale => m_scale;

	internal byte Precision => m_precision;

	internal bool HasDefaultExpression
	{
		get
		{
			if (!m_hasDefaultExpression)
			{
				return m_defaultExp != null;
			}
			return true;
		}
	}

	internal bool TvpNotCallableFromCSharp { get; set; }

	public Column(string name, SqlDbType baseType, int size, bool nullable, bool hasDefaultExpression)
		: this(name, baseType, size, nullable, null, null, 0, 0, hasDefaultExpression)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
	}

	public Column(string name, SqlDbType baseType, bool nullable, bool hasDefaultExpression, byte precision, byte scale)
		: this(name, baseType, 0, nullable, null, null, precision, scale, hasDefaultExpression)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
	}

	internal Column(string name, CustomType t, bool nullable)
		: this(name, t, nullable, null)
	{
	}

	internal Column(string name, SqlDbType t, bool nullable, string defaultExpression)
		: this(name, t, 0, nullable, defaultExpression, null)
	{
	}

	internal Column(string name, SqlDbType t, bool nullable, string defaultExpression, string defaultConstraintName)
		: this(name, t, 0, nullable, defaultExpression, defaultConstraintName, 0, 0, defaultExpression != null)
	{
	}

	internal Column(string name, SqlDbType t, bool nullable)
		: this(name, t, 0, nullable, null, null)
	{
	}

	internal Column(string name, SqlDbType t, int size, bool nullable)
		: this(name, t, size, nullable, null, null)
	{
	}

	internal Column(string name, CustomType custType, bool nullable, string defaultExpression)
		: this(name, custType.Type, custType.Size, nullable, defaultExpression, null)
	{
		m_custType = custType;
	}

	internal Column(string name, SqlDbType type, int size, bool nullable, string defaultExpression)
		: this(name, type, size, nullable, defaultExpression, null, 0, 0, defaultExpression != null)
	{
	}

	internal Column(string name, SqlDbType type, int size, bool nullable, string defaultExpression, string defaultConstraintName)
		: this(name, type, size, nullable, defaultExpression, defaultConstraintName, 0, 0, defaultExpression != null)
	{
	}

	internal Column(string name, SqlDbType type, int size, bool nullable, string defaultExpression, string defaultConstraintName, byte precision, byte scale, bool hasDefaultExpression)
	{
		m_name = name;
		m_baseType = type;
		m_nullable = nullable;
		m_defaultExp = defaultExpression;
		m_defaultConstraintName = defaultConstraintName;
		m_size = size;
		m_precision = precision;
		m_scale = scale;
		m_hasDefaultExpression = hasDefaultExpression;
		TvpNotCallableFromCSharp = false;
		SqlSchema.ValidateSqlDbType(type, size, precision, scale);
	}

	internal string GetTypeAsString()
	{
		if (m_custType == null)
		{
			return SqlSchema.SqlDbTypeToString(BaseType, Size, Precision, Scale);
		}
		return m_custType.Name;
	}

	internal virtual string ToStringWithNoNullNoDefault()
	{
		return "[" + Name + "] " + GetTypeAsString();
	}

	public override string ToString()
	{
		return ToStringWithNoNullNoDefault() + (m_nullable ? " NULL" : " NOT NULL") + ((m_defaultConstraintName != null) ? (" CONSTRAINT [" + m_defaultConstraintName + "] ") : "") + ((m_defaultExp != null) ? (" DEFAULT " + m_defaultExp) : "");
	}
}
