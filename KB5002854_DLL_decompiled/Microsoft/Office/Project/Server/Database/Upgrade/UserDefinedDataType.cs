using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Database.Shared;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class UserDefinedDataType : IDatabaseObject, IEquatable<IDatabaseObject>
{
	private HashSet<IDatabaseObject> _referencingEntitySet = new HashSet<IDatabaseObject>(DatabaseObjectEqualityComparer.Instance);

	public string Name { get; private set; }

	public string SchemaName { get; private set; }

	public string KeyName => SchemaName + "." + Name;

	public IEnumerable<IDatabaseObject> ReferencingEntities => _referencingEntitySet;

	public string DropScript => string.Format(CultureInfo.InvariantCulture, "DROP TYPE [{0}].[{1}];", new object[2] { SchemaName, Name });

	public string CreateScript { get; private set; }

	public DataType DataType { get; private set; }

	public NullableConstraint NullableConstraint { get; private set; }

	public static UserDefinedDataType CreateInstance(IUserDefinedDataTypeDefinition userDefinedDataType)
	{
		return new UserDefinedDataType(userDefinedDataType);
	}

	public static UserDefinedDataType CreateInstance(string schemaName, string typeName, bool isNullable, int maxLength, int precision, int scale, string datatypeSchemaName, string datatypeName)
	{
		return new UserDefinedDataType(schemaName, typeName, isNullable, maxLength, precision, scale, datatypeSchemaName, datatypeName);
	}

	private UserDefinedDataType(string schemaName, string typeName, bool isNullable, int maxLength, int precision, int scale, string datatypeSchemaName, string datatypeName)
	{
		SchemaName = schemaName;
		Name = typeName;
		NullableConstraint = new NullableConstraint(isNullable, null);
		DataType = DataType.CreateInstance(datatypeSchemaName, datatypeName, maxLength, precision, scale);
	}

	private UserDefinedDataType(IUserDefinedDataTypeDefinition userDefinedDataType)
	{
		Utility.GetNameParts(userDefinedDataType.Name, out var schemaName, out var objectName);
		Name = objectName;
		SchemaName = schemaName;
		DataType = DataType.CreateInstance(userDefinedDataType.DataType);
		CreateScript = userDefinedDataType.FullText;
		NullableConstraint = Constraint.CreateInstance(userDefinedDataType.NullableConstraint) as NullableConstraint;
	}

	public void AddReferencingEntity(IDatabaseObject databaseObject)
	{
		if (databaseObject == null)
		{
			throw new ArgumentNullException("databaseObject");
		}
		_referencingEntitySet.Add(databaseObject);
	}

	public bool Equals(UserDefinedDataType other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (KeyName != other.KeyName)
		{
			return false;
		}
		if (!DataType.Equals(other.DataType))
		{
			return false;
		}
		if (!NullableConstraint.Equals(other.NullableConstraint))
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		UserDefinedDataType other = obj as UserDefinedDataType;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int hashCode = KeyName.GetHashCode();
		hashCode ^= DataType.GetHashCode();
		return hashCode ^ NullableConstraint.GetHashCode();
	}

	public bool Equals(IDatabaseObject other)
	{
		UserDefinedDataType other2 = other as UserDefinedDataType;
		return Equals(other2);
	}
}
