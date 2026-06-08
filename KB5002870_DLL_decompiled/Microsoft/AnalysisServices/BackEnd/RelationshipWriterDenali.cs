using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipWriterDenali : RelationshipWriterBase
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
		if (!CanCreateRelationship(relationship, out var _))
		{
			relationship.Active = false;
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
		if (!column1.Table.Sandbox.Expose1200Features)
		{
			return GetPossibleDenaliRelationships(column1, column2);
		}
		return RelationshipO16BaseWriterStrategy.GetPossibleTMRelationships(column1, column2);
	}

	public override IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship)
	{
		if (relationship == null)
		{
			throw new ArgumentNullException("relationship");
		}
		if (!relationship.FromColumn.Table.Sandbox.Expose1200Features)
		{
			return GetEditDenaliRelationshipOptions(relationship);
		}
		return RelationshipO16BaseWriterStrategy.GetEditTMRelationshipOptions(relationship);
	}

	public override bool CanCreateRelationship(Relationship relationship, out string errorMessage)
	{
		if (!base.CanCreateRelationship(relationship, out errorMessage))
		{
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
		if (relationship.Active)
		{
			DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
			return sandbox.Relationships.CanCreateDirectRelationship(relationship.FromColumn.Table, relationship.ToColumn.Table, out errorMessage);
		}
		return true;
	}

	public override void CreateRelationship(Relationship relationship)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		RelationshipStrategyUtils.CheckRelationshipForCreation(relationship);
		if (relationship.ToEndMultiplicity == RelationshipEndMultiplicity.One)
		{
			DataModelingUtil.SetOneToOneWithKey(relationship.ToColumn, relationship.ToColumn.Table);
		}
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)relationship.ToColumn;
		if (!dataModelingColumnAmo.IsSetToUnique)
		{
			dataModelingColumnAmo.SetUniqueness(IsUnique: true);
		}
		AddAMORelationship(relationship);
		sandbox.Relationships.AddRelationshipToGraph(relationship);
		if (relationship.Active)
		{
			sandbox.Relationships.CreateDirectRelationship(relationship);
		}
		if (!DataModelingSandbox.IsCalledFromExcel)
		{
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
	}

	public override void DeleteRelationship(Relationship relationship)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		RelationshipStrategyUtils.CheckRelationshipForDeletion(relationship);
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		if (sandbox.Relationships.HaveDirectRelationship(relationship))
		{
			sandbox.Relationships.DeleteDirectRelationship(relationship);
		}
		RelationshipStrategyUtils.DeleteAMORelationship(relationship);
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

	private static Relationship AddAMORelationship(Relationship relationship)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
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
		RelationshipGraph.SetRelationshipEnd(val.FromRelationshipEnd, relationship.FromColumn, relationship.FromEndMultiplicity.Convert());
		RelationshipGraph.SetRelationshipEnd(val.ToRelationshipEnd, relationship.ToColumn, relationship.ToEndMultiplicity.Convert());
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)relationship.FromColumn.Table;
		dataModelingTableAmo.Dimension.Relationships.Add(val);
		dataModelingTableAmo.SandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.Dimension, (UpdateOptions)1);
		dataModelingTableAmo.SandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.SandboxImpl.Cube, (UpdateOptions)1);
		dataModelingTableAmo.Sandbox.RequireProcessRecalc();
		return val;
	}

	private IEnumerable<Relationship> GetPossibleDenaliRelationships(DataModelingColumn column1, DataModelingColumn column2)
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
			yield return new Relationship(column1, column2);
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
			yield return new Relationship(column2, column1);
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

	private IEnumerable<Relationship> GetEditDenaliRelationshipOptions(Relationship relationship)
	{
		DataModelingTable fromTable = relationship.FromColumn.Table;
		DataModelingTable toTable = relationship.ToColumn.Table;
		Relationship rel = relationship.Clone();
		rel.Active = !relationship.Active;
		string errorMsg;
		if (!rel.Active)
		{
			yield return rel;
		}
		else if (fromTable.Sandbox.Relationships.CanCreateDirectRelationship(fromTable, toTable, out errorMsg))
		{
			yield return rel;
		}
	}
}
