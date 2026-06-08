using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipCleaner : ICleaner<ICollection<Relationship>, Relationship>
{
	public void Clean(ICollection<Relationship> objectCollection, DataModelingSandboxAmo sandbox)
	{
		if (objectCollection == null)
		{
			throw new ArgumentNullException("objectCollection");
		}
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		foreach (Relationship item in objectCollection)
		{
			sandbox.Relationships.Writer.DeleteRelationship(item);
		}
	}
}
