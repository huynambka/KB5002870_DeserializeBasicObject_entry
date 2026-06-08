using System;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class DataType : IEquatable<DataType>
{
	public string Name { get; private set; }

	protected DataType(string datatypeName)
	{
		if (string.IsNullOrWhiteSpace(datatypeName))
		{
			throw new ArgumentException("datatypeName should not be null or whitespace", "datatypeName");
		}
		Name = datatypeName;
	}

	protected DataType(IDataType dataType)
	{
		Name = dataType.Name;
	}

	public static DataType CreateInstance(IDataType dataType)
	{
		if (dataType is IUserDataType userDataType)
		{
			return new UserDataType(userDataType);
		}
		if (dataType is ISqlDataType sqlDataType)
		{
			return new SqlDataType(sqlDataType);
		}
		throw new InvalidOperationException("unknown data type");
	}

	public static DataType CreateInstance(string datatypeSchemaName, string datatypeName, int maxLength, int precision, int scale)
	{
		if (string.IsNullOrWhiteSpace(datatypeSchemaName))
		{
			throw new ArgumentException("datatypeSchemaName should not be null or whitespace", "datatypeSchemaName");
		}
		if (string.IsNullOrWhiteSpace(datatypeName))
		{
			throw new ArgumentException("datatypeName should not be null or whitespace", "datatypeName");
		}
		if (datatypeSchemaName == "sys")
		{
			string text = datatypeName.ToLowerInvariant();
			switch (text)
			{
			case "uniqueidentifier":
			case "int":
			case "integer":
			case "tinyint":
			case "smallint":
			case "bigint":
			case "float":
			case "bit":
			case "ntext":
			case "text":
			case "datetime":
			case "image":
				return new SqlDataType(text);
			case "decimal":
				return new SqlDataType(text, precision, scale);
			case "char":
			case "varchar":
			case "binary":
			case "varbinary":
				return new SqlDataType(text, maxLength);
			case "nchar":
			case "nvarchar":
				if (maxLength != -1)
				{
					return new SqlDataType(text, maxLength / 2);
				}
				return new SqlDataType(text, maxLength);
			default:
				ULS.SendTraceTag(4261280u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.High, "unknown data type: {0}, throwing InvalidOperationException", datatypeName);
				throw new InvalidOperationException("unknown data type: " + datatypeName);
			}
		}
		return new UserDataType(datatypeSchemaName + "." + datatypeName);
	}

	public bool Equals(DataType other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (!Name.Equals(other.Name))
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		DataType other = obj as DataType;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}
}
