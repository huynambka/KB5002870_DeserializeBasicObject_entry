using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class RelationshipWriterBase : IRelationshipWriter, IWriter<ICollection<Relationship>, Relationship>
{
	public IRelationshipWriterStrategy Strategy { get; set; }

	public abstract Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2);

	public abstract IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2);

	public abstract IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship);

	public virtual bool CanCreateRelationship(Relationship relationship, out string errorMessage)
	{
		if (relationship == null)
		{
			throw new ArgumentNullException("relationship");
		}
		errorMessage = string.Empty;
		DataModelingColumn fromColumn = relationship.FromColumn;
		DataModelingColumn toColumn = relationship.ToColumn;
		if (relationship.FromEndMultiplicity == RelationshipEndMultiplicity.Many && relationship.ToEndMultiplicity == RelationshipEndMultiplicity.Many)
		{
			errorMessage = StorageSR.InvalidRelationship_ManyToManyNotSupported(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name);
			return false;
		}
		if (relationship.FromEndMultiplicity == RelationshipEndMultiplicity.One && relationship.ToEndMultiplicity == RelationshipEndMultiplicity.One && relationship.CrossFilterDirection == CrossFilterDirection.Single)
		{
			errorMessage = StorageSR.InvalidRelationship_SingleCrossFilterOnOneToOne(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name);
			return false;
		}
		if (relationship.FromEndMultiplicity == RelationshipEndMultiplicity.One && !relationship.FromColumn.IsUnique)
		{
			errorMessage = StorageSR.InvalidRelationship_OneEndNotUnique(fromColumn.Table.Name, fromColumn.Name);
			return false;
		}
		if (relationship.ToEndMultiplicity == RelationshipEndMultiplicity.One && !relationship.ToColumn.IsUnique)
		{
			errorMessage = StorageSR.InvalidRelationship_OneEndNotUnique(toColumn.Table.Name, toColumn.Name);
			return false;
		}
		if (fromColumn.Table.Sandbox.Relationships.GetRelationship(fromColumn, toColumn) != null || fromColumn.Table.Sandbox.Relationships.GetRelationship(toColumn, fromColumn) != null)
		{
			errorMessage = StorageSR.FailedToCreateRelationship_DuplicateRelationship(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name);
			return false;
		}
		DataModelingTable table = fromColumn.Table;
		DataModelingTable table2 = toColumn.Table;
		if (table == table2)
		{
			errorMessage = StorageSR.FailedToCreateRelationship_SelfReferential(fromColumn.Table.Name);
			return false;
		}
		return true;
	}

	public virtual bool CanEditRelationship(Relationship relationship, out string errorMessage)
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
		sandbox.Relationships.RemoveRelationshipFromGraph(relationship);
		try
		{
			return CanCreateRelationship(relationship, out errorMessage);
		}
		catch (StorageException ex)
		{
			errorMessage = ex.Message;
			return false;
		}
		finally
		{
			sandbox.Relationships.AddRelationshipToGraph(relationship);
		}
	}

	public abstract void CreateRelationship(Relationship relationship);

	public virtual void EditRelationship(Relationship relationship)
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
		DeleteRelationship(relationship);
		CreateRelationship(relationship);
	}

	public abstract void DeleteRelationship(Relationship relationship);

	public virtual void WriteToServer(ICollection<Relationship> objectCollection, DataModelingSandbox sandbox)
	{
		if (objectCollection == null)
		{
			return;
		}
		foreach (Relationship item in objectCollection)
		{
			CreateRelationship(item);
		}
	}
}
