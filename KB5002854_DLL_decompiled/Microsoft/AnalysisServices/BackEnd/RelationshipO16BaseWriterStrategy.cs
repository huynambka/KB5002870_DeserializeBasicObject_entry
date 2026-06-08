using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal abstract class RelationshipO16BaseWriterStrategy : IRelationshipWriterStrategy
{
	protected abstract void CreateRelationshipInMetadata(Relationship relationship);

	protected abstract void DeleteRelationshipFromMetadata(Relationship relationship);

	public bool CanCreateRelationship(Relationship relationship, out string errorMessage)
	{
		return CanCreateTMRelationship(relationship, out errorMessage);
	}

	public static bool CanCreateTMRelationship(Relationship relationship, out string errorMessage)
	{
		errorMessage = string.Empty;
		if (!relationship.Active)
		{
			return true;
		}
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		if (sandbox.Relationships.GetActiveRelationships(relationship.FromColumn.Table, relationship.ToColumn.Table).Count > 0 || sandbox.Relationships.GetActiveRelationships(relationship.ToColumn.Table, relationship.FromColumn.Table).Count > 0)
		{
			errorMessage = StorageSR.FailedToActivateRelationship_AnotherExists(relationship.FromColumn.Table.Name, relationship.ToColumn.Table.Name);
			return false;
		}
		if (relationship.CrossFilterDirection == CrossFilterDirection.Single)
		{
			return sandbox.Relationships.CanCreateDirectRelationship(relationship.FromColumn.Table, relationship.ToColumn.Table, out errorMessage);
		}
		if (!sandbox.Relationships.CanCreateDirectRelationship(relationship.FromColumn.Table, relationship.ToColumn.Table, out errorMessage))
		{
			return false;
		}
		return sandbox.Relationships.CanCreateOppositeRelationship(relationship.ToColumn.Table, relationship.FromColumn.Table, out errorMessage);
	}

	public Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2)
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
		bool flag = CanBeDateTimeToDateRelationshipOneWay(column1, column2);
		bool flag2 = CanBeDateTimeToDateRelationshipOneWay(column2, column1);
		Relationship relationship;
		if (column1.IsUnique && column2.IsUnique && !flag && !flag2)
		{
			relationship = new Relationship(column1, column2);
			relationship.Active = true;
			relationship.DefinitionType = RelationshipDefinitionType.Identity;
			relationship.CrossFilterDirection = CrossFilterDirection.Both;
			relationship.FromEndMultiplicity = RelationshipEndMultiplicity.One;
			relationship.ToEndMultiplicity = RelationshipEndMultiplicity.One;
		}
		else if (!flag && !flag2)
		{
			relationship = ((!column2.IsUnique) ? new Relationship(column2, column1) : new Relationship(column1, column2));
			relationship.Active = true;
			relationship.DefinitionType = RelationshipDefinitionType.Identity;
			relationship.CrossFilterDirection = CrossFilterDirection.Single;
		}
		else
		{
			relationship = ((!flag) ? new Relationship(column2, column1) : new Relationship(column1, column2));
			relationship.Active = true;
			relationship.DefinitionType = RelationshipDefinitionType.DatetimeToDate;
			relationship.CrossFilterDirection = CrossFilterDirection.Single;
		}
		if (relationship.Active)
		{
			if (relationship.CrossFilterDirection == CrossFilterDirection.Both && !CanCreateRelationship(relationship, out var errorMessage) && (relationship.FromEndMultiplicity != RelationshipEndMultiplicity.One || relationship.ToEndMultiplicity != RelationshipEndMultiplicity.One))
			{
				relationship.CrossFilterDirection = CrossFilterDirection.Single;
			}
			if (!CanCreateRelationship(relationship, out errorMessage))
			{
				relationship.Active = false;
				relationship.CrossFilterDirection = CrossFilterDirection.Single;
			}
		}
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		if (sandbox.IsTabularMetadata && ((DataModelingSandboxTabular)sandbox.Impl).DefaultRelationshipFilterDirection == CrossFilterDirection.Auto)
		{
			relationship.CrossFilterDirection = CrossFilterDirection.Auto;
		}
		return relationship;
	}

	public IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2)
	{
		return GetPossibleTMRelationships(column1, column2);
	}

	public static IEnumerable<Relationship> GetPossibleTMRelationships(DataModelingColumn column1, DataModelingColumn column2)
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
		try
		{
			bool[] array = new bool[2] { false, true };
			foreach (bool active in array)
			{
				string errorMsg;
				if (column1.IsUnique && column2.IsUnique)
				{
					Relationship relationship = new Relationship(column1, column2)
					{
						Active = active,
						CrossFilterDirection = CrossFilterDirection.Both,
						FromEndMultiplicity = RelationshipEndMultiplicity.One,
						ToEndMultiplicity = RelationshipEndMultiplicity.One,
						DefinitionType = RelationshipDefinitionType.Identity
					};
					if (CanCreateTMRelationship(relationship, out errorMsg))
					{
						yield return relationship;
					}
				}
				foreach (CrossFilterDirection direction in Enum.GetValues(typeof(CrossFilterDirection)))
				{
					if (column2.IsUnique)
					{
						Relationship relationship2 = new Relationship(column1, column2)
						{
							Active = active,
							CrossFilterDirection = direction
						};
						SetRelationshipDefinitionType(relationship2);
						if (CanCreateTMRelationship(relationship2, out errorMsg))
						{
							yield return relationship2;
						}
					}
					if (column1.IsUnique)
					{
						Relationship relationship2 = new Relationship(column2, column1)
						{
							Active = active,
							CrossFilterDirection = direction
						};
						SetRelationshipDefinitionType(relationship2);
						if (CanCreateTMRelationship(relationship2, out errorMsg))
						{
							yield return relationship2;
						}
					}
				}
			}
		}
		finally
		{
		}
	}

	public IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship)
	{
		return GetEditTMRelationshipOptions(relationship);
	}

	public static IEnumerable<Relationship> GetEditTMRelationshipOptions(Relationship relationship)
	{
		if (relationship == null)
		{
			throw new ArgumentNullException("relationship");
		}
		Relationship rel = relationship.Clone();
		rel.Active = !relationship.Active;
		yield return rel;
		if (relationship.FromColumn.IsUnique && relationship.ToColumn.IsUnique)
		{
			if (relationship.FromEndMultiplicity == RelationshipEndMultiplicity.One && relationship.ToEndMultiplicity == RelationshipEndMultiplicity.One)
			{
				rel = relationship.Clone();
				rel.FromEndMultiplicity = RelationshipEndMultiplicity.Many;
				yield return rel;
				rel = relationship.Clone();
				rel.ToEndMultiplicity = RelationshipEndMultiplicity.Many;
				yield return rel;
			}
			else if (relationship.FromEndMultiplicity == RelationshipEndMultiplicity.Many && relationship.CrossFilterDirection == CrossFilterDirection.Both)
			{
				rel = relationship.Clone();
				rel.FromEndMultiplicity = RelationshipEndMultiplicity.One;
				yield return rel;
			}
			else if (relationship.ToEndMultiplicity == RelationshipEndMultiplicity.Many && relationship.CrossFilterDirection == CrossFilterDirection.Both)
			{
				rel = relationship.Clone();
				rel.ToEndMultiplicity = RelationshipEndMultiplicity.One;
				yield return rel;
			}
		}
		if (relationship.FromEndMultiplicity != RelationshipEndMultiplicity.One || relationship.ToEndMultiplicity != RelationshipEndMultiplicity.One)
		{
			rel = relationship.Clone();
			rel.CrossFilterDirection = ((relationship.CrossFilterDirection == CrossFilterDirection.Single) ? CrossFilterDirection.Both : CrossFilterDirection.Single);
			yield return rel;
		}
	}

	public void CreateRelationship(Relationship relationship)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		RelationshipStrategyUtils.CheckRelationshipForCreation(relationship);
		Relationship relationship2 = relationship.Clone();
		SwitchRelationshipEnds(relationship2);
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		if (!sandbox.IsTabularMetadata)
		{
			if (relationship.ToEndMultiplicity == RelationshipEndMultiplicity.One)
			{
				DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)relationship.ToColumn;
				if (!dataModelingColumnAmo.IsSetToUnique)
				{
					dataModelingColumnAmo.SetUniqueness(IsUnique: true);
				}
			}
			if (relationship2.ToEndMultiplicity == RelationshipEndMultiplicity.One)
			{
				DataModelingColumnAmo dataModelingColumnAmo2 = (DataModelingColumnAmo)relationship2.ToColumn;
				if (!dataModelingColumnAmo2.IsSetToUnique)
				{
					dataModelingColumnAmo2.SetUniqueness(IsUnique: true);
				}
			}
		}
		else if (((DataModelingSandboxTabular)sandbox.Impl).DefaultRelationshipFilterDirection == CrossFilterDirection.Auto)
		{
			relationship.CrossFilterDirection = CrossFilterDirection.Auto;
		}
		CreateRelationshipInMetadata(relationship);
		sandbox.RequireProcessRecalc();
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

	public void DeleteRelationship(Relationship relationship)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		RelationshipStrategyUtils.CheckRelationshipForDeletion(relationship);
		DeleteRelationshipFromMetadata(relationship);
		DataModelingSandbox sandbox = relationship.FromColumn.Table.Sandbox;
		sandbox.Relationships.RemoveRelationshipFromGraph(relationship);
		if (!sandbox.IsTabularMetadata)
		{
			sandbox.Relationships.RestoreColumnUniqueness((DataModelingColumnAmo)relationship.FromColumn);
			sandbox.Relationships.RestoreColumnUniqueness((DataModelingColumnAmo)relationship.ToColumn);
		}
		sandbox.RequireProcessRecalc();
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

	protected static void SwitchRelationshipEnds(Relationship relationship)
	{
		RelationshipEndMultiplicity fromEndMultiplicity = relationship.FromEndMultiplicity;
		relationship.FromEndMultiplicity = relationship.ToEndMultiplicity;
		relationship.ToEndMultiplicity = fromEndMultiplicity;
		DataModelingColumn fromColumn = relationship.FromColumn;
		relationship.FromColumn = relationship.ToColumn;
		relationship.ToColumn = fromColumn;
	}

	private static void SetRelationshipDefinitionType(Relationship relationship)
	{
		if (CanBeDateTimeToDateRelationshipOneWay(relationship.FromColumn, relationship.ToColumn) && relationship.CrossFilterDirection == CrossFilterDirection.Single)
		{
			relationship.DefinitionType = RelationshipDefinitionType.DatetimeToDate;
		}
		else
		{
			relationship.DefinitionType = RelationshipDefinitionType.Identity;
		}
	}

	private static bool CanBeDateTimeToDateRelationshipOneWay(DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		if (!toColumn.IsDateTimeColumn() || !fromColumn.IsDateTimeColumn())
		{
			return false;
		}
		if (!toColumn.IsUnique)
		{
			return false;
		}
		if (!toColumn.HasTimeStamp())
		{
			return fromColumn.HasTimeStamp();
		}
		return false;
	}

	public virtual bool IsReferentialIntegrityAllowed(bool realTimeMode)
	{
		return false;
	}
}
