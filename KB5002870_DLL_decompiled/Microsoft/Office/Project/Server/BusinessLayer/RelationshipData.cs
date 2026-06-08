using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal struct RelationshipData
{
	public RelationshipType Relationship;

	public Guid ProjectID;

	public RelationshipData(Guid projectID, RelationshipType relationship)
	{
		Relationship = relationship;
		ProjectID = projectID;
	}
}
