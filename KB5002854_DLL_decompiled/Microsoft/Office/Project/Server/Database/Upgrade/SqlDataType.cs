using System;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class SqlDataType : ParameterizedDataType, IEquatable<SqlDataType>
{
	public string SqlDataTypeOption { get; private set; }

	public SqlDataType(string datatypeName, int maxLength)
		: base(datatypeName, maxLength)
	{
		SqlDataTypeOption = datatypeName;
	}

	public SqlDataType(string datatypeName, int precision, int scale)
		: base(datatypeName, precision, scale)
	{
		SqlDataTypeOption = datatypeName;
	}

	public SqlDataType(string datatypeName)
		: base(datatypeName)
	{
		SqlDataTypeOption = datatypeName;
	}

	public SqlDataType(ISqlDataType sqlDataType)
		: base(sqlDataType)
	{
		SqlDataTypeOption = sqlDataType.SqlDataTypeOption;
	}

	public bool Equals(SqlDataType other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (!SqlDataTypeOption.Equals(other.SqlDataTypeOption))
		{
			return false;
		}
		return Equals((ParameterizedDataType)other);
	}

	public override bool Equals(object obj)
	{
		SqlDataType other = obj as SqlDataType;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int hashCode = base.GetHashCode();
		return hashCode ^ SqlDataTypeOption.GetHashCode();
	}
}
