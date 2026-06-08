using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public static class RelationshipManager
{
	public static bool CanCreateRelationship(RelationshipGraph relationshipGraph, Relationship relationship, out string errorMessage)
	{
		return relationshipGraph.CanCreateRelationship(relationship, out errorMessage);
	}

	public static void CreateRelationship(RelationshipGraph relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn, bool activate, CrossFilterDirection filterDirection, RelationshipEndMultiplicity fromEndMultiplicity, bool allowColumnReversal, out bool columnsReversed)
	{
		columnsReversed = false;
		if (IsRelationshipDirectionReversalRequired(toColumn))
		{
			if (!CanReverseRelationshipDirection(fromColumn))
			{
				throw new StorageException(StorageSR.InvalidRelationship_ManyToManyNotSupported(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
			}
			if (!allowColumnReversal)
			{
				throw new InvalidOperationException(StorageSR.InvalidRelationship_RelationshipReversalRequired(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
			}
			ReverseRelationshipDirection(ref fromColumn, ref toColumn);
			columnsReversed = true;
		}
		Relationship relationship = new Relationship(fromColumn, toColumn);
		relationship.FromEndMultiplicity = fromEndMultiplicity;
		relationship.CrossFilterDirection = filterDirection;
		relationship.Active = activate;
		if (RelationshipNeeds1200FeaturesEnabled(relationship) && !Are1200FeaturesEnabled(relationshipGraph))
		{
			if (relationship.CrossFilterDirection == CrossFilterDirection.Both)
			{
				throw new InvalidOperationException(StorageSR.InvalidRelationship_CrossFilterDirectionBoth(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
			}
			throw new InvalidOperationException(StorageSR.InvalidRelationship_OneToOneRequiresUpgrade);
		}
		if (!CanCreateRelationship(relationshipGraph, relationship, out var errorMessage))
		{
			throw new InvalidOperationException(errorMessage);
		}
		RelationshipGraph.CreateRelationships(new List<Relationship>(new Relationship[1] { relationship }));
	}

	public static Relationship GetRelationship(RelationshipGraph relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		return relationshipGraph.GetRelationship(fromColumn, toColumn);
	}

	public static CrossFilterDirection GetCrossFilterDirectionForRelationship(RelationshipGraph relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		Relationship relationship = GetRelationship(relationshipGraph, fromColumn, toColumn);
		if (relationship == null)
		{
			throw new ArgumentException(StorageSR.RelationshipNotFound(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
		}
		return relationship.CrossFilterDirection;
	}

	public static RelationshipEndMultiplicity GetFromEndMultiplicity(RelationshipGraph relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		Relationship relationship = GetRelationship(relationshipGraph, fromColumn, toColumn);
		if (relationship == null)
		{
			throw new ArgumentException(StorageSR.RelationshipNotFound(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
		}
		return relationship.FromEndMultiplicity;
	}

	public static void SetCrossFilterDirectionForRelationship(RelationshipGraph relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn, CrossFilterDirection crossFilterDirection)
	{
		Relationship relationship = GetRelationship(relationshipGraph, fromColumn, toColumn);
		if (relationship == null)
		{
			throw new ArgumentException(StorageSR.RelationshipNotFound(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
		}
		Relationship relationship2 = relationship.Clone();
		relationship2.CrossFilterDirection = crossFilterDirection;
		if (RelationshipNeeds1200FeaturesEnabled(relationship2) && !Are1200FeaturesEnabled(relationshipGraph))
		{
			throw new InvalidOperationException(StorageSR.InvalidRelationship_CrossFilterDirectionBoth(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
		}
		if (!CanEditRelationship(relationshipGraph, relationship2, out var errorMessage))
		{
			throw new InvalidOperationException(errorMessage);
		}
		relationshipGraph.ReplaceRelationship(relationship, relationship2);
	}

	public static void SetFromEndMultiplicity(RelationshipGraph relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn, RelationshipEndMultiplicity fromEndMultiplicity)
	{
		Relationship relationship = GetRelationship(relationshipGraph, fromColumn, toColumn);
		if (relationship == null)
		{
			throw new ArgumentException(StorageSR.RelationshipNotFound(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
		}
		Relationship relationship2 = relationship.Clone();
		relationship2.FromEndMultiplicity = fromEndMultiplicity;
		if (RelationshipNeeds1200FeaturesEnabled(relationship2) && !Are1200FeaturesEnabled(relationshipGraph))
		{
			throw new InvalidOperationException(StorageSR.InvalidRelationship_OneToOneRequiresUpgrade);
		}
		if (!CanEditRelationship(relationshipGraph, relationship2, out var errorMessage))
		{
			throw new InvalidOperationException(errorMessage);
		}
		relationshipGraph.ReplaceRelationship(relationship, relationship2);
	}

	public static bool CanEditRelationship(RelationshipGraph relationshipGraph, Relationship relationship, out string errorMessage)
	{
		return relationshipGraph.CanEditRelationship(relationship, out errorMessage);
	}

	private static bool RelationshipNeeds1200FeaturesEnabled(Relationship relationship)
	{
		if (relationship.CrossFilterDirection != CrossFilterDirection.Both)
		{
			return relationship.FromEndMultiplicity == relationship.ToEndMultiplicity;
		}
		return true;
	}

	private static bool Are1200FeaturesEnabled(RelationshipGraph relationshipGraph)
	{
		return relationshipGraph.Sandbox.DatabaseCompatibilityLevel >= 1200;
	}

	private static bool IsRelationshipDirectionReversalRequired(DataModelingColumn toColumn)
	{
		return !toColumn.IsUnique;
	}

	private static bool CanReverseRelationshipDirection(DataModelingColumn fromColumn)
	{
		return fromColumn.IsUnique;
	}

	private static void ReverseRelationshipDirection(ref DataModelingColumn fromColumn, ref DataModelingColumn toColumn)
	{
		DataModelingColumn dataModelingColumn = fromColumn;
		fromColumn = toColumn;
		toColumn = dataModelingColumn;
	}
}
