using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipUpgradeToO16Writer : RelationshipWriterBase
{
	private RelationshipWriterDenali relationshipWriterDenali;

	private RelationshipO16AMOWriterStrategy relationshipO16AMOWriterStrategy;

	public RelationshipUpgradeToO16Writer()
	{
		relationshipWriterDenali = new RelationshipWriterDenali();
		relationshipO16AMOWriterStrategy = new RelationshipO16AMOWriterStrategy();
	}

	public override Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2)
	{
		return relationshipWriterDenali.GetDefaultRelationship(column1, column2);
	}

	public override IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2)
	{
		return relationshipO16AMOWriterStrategy.GetPossibleRelationships(column1, column2);
	}

	public override IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship)
	{
		return relationshipO16AMOWriterStrategy.GetEditRelationshipOptions(relationship);
	}

	public override bool CanCreateRelationship(Relationship relationship, out string errorMessage)
	{
		if (!base.CanCreateRelationship(relationship, out errorMessage))
		{
			return false;
		}
		return relationshipO16AMOWriterStrategy.CanCreateRelationship(relationship, out errorMessage);
	}

	public override void CreateRelationship(Relationship relationship)
	{
		relationshipWriterDenali.CreateRelationship(relationship);
	}

	public override void DeleteRelationship(Relationship relationship)
	{
		relationshipWriterDenali.DeleteRelationship(relationship);
	}
}
