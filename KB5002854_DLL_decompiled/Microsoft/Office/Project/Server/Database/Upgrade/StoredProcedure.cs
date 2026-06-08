using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Database.Shared;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class StoredProcedure : IDatabaseObject, IEquatable<IDatabaseObject>
{
	private HashSet<IDatabaseObject> _referencingEntitySet = new HashSet<IDatabaseObject>();

	private HashSet<string> _referencingEntityNameSet = new HashSet<string>();

	private Dictionary<string, string> _parameters = new Dictionary<string, string>();

	public IEnumerable<IDatabaseObject> ReferencingEntities => _referencingEntitySet;

	public string SchemaName { get; private set; }

	public string Name { get; private set; }

	public string KeyName => SchemaName + "." + Name;

	public Dictionary<string, string> Parameters => _parameters;

	public string Body { get; private set; }

	public string NormalizedBody { get; private set; }

	public ProgrammabilityObjectType ObjectType { get; private set; }

	public string CreateScript => Body;

	public string DropScript
	{
		get
		{
			if (ObjectType == ProgrammabilityObjectType.StoredProcedure)
			{
				return string.Format(CultureInfo.InvariantCulture, "DROP PROCEDURE [{0}].[{1}];", new object[2] { SchemaName, Name });
			}
			if (ObjectType == ProgrammabilityObjectType.Function)
			{
				return string.Format(CultureInfo.InvariantCulture, "DROP FUNCTION [{0}].[{1}];", new object[2] { SchemaName, Name });
			}
			throw new InvalidOperationException("unknown programmability object type");
		}
	}

	public StoredProcedure(string schemaName, string storedProcedureName, string body, ProgrammabilityObjectType objectType)
	{
		Name = storedProcedureName;
		SchemaName = schemaName;
		Body = body.Trim();
		NormalizedBody = Utility.NormalizeWhiteSpaces(Body);
		ObjectType = objectType;
	}

	public bool Equals(StoredProcedure other)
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
		if (NormalizedBody != other.NormalizedBody)
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		StoredProcedure other = obj as StoredProcedure;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		return NormalizedBody.GetHashCode();
	}

	public void AddReferencingEntityNames(IEnumerable<string> referencingEntityNames)
	{
		if (referencingEntityNames == null)
		{
			return;
		}
		foreach (string referencingEntityName in referencingEntityNames)
		{
			_referencingEntityNameSet.Add(referencingEntityName);
		}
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
		StoredProcedure other2 = other as StoredProcedure;
		return Equals(other2);
	}
}
