using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.Database.Shared;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class View : IDatabaseObject, IEquatable<IDatabaseObject>
{
	private HashSet<IDatabaseObject> _referencingEntitySet = new HashSet<IDatabaseObject>();

	private HashSet<string> _referencingEntityNameSet = new HashSet<string>();

	public IEnumerable<IDatabaseObject> ReferencingEntities => _referencingEntitySet;

	public string SchemaName { get; private set; }

	public string Name { get; private set; }

	public string KeyName => SchemaName + "." + Name;

	public string Body { get; private set; }

	public string NormalizedBody { get; private set; }

	public string CreateScript => Body;

	public string DropScript => string.Format(CultureInfo.InvariantCulture, "DROP VIEW [{0}].[{1}];", new object[2] { SchemaName, Name });

	public View(string schemaName, string viewName, string body)
	{
		Name = viewName;
		SchemaName = schemaName;
		Body = body.Trim();
		NormalizedBody = Utility.NormalizeWhiteSpaces(Body);
	}

	public bool Equals(View other)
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
		View other = obj as View;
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
		View other2 = other as View;
		return Equals(other2);
	}
}
