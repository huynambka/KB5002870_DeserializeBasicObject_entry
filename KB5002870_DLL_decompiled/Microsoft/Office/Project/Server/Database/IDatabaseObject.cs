using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IDatabaseObject : IEquatable<IDatabaseObject>
{
	string Name { get; }

	string KeyName { get; }

	IEnumerable<IDatabaseObject> ReferencingEntities { get; }

	string DropScript { get; }

	string CreateScript { get; }

	void AddReferencingEntity(IDatabaseObject databaseObject);

	new int GetHashCode();
}
