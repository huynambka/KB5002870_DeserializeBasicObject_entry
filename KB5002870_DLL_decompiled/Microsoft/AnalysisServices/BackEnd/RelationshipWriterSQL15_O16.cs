using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipWriterSQL15_O16 : RelationshipWriterBase
{
	public override Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2)
	{
		return base.Strategy.GetDefaultRelationship(column1, column2);
	}

	public override IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2)
	{
		return base.Strategy.GetPossibleRelationships(column1, column2);
	}

	public override IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship)
	{
		return base.Strategy.GetEditRelationshipOptions(relationship);
	}

	public override bool CanCreateRelationship(Relationship relationship, out string errorMessage)
	{
		if (!base.CanCreateRelationship(relationship, out errorMessage))
		{
			return false;
		}
		return base.Strategy.CanCreateRelationship(relationship, out errorMessage);
	}

	public override void CreateRelationship(Relationship relationship)
	{
		base.Strategy.CreateRelationship(relationship);
	}

	public override void DeleteRelationship(Relationship relationship)
	{
		base.Strategy.DeleteRelationship(relationship);
	}
}
