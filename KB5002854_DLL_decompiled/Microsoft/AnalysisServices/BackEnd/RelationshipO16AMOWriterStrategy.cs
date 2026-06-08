using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class RelationshipO16AMOWriterStrategy : RelationshipO16BaseWriterStrategy
{
	protected override void CreateRelationshipInMetadata(Relationship relationship)
	{
		if (relationship.ToEndMultiplicity == RelationshipEndMultiplicity.One)
		{
			AddAMORelationship(relationship);
		}
		Relationship relationship2 = relationship.Clone();
		RelationshipO16BaseWriterStrategy.SwitchRelationshipEnds(relationship2);
		if (relationship2.ToEndMultiplicity == RelationshipEndMultiplicity.One)
		{
			AddAMORelationship(relationship2);
		}
	}

	protected override void DeleteRelationshipFromMetadata(Relationship relationship)
	{
		RelationshipStrategyUtils.DeleteAMORelationship(relationship);
		Relationship relationship2 = new Relationship(relationship.ToColumn, relationship.FromColumn);
		if (RelationshipGraph.RetrieveRelationshipObject(relationship2) != null)
		{
			RelationshipStrategyUtils.DeleteAMORelationship(relationship2);
		}
	}

	private static Relationship AddAMORelationship(Relationship relationship)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (relationship == null)
		{
			return null;
		}
		Relationship val = new Relationship();
		if (string.IsNullOrEmpty(relationship.ID))
		{
			relationship.ID = Guid.NewGuid().ToString();
		}
		val.ID = relationship.ID;
		val.ActiveState = (ActiveState)(relationship.Active ? 1 : 2);
		val.CrossFilterDirection = relationship.CrossFilterDirection.ConvertToAMO();
		val.DefinitionType = relationship.DefinitionType.Convert();
		RelationshipGraph.SetRelationshipEnd(val.FromRelationshipEnd, relationship.FromColumn, relationship.FromEndMultiplicity.Convert());
		RelationshipGraph.SetRelationshipEnd(val.ToRelationshipEnd, relationship.ToColumn, relationship.ToEndMultiplicity.Convert());
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)relationship.FromColumn.Table;
		dataModelingTableAmo.Dimension.Relationships.Add(val);
		dataModelingTableAmo.SandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.Dimension, (UpdateOptions)1);
		dataModelingTableAmo.SandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.SandboxImpl.Cube, (UpdateOptions)1);
		return val;
	}
}
