using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal static class RelationshipStrategyUtils
{
	internal static void CheckRelationshipForCreation(Relationship relationship)
	{
		CheckRelationshipForDuplication(relationship);
	}

	internal static void CheckRelationshipForDeletion(Relationship relationship)
	{
		if (relationship == null)
		{
			throw new ArgumentNullException("relationship");
		}
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		if (!sandbox.Relationships.ContainsRelationship(relationship.FromColumn, relationship.ToColumn))
		{
			throw new ArgumentException("relationship");
		}
	}

	internal static Relationship DeleteAMORelationship(Relationship relationship)
	{
		if (relationship == null)
		{
			return null;
		}
		Relationship val = RelationshipGraph.RetrieveRelationshipObject(relationship);
		if (val == null)
		{
			return null;
		}
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)relationship.FromColumn.Table;
		dataModelingTableAmo.Dimension.Relationships.Remove(val);
		dataModelingTableAmo.SandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.Dimension, (UpdateOptions)1);
		dataModelingTableAmo.SandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.SandboxImpl.Cube, (UpdateOptions)1);
		dataModelingTableAmo.Sandbox.RequireProcessRecalc();
		return val;
	}

	private static void CheckRelationshipForDuplication(Relationship relationship)
	{
		if (relationship == null)
		{
			throw new ArgumentNullException("relationship");
		}
		DataModelingColumn fromColumn = relationship.FromColumn;
		DataModelingColumn toColumn = relationship.ToColumn;
		if (fromColumn.Table.Sandbox.Relationships.GetRelationship(fromColumn, toColumn) != null || fromColumn.Table.Sandbox.Relationships.GetRelationship(toColumn, fromColumn) != null)
		{
			throw new StorageException(StorageSR.FailedToCreateRelationship_DuplicateRelationship(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
		}
	}
}
