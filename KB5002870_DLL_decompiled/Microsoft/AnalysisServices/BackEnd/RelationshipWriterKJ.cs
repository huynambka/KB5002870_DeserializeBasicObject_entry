using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipWriterKJ : RelationshipWriterBase
{
	public override Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2)
	{
		if (column1 == null)
		{
			throw new ArgumentNullException("column1");
		}
		if (column2 == null)
		{
			throw new ArgumentNullException("column2");
		}
		if (!column1.IsUnique && !column2.IsUnique)
		{
			throw new StorageException(StorageSR.InvalidRelationship_ManyToManyNotSupported(column1.Table.Name, column1.Name, column2.Table.Name, column2.Name));
		}
		Relationship relationship = ((!column2.IsUnique) ? new Relationship(column2, column1) : new Relationship(column1, column2));
		relationship.Active = true;
		if (!CanCreateRelationship(relationship, out var errorMessage))
		{
			throw new StorageException(errorMessage);
		}
		return relationship;
	}

	public override IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2)
	{
		if (column1 == null)
		{
			throw new ArgumentNullException("column1");
		}
		if (column2 == null)
		{
			throw new ArgumentNullException("column2");
		}
		if (!column1.IsUnique && !column2.IsUnique)
		{
			yield break;
		}
		string errorMsg;
		if (column2.IsUnique)
		{
			Relationship relationship = new Relationship(column1, column2)
			{
				Active = true
			};
			if (CanCreateRelationship(relationship, out errorMsg))
			{
				yield return relationship;
			}
		}
		if (column1.IsUnique)
		{
			Relationship relationship2 = new Relationship(column2, column1)
			{
				Active = true
			};
			if (CanCreateRelationship(relationship2, out errorMsg))
			{
				yield return relationship2;
			}
		}
	}

	public override IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship)
	{
		if (relationship == null)
		{
			throw new ArgumentNullException("relationship");
		}
		yield break;
	}

	public override bool CanCreateRelationship(Relationship relationship, out string errorMessage)
	{
		if (!base.CanCreateRelationship(relationship, out errorMessage))
		{
			return false;
		}
		if (!relationship.Active)
		{
			errorMessage = StorageSR.InvalidRelationship_KJInactive;
			return false;
		}
		if (relationship.CrossFilterDirection != CrossFilterDirection.Single)
		{
			errorMessage = StorageSR.InvalidRelationship_CrossFilterDirectionBoth(relationship.FromColumn.Table.Name, relationship.FromColumn.Name, relationship.ToColumn.Table.Name, relationship.ToColumn.Name);
			return false;
		}
		if (relationship.FromEndMultiplicity != RelationshipEndMultiplicity.Many || relationship.ToEndMultiplicity != RelationshipEndMultiplicity.One)
		{
			errorMessage = StorageSR.InvalidRelationship_NotManyToOne(relationship.FromColumn.Table.Name, relationship.FromColumn.Name, relationship.ToColumn.Table.Name, relationship.ToColumn.Name);
			return false;
		}
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		return sandbox.Relationships.CanCreateDirectRelationship(relationship.FromColumn.Table, relationship.ToColumn.Table, out errorMessage);
	}

	public override void CreateRelationship(Relationship relationship)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		RelationshipStrategyUtils.CheckRelationshipForCreation(relationship);
		if (!relationship.Active)
		{
			throw new StorageException(StorageSR.InvalidRelationship_KJInactive);
		}
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)relationship.ToColumn;
		if (!dataModelingColumnAmo.IsSetToUnique)
		{
			dataModelingColumnAmo.SetUniqueness(IsUnique: true);
		}
		sandbox.Relationships.CreateDirectRelationship(relationship);
		sandbox.Relationships.AddRelationshipToGraph(relationship);
		sandbox.RegisterImpactCreate(new ObjectPath(new string[9]
		{
			"Relationships",
			"FromTable",
			relationship.FromColumn.Table.Name,
			"FromColumn",
			relationship.FromColumn.Name,
			"ToTable",
			relationship.ToColumn.Table.Name,
			"ToColumn",
			relationship.ToColumn.Name
		}));
	}

	public override void DeleteRelationship(Relationship relationship)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		RelationshipStrategyUtils.CheckRelationshipForDeletion(relationship);
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		sandbox.Relationships.DeleteDirectRelationship(relationship);
		sandbox.Relationships.RemoveRelationshipFromGraph(relationship);
		sandbox.Relationships.RestoreColumnUniqueness((DataModelingColumnAmo)relationship.ToColumn);
		sandbox.RegisterImpactDelete(new ObjectPath(new string[9]
		{
			"Relationships",
			"FromTable",
			relationship.FromColumn.Table.Name,
			"FromColumn",
			relationship.FromColumn.Name,
			"ToTable",
			relationship.ToColumn.Table.Name,
			"ToColumn",
			relationship.ToColumn.Name
		}));
	}
}
