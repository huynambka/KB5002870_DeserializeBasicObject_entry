using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database;

public class StatisticsDefinition : IDatabaseObject, IEquatable<IDatabaseObject>
{
	public string Name { get; private set; }

	public string FullText { get; private set; }

	public IEnumerable<string> ColumnIdentifiers { get; private set; }

	public string TargetObjectFullName { get; private set; }

	public string Filter { get; private set; }

	public bool NoRecompute { get; private set; }

	public bool AutoCreated { get; private set; }

	public string KeyName => TargetObjectFullName + "." + Name;

	public IEnumerable<IDatabaseObject> ReferencingEntities => new IDatabaseObject[0];

	public string DropScript => string.Format(CultureInfo.InvariantCulture, "DROP STATISTICS {0}.{1};", new object[2] { TargetObjectFullName, Name });

	public string CreateScript => FullText;

	public StatisticsDefinition(string name, string fullText, IEnumerable<string> columnIdentifiers, string targetObjectFullName, string filter, bool noRecompute = false, bool autoCreated = false)
	{
		Name = name;
		FullText = fullText;
		ColumnIdentifiers = columnIdentifiers;
		TargetObjectFullName = targetObjectFullName;
		Filter = filter;
		NoRecompute = noRecompute;
		AutoCreated = autoCreated;
	}

	public void AddReferencingEntity(IDatabaseObject databaseObject)
	{
		throw new InvalidOperationException();
	}

	public bool Equals(IDatabaseObject other)
	{
		return Equals(other as StatisticsDefinition);
	}

	public bool Equals(StatisticsDefinition other)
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
		if (!ColumnIdentifiers.SequenceEqual(other.ColumnIdentifiers))
		{
			return false;
		}
		if (TargetObjectFullName != other.TargetObjectFullName)
		{
			return false;
		}
		if ((Filter ?? string.Empty) != (other.Filter ?? string.Empty))
		{
			return false;
		}
		if (NoRecompute != other.NoRecompute)
		{
			return false;
		}
		if (AutoCreated != other.AutoCreated)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}
}
