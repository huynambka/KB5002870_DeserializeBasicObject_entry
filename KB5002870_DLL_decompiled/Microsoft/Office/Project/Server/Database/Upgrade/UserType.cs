using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Database.Shared;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class UserType : IDatabaseObject, IEquatable<IDatabaseObject>
{
	private List<ColumnDefinition> _tableTypeColumnDefinitions = new List<ColumnDefinition>();

	private Dictionary<int, Constraint> _typeTableConstraints = new Dictionary<int, Constraint>();

	private int _typeTableConstraintCounter;

	private HashSet<IDatabaseObject> _referencingEntitySet = new HashSet<IDatabaseObject>();

	public IEnumerable<IDatabaseObject> ReferencingEntities => _referencingEntitySet;

	public IEnumerable<ColumnDefinition> TableTypeColumnDefinitions => _tableTypeColumnDefinitions;

	public IEnumerable<Constraint> TableConstraints => _typeTableConstraints.Values;

	public string SchemaName { get; private set; }

	public string Name { get; private set; }

	public string KeyName => SchemaName + "." + Name;

	public string Body { get; private set; }

	public string CreateScript => Body;

	public string DropScript => string.Format(CultureInfo.InvariantCulture, "DROP TYPE [{0}].[{1}];", new object[2] { SchemaName, Name });

	public UserType(string schemaName, string typeName, string body)
	{
		if (string.IsNullOrEmpty(schemaName))
		{
			SchemaName = "dbo";
		}
		else
		{
			SchemaName = schemaName;
		}
		Name = typeName;
		Body = body;
	}

	public static UserType CreateInstance(IUserDefinedTableTypeDefinition userType)
	{
		return new UserType(userType);
	}

	private UserType(IUserDefinedTableTypeDefinition userType)
	{
		Utility.GetNameParts(userType.Name, out var schemaName, out var objectName);
		SchemaName = schemaName;
		Name = objectName;
		Body = userType.FullText;
		foreach (IColumnDefinition columnDefinition in userType.ColumnDefinitions)
		{
			ColumnDefinition item = new ColumnDefinition(columnDefinition);
			_tableTypeColumnDefinitions.Add(item);
		}
		foreach (Constraint item2 in userType.TypeTableConstraints.Select((IConstraint constraint) => Constraint.CreateInstance(constraint)))
		{
			_typeTableConstraints.Add(_typeTableConstraintCounter++, item2);
		}
	}

	public bool Equals(UserType other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (SchemaName != other.SchemaName)
		{
			return false;
		}
		if (!TableTypeColumnDefinitions.SequenceEqual(other.TableTypeColumnDefinitions))
		{
			return false;
		}
		if (!PSUtility.SetEqual(TableConstraints, other.TableConstraints))
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		UserType other = obj as UserType;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int num = KeyName.GetHashCode();
		foreach (ColumnDefinition tableTypeColumnDefinition in _tableTypeColumnDefinitions)
		{
			num <<= 1;
			num ^= tableTypeColumnDefinition.GetHashCode();
		}
		foreach (KeyValuePair<int, Constraint> typeTableConstraint in _typeTableConstraints)
		{
			num ^= typeTableConstraint.Value.GetHashCode();
		}
		return num;
	}

	public void AddColumnDefinition(ColumnDefinition columnDefinition)
	{
		_tableTypeColumnDefinitions.Add(columnDefinition);
	}

	public void AddConstraint(string constraintType, int indexId, int indexType)
	{
		_typeTableConstraints.Add(indexId, Constraint.CreateInstance(constraintType, indexType));
	}

	public void AddConstraintColumn(int indexId, string constraintColumn, bool isAscending)
	{
		if (_typeTableConstraints.TryGetValue(indexId, out var value))
		{
			if (value is UniqueConstraint uniqueConstraint)
			{
				uniqueConstraint.AddColumn(constraintColumn, isAscending);
				return;
			}
			throw new InvalidOperationException("unknown constraint type in the set of table constraints: " + value);
		}
		throw new InvalidOperationException("no unique constraint corresponding to index id: " + indexId);
	}

	public void AddReferencingEntity(IDatabaseObject databaseObject)
	{
		if (databaseObject == null)
		{
			throw new ArgumentNullException("databaseObject");
		}
		_referencingEntitySet.Add(databaseObject);
	}

	public bool Equals(IDatabaseObject other)
	{
		UserType other2 = other as UserType;
		return Equals(other2);
	}
}
