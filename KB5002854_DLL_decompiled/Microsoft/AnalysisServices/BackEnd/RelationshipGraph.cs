using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.AnalysisServices.BackEnd.Telemetry;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipGraph
{
	private DataModelingSandbox sandbox;

	private IDataModelingRelationshipCollection relationshipGraph;

	internal IRelationshipReader Reader { get; set; }

	internal IRelationshipWriter Writer { get; set; }

	internal DataModelingSandbox Sandbox => sandbox;

	public ReadOnlyCollection<Relationship> RelationshipCollection
	{
		get
		{
			RefreshRelationshipGraph();
			List<Relationship> list = new List<Relationship>();
			list.AddRange(relationshipGraph);
			return new ReadOnlyCollection<Relationship>(list);
		}
	}

	public RelationshipGraph(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
		relationshipGraph = new DataModelingFilteredRelationshipCollection(sandbox.Filter);
	}

	public static void FilterOutConnectedMeasuresAndDimensions(DataModelingTable[] measureGroupTables, DataModelingTable[] dimensionTables, out DataModelingTable[] filteredMeasureGroupTables, out DataModelingTable[] filteredDimensionTables)
	{
		HashSet<DataModelingTable> hashSet = new HashSet<DataModelingTable>();
		HashSet<DataModelingTable> hashSet2 = new HashSet<DataModelingTable>();
		DataModelingSandbox dataModelingSandbox = measureGroupTables[0].Sandbox;
		foreach (DataModelingTable dataModelingTable in measureGroupTables)
		{
			HashSet<DataModelingTable> reachableTables = GetReachableTables(dataModelingSandbox.Relationships.relationshipGraph, dataModelingTable);
			reachableTables.IntersectWith(dimensionTables);
			if (reachableTables.Count < dimensionTables.Length)
			{
				hashSet2.Add(dataModelingTable);
			}
			foreach (DataModelingTable item in dimensionTables)
			{
				if (!reachableTables.Contains(item))
				{
					hashSet.Add(item);
				}
			}
		}
		filteredDimensionTables = hashSet.ToArray();
		filteredMeasureGroupTables = hashSet2.ToArray();
	}

	public static bool CheckRelationshipsToBeCreated(List<Relationship> relationshipList, bool ignoreExistingRelationships, bool requireActive, out Dictionary<Relationship, StorageException> result)
	{
		return CheckRelationshipsToBeCreated(relationshipList, ignoreExistingRelationships, requireActive, overrideExistingRelationships: false, out result);
	}

	public static bool CheckRelationshipsToBeCreated(List<Relationship> relationshipList, bool ignoreExistingRelationships, bool requireActive, bool overrideExistingRelationships, out Dictionary<Relationship, StorageException> result)
	{
		result = new Dictionary<Relationship, StorageException>();
		List<Relationship> list = new List<Relationship>();
		List<Relationship> list2 = new List<Relationship>();
		if (relationshipList == null || relationshipList.Count == 0)
		{
			return false;
		}
		DataModelingSandbox dataModelingSandbox = relationshipList[0].FromColumn.Table.Sandbox;
		IDataModelingRelationshipCollection dataModelingRelationshipCollection = dataModelingSandbox.Relationships.relationshipGraph;
		if (ignoreExistingRelationships)
		{
			dataModelingSandbox.Relationships.relationshipGraph = new DataModelingFilteredRelationshipCollection(dataModelingSandbox.Filter);
		}
		IRelationshipWriter writer = dataModelingSandbox.Relationships.Writer;
		try
		{
			foreach (Relationship relationship2 in relationshipList)
			{
				if (result.ContainsKey(relationship2))
				{
					continue;
				}
				if (requireActive)
				{
					relationship2.Active = true;
				}
				Relationship relationship = GetRelationship(dataModelingSandbox.Relationships.relationshipGraph, relationship2.FromColumn, relationship2.ToColumn);
				string errorMessage;
				if (overrideExistingRelationships && relationship != null && !relationship.Active)
				{
					RemoveRelationshipFromGraph(relationship, dataModelingSandbox.Relationships.relationshipGraph);
					if (!writer.CanCreateRelationship(relationship2, out errorMessage))
					{
						result.Add(relationship2, new StorageException(errorMessage));
						AddRelationshipToGraph(relationship, dataModelingSandbox.Relationships.relationshipGraph);
						continue;
					}
					list.Add(relationship);
				}
				else if (!writer.CanCreateRelationship(relationship2, out errorMessage))
				{
					result.Add(relationship2, new StorageException(errorMessage));
					continue;
				}
				AddRelationshipToGraph(relationship2, dataModelingSandbox.Relationships.relationshipGraph);
				list2.Add(relationship2);
				result.Add(relationship2, null);
			}
			if (!ignoreExistingRelationships)
			{
				foreach (Relationship item in list2)
				{
					RemoveRelationshipFromGraph(item, dataModelingSandbox.Relationships.relationshipGraph);
				}
				foreach (Relationship item2 in list)
				{
					AddRelationshipToGraph(item2, dataModelingSandbox.Relationships.relationshipGraph);
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
		finally
		{
			if (ignoreExistingRelationships)
			{
				dataModelingSandbox.Relationships.relationshipGraph = dataModelingRelationshipCollection;
			}
		}
	}

	public static bool ImportRelationships(List<Relationship> relationshipList)
	{
		return ImportRelationships(relationshipList, skipSync: false);
	}

	public static bool ImportRelationships(List<Relationship> relationshipList, bool skipSync)
	{
		if (relationshipList == null || relationshipList.Count == 0)
		{
			return false;
		}
		DataModelingSandbox dataModelingSandbox = relationshipList[0].FromColumn.Table.Sandbox;
		using SandboxTransaction sandboxTransaction = dataModelingSandbox.CreateTransaction(new SandboxTransactionProperties
		{
			UIRefreshBehavior = TransactionUIRefreshBehavior.Never,
			SkipNestedSynchronization = skipSync,
			RaiseEvents = false
		});
		CreateRelationships(relationshipList);
		sandboxTransaction.RequireSandboxRefresh();
		sandboxTransaction.Commit();
		return true;
	}

	private static bool CreateRelationships(List<Relationship> relationshipList, bool overrideExistingRelationships)
	{
		if (relationshipList == null || relationshipList.Count == 0)
		{
			return false;
		}
		try
		{
			DataModelingSandbox dataModelingSandbox = relationshipList[0].FromColumn.Table.Sandbox;
			IRelationshipWriter writer = dataModelingSandbox.Relationships.Writer;
			foreach (Relationship relationship2 in relationshipList)
			{
				string name = relationship2.Name;
				if (overrideExistingRelationships)
				{
					Relationship relationship = GetRelationship(dataModelingSandbox.Relationships.relationshipGraph, relationship2.FromColumn, relationship2.ToColumn);
					if (relationship != null && !relationship.Active)
					{
						name = relationship.Name;
						writer.DeleteRelationship(relationship);
					}
				}
				relationship2.Name = name;
				if (CanActivateRelationship(relationship2, dataModelingSandbox.Relationships.relationshipGraph, out var _, out var _))
				{
					relationship2.Active = true;
				}
				else
				{
					relationship2.Active = false;
				}
				if (!(dataModelingSandbox.Impl is DataModelingSandboxTabular))
				{
					HashSet<DataModelingTable> reachableTables = GetReachableTables(dataModelingSandbox.Relationships.relationshipGraph, relationship2.ToColumn.Table, ignoreInactiveRelationships: false);
					if (reachableTables != null && reachableTables.Contains(relationship2.FromColumn.Table))
					{
						continue;
					}
				}
				writer.CreateRelationship(relationship2);
			}
			return true;
		}
		catch (Exception innerException)
		{
			throw new StorageException(StorageSR.FailedToCreateRelationships, innerException);
		}
	}

	public static bool CreateOrOverrideRelationships(List<Relationship> relationshipList)
	{
		return CreateRelationships(relationshipList, overrideExistingRelationships: true);
	}

	public static bool CreateRelationships(List<Relationship> relationshipList)
	{
		return CreateRelationships(relationshipList, overrideExistingRelationships: false);
	}

	public static bool CreateRelationships(List<Relationship> relationshipList, SandboxUpdateOptions updateOptions)
	{
		if (relationshipList == null || relationshipList.Count == 0)
		{
			return false;
		}
		DataModelingSandbox dataModelingSandbox = relationshipList[0].FromColumn.Table.Sandbox;
		IRelationshipWriter writer = dataModelingSandbox.Relationships.Writer;
		foreach (Relationship relationship in relationshipList)
		{
			if (CanActivateRelationship(relationship, dataModelingSandbox.Relationships.relationshipGraph, out var _, out var _))
			{
				relationship.Active = true;
			}
			else
			{
				relationship.Active = false;
			}
			HashSet<DataModelingTable> reachableTables = GetReachableTables(dataModelingSandbox.Relationships.relationshipGraph, relationship.ToColumn.Table, ignoreInactiveRelationships: false);
			if (reachableTables == null || !reachableTables.Contains(relationship.FromColumn.Table))
			{
				writer.CreateRelationship(relationship);
			}
		}
		return true;
	}

	public float GetRIViolationPercentage(DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		return 0f;
	}

	public bool ContainsRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		return GetRelationship(relationshipGraph.Original, fromColumn, toColumn) != null;
	}

	public List<Relationship> DeleteRelationshipInvolving(ICollection<DataModelingColumn> columns)
	{
		List<Relationship> list = new List<Relationship>();
		if (columns == null || columns.Count == 0)
		{
			return list;
		}
		foreach (DataModelingColumn column in columns)
		{
			foreach (Relationship involvingRelationship in GetInvolvingRelationships(column))
			{
				list.Add(involvingRelationship);
			}
		}
		foreach (Relationship item in list)
		{
			Writer.DeleteRelationship(item);
		}
		return list;
	}

	public bool HasRelationshipInvolving(DataModelingColumn column)
	{
		foreach (Relationship item in RelationshipCollection)
		{
			if (item.FromColumn == column || item.ToColumn == column)
			{
				return true;
			}
		}
		return false;
	}

	public Relationship GetRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		return GetRelationship(relationshipGraph, fromColumn, toColumn);
	}

	public bool AreTablesConnected(DataModelingTable table1, DataModelingTable table2)
	{
		if (table1 == null)
		{
			throw new StorageException(null, new ArgumentNullException("table1"));
		}
		if (table2 == null)
		{
			throw new StorageException(null, new ArgumentNullException("table2"));
		}
		if (!GetReachableTables(relationshipGraph, table1).Contains(table2))
		{
			return GetReachableTables(relationshipGraph, table2).Contains(table1);
		}
		return true;
	}

	public Relationship AddRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn, bool createInactive, SandboxUpdateOptions updateOptions)
	{
		Relationship relationship = null;
		try
		{
			if (!CanCreateInactiveRelationship(relationshipGraph, fromColumn, toColumn, out var errorMessage))
			{
				throw new StorageException(errorMessage);
			}
			relationship = new Relationship(fromColumn, toColumn);
			AddRelationship(relationship, createInactive);
			return relationship;
		}
		catch
		{
			RefreshRelationshipGraph();
			throw;
		}
	}

	public Relationship EditRelationship(Relationship relationship, DataModelingColumn source, DataModelingColumn related, bool tryActivate, SandboxUpdateOptions updateOptions)
	{
		try
		{
			if (!CanCreateInactiveRelationship(relationshipGraph, source, related, out var errorMessage))
			{
				throw new StorageException(errorMessage);
			}
			Relationship relationship2 = new Relationship(source, related);
			relationship2.Active = false;
			ReplaceRelationship(relationship, relationship2);
			if (tryActivate && CanActivateRelationship(relationship2, out errorMessage))
			{
				relationship2.Active = true;
				EditRelationship(relationship2);
			}
			return relationship2;
		}
		catch
		{
			RefreshRelationshipGraph();
			throw;
		}
	}

	public Relationship EditRelationship(Relationship relationship, DataModelingColumn source, DataModelingColumn related, bool tryActivate, RelationshipEndMultiplicity fromEndMultiplicity, CrossFilterDirection crossFilterDirection, SandboxUpdateOptions updateOptions)
	{
		try
		{
			if ((relationship.FromColumn != source || relationship.ToColumn != related) && !CanCreateInactiveRelationship(relationshipGraph, source, related, out var errorMessage))
			{
				throw new StorageException(errorMessage);
			}
			Relationship relationship2 = new Relationship(source, related);
			relationship2.Active = false;
			relationship2.FromEndMultiplicity = fromEndMultiplicity;
			relationship2.CrossFilterDirection = crossFilterDirection;
			ReplaceRelationship(relationship, relationship2);
			if (tryActivate && CanActivateRelationship(relationship2, out errorMessage))
			{
				relationship2.Active = true;
				EditRelationship(relationship2);
			}
			return relationship2;
		}
		catch
		{
			RefreshRelationshipGraph();
			throw;
		}
	}

	public void ActivateDeactivateRelationships(List<Relationship> relationships, bool activate, SandboxUpdateOptions updateOptions)
	{
		try
		{
			List<Relationship> list = new List<Relationship>();
			foreach (Relationship relationship in relationships)
			{
				if (relationship.Active != activate)
				{
					if (activate && !CanActivateRelationship(relationship, out var errorMsg))
					{
						throw new StorageException(errorMsg);
					}
					relationship.Active = activate;
					list.Add(relationship);
				}
			}
			EditRelationships(relationships);
		}
		catch
		{
			RefreshRelationshipGraph();
			throw;
		}
	}

	public Relationship ImportRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		return ImportRelationship(fromColumn, toColumn, skipSync: false);
	}

	public Relationship ImportRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn, bool skipSync)
	{
		if (fromColumn == null || toColumn == null)
		{
			return null;
		}
		using SandboxTransaction sandboxTransaction = sandbox.CreateTransaction(new SandboxTransactionProperties
		{
			UIRefreshBehavior = TransactionUIRefreshBehavior.Never,
			SkipNestedSynchronization = skipSync,
			RaiseEvents = false
		});
		Relationship result = CreateRelationship(fromColumn, toColumn);
		sandboxTransaction.RequireSandboxRefresh();
		sandboxTransaction.Commit();
		return result;
	}

	public Relationship CreateRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		if (fromColumn == null)
		{
			throw new ArgumentNullException("fromColumn");
		}
		if (toColumn == null)
		{
			throw new ArgumentNullException("toColumn");
		}
		Relationship defaultRelationship = GetDefaultRelationship(fromColumn, toColumn);
		CreateRelationship(defaultRelationship);
		return defaultRelationship;
	}

	public void ReplaceRelationship(Relationship oldRelationship, Relationship newRelationship)
	{
		if (oldRelationship == null)
		{
			throw new ArgumentNullException("oldRelationship");
		}
		if (newRelationship == null)
		{
			throw new ArgumentNullException("newRelationship");
		}
		try
		{
			string errorMessage = string.Empty;
			Writer.DeleteRelationship(oldRelationship);
			if (!Writer.CanCreateRelationship(newRelationship, out errorMessage))
			{
				throw new StorageException(errorMessage);
			}
			Writer.CreateRelationship(newRelationship);
		}
		catch
		{
			RefreshRelationshipGraph();
			throw;
		}
	}

	public void EditRelationship(Relationship relationship)
	{
		try
		{
			string errorMessage = string.Empty;
			if (!Writer.CanEditRelationship(relationship, out errorMessage))
			{
				throw new StorageException(errorMessage);
			}
			Writer.EditRelationship(relationship);
		}
		catch
		{
			RefreshRelationshipGraph();
			throw;
		}
	}

	public void EditRelationships(List<Relationship> relationships)
	{
		try
		{
			foreach (Relationship relationship in relationships)
			{
				EditRelationship(relationship);
			}
		}
		catch
		{
			RefreshRelationshipGraph();
			throw;
		}
	}

	public bool DeleteRelationship(Relationship relationship)
	{
		DataModelingColumn fromColumn = relationship.FromColumn;
		DataModelingColumn toColumn = relationship.ToColumn;
		try
		{
			Writer.DeleteRelationship(relationship);
		}
		catch (Exception innerException)
		{
			RefreshRelationshipGraph();
			throw new StorageException(StorageSR.FailToDeleteRelationship(fromColumn.Name, toColumn.Name), innerException);
		}
		return true;
	}

	public void DeleteRelationshipsInTable(string tableName)
	{
		List<Relationship> list = new List<Relationship>();
		foreach (Relationship item in relationshipGraph.Original)
		{
			if (tableName == item.FromColumn.Table.Name || tableName == item.ToColumn.Table.Name)
			{
				list.Add(item);
			}
		}
		foreach (Relationship item2 in list)
		{
			DeleteRelationship(item2);
		}
	}

	public bool DeleteRelationship(Relationship relationship, SandboxUpdateOptions updateOptions)
	{
		return DeleteRelationship(relationship);
	}

	public ICollection<string> GetAncestorTables(string tableId)
	{
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableId);
		if (tableByID == null)
		{
			return null;
		}
		ICollection<string> collection = new List<string>();
		HashSet<DataModelingTable> ancestorTables = GetAncestorTables(relationshipGraph, tableByID);
		foreach (DataModelingTable item in ancestorTables)
		{
			collection.Add(item.Id);
		}
		return collection;
	}

	public ICollection<string> GetDescendantTables(string tableId)
	{
		DataModelingTable tableByID = sandbox.Tables.GetTableByID(tableId);
		if (tableByID == null)
		{
			return null;
		}
		ICollection<string> collection = new List<string>();
		HashSet<DataModelingTable> reachableTables = GetReachableTables(relationshipGraph, tableByID);
		reachableTables.Remove(tableByID);
		foreach (DataModelingTable item in reachableTables)
		{
			collection.Add(item.Id);
		}
		return collection;
	}

	public static void RefreshAfterRelationshipChange(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		sandbox.RefreshDatabase();
		if (DataModelingSandbox.IsCalledFromExcel)
		{
			sandbox.Refresh();
		}
		else
		{
			sandbox.Refresh(refreshMeasures: false);
		}
	}

	public static Relationship RefreshRelationship(Relationship relationship)
	{
		if (relationship == null || relationship.FromColumn == null || relationship.FromColumn.Table == null || relationship.ToColumn == null || relationship.ToColumn.Table == null)
		{
			throw new ArgumentNullException("relationship");
		}
		DataModelingSandbox dataModelingSandbox = relationship.FromColumn.Table.Sandbox;
		DataModelingTable tableByID = dataModelingSandbox.Tables.GetTableByID(relationship.FromColumn.Table.Id);
		DataModelingTable tableByID2 = dataModelingSandbox.Tables.GetTableByID(relationship.ToColumn.Table.Id);
		return new Relationship(tableByID.Columns.GetByID(relationship.FromColumn.Id), tableByID2.Columns.GetByID(relationship.ToColumn.Id));
	}

	public bool CanActivateRelationship(Relationship relationship, out StorageSRData errorMsg)
	{
		errorMsg = null;
		DataModelingTable multiplePathFromTable;
		DataModelingTable multiplePathToTable;
		bool flag = CanActivateRelationship(relationship, relationshipGraph, out multiplePathFromTable, out multiplePathToTable);
		if (!flag)
		{
			if (multiplePathFromTable == multiplePathToTable)
			{
				errorMsg = new StorageSRData(StorageSR.DuplicatePath);
			}
			else
			{
				errorMsg = new StorageSRData(StorageSR.FailedToActivateRelationship_MultiplePath(multiplePathFromTable.Name, multiplePathToTable.Name, DataModelingSandbox.ApplicationVersion));
			}
		}
		return flag;
	}

	public bool CanActivateRelationship(Relationship relationship, out DataModelingTable multiplePathFromTable, out DataModelingTable multiplePathToTable)
	{
		return CanActivateRelationship(relationship, relationshipGraph, out multiplePathFromTable, out multiplePathToTable);
	}

	public bool CanCreateRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn, out string errorMsg)
	{
		Relationship relationship = new Relationship(fromColumn, toColumn);
		return Writer.CanCreateRelationship(relationship, out errorMsg);
	}

	public bool CanCreateRelationship(Relationship relationship, out string errorMsg)
	{
		return Writer.CanCreateRelationship(relationship, out errorMsg);
	}

	public bool CanEditRelationship(Relationship relationship, out string errorMessage)
	{
		return Writer.CanEditRelationship(relationship, out errorMessage);
	}

	public bool CanCreateRelationship(DataModelingColumn fromColumn, DataModelingColumn toColumn, out StorageSRData errorMsg)
	{
		return CanCreateInactiveRelationship(relationshipGraph, fromColumn, toColumn, out errorMsg);
	}

	public bool IsToColumnInAnyRelationship(DataModelingColumn columnToCheck)
	{
		return IsToColumnInAnyRelationship(relationshipGraph, columnToCheck);
	}

	public static bool ValidateIndirectRelationships(DataModelingSandbox sandbox)
	{
		ICollection<IndirectRelationship> missingIndirectRelationships = GetMissingIndirectRelationships(sandbox);
		return missingIndirectRelationships.Count == 0;
	}

	public Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2)
	{
		return Writer.GetDefaultRelationship(column1, column2);
	}

	public IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2)
	{
		return Writer.GetPossibleRelationships(column1, column2);
	}

	public IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship)
	{
		return Writer.GetEditRelationshipOptions(relationship);
	}

	public void CreateRelationship(Relationship relationship)
	{
		Writer.CreateRelationship(relationship);
	}

	public bool FindCycle(Relationship newRelationship)
	{
		HashSet<DataModelingTable> hashSet = new HashSet<DataModelingTable>();
		Queue<DataModelingTable> queue = new Queue<DataModelingTable>();
		queue.Enqueue(newRelationship.ToColumn.Table);
		while (queue.Count != 0)
		{
			DataModelingTable dataModelingTable = queue.Dequeue();
			hashSet.Add(dataModelingTable);
			foreach (Relationship item in relationshipGraph.Original.GetRelationshipsFromTable(dataModelingTable))
			{
				DataModelingColumn toColumn = item.ToColumn;
				if (toColumn.Table == newRelationship.FromColumn.Table)
				{
					return true;
				}
				if (!hashSet.Contains(toColumn.Table) && !queue.Contains(toColumn.Table))
				{
					queue.Enqueue(toColumn.Table);
				}
			}
		}
		return false;
	}

	public void RefreshRelationshipGraph()
	{
		relationshipGraph = new DataModelingFilteredRelationshipCollection(sandbox.Filter);
		foreach (Relationship item in Reader.ReadFromServer(null, sandbox))
		{
			AddRelationshipToGraph(item);
		}
	}

	private bool CanCreateDirectRelationship(DataModelingTable fromTable, DataModelingTable toTable, bool secondDirectionOfBidirectionalRelationship, out string errorMsg)
	{
		errorMsg = string.Empty;
		DataModelingTable multiplePathFromTable;
		DataModelingTable multiplePathToTable;
		bool flag = CanCreateDirectRelationship(fromTable, toTable, relationshipGraph, out multiplePathFromTable, out multiplePathToTable);
		if (!flag)
		{
			if (multiplePathFromTable == multiplePathToTable)
			{
				errorMsg = StorageSR.DuplicatePath;
			}
			else if (secondDirectionOfBidirectionalRelationship)
			{
				errorMsg = StorageSR.FailedToCreateRelationship_MultiplePathDueToBidirectional(multiplePathFromTable.Name, multiplePathToTable.Name, DataModelingSandbox.ApplicationVersion);
			}
			else
			{
				errorMsg = StorageSR.FailedToCreateRelationship_MultiplePath(multiplePathFromTable.Name, multiplePathToTable.Name, DataModelingSandbox.ApplicationVersion);
			}
		}
		return flag;
	}

	internal bool CanCreateDirectRelationship(DataModelingTable fromTable, DataModelingTable toTable, out string errorMsg)
	{
		return CanCreateDirectRelationship(fromTable, toTable, secondDirectionOfBidirectionalRelationship: false, out errorMsg);
	}

	internal bool CanCreateOppositeRelationship(DataModelingTable fromTable, DataModelingTable toTable, out string errorMsg)
	{
		return CanCreateDirectRelationship(fromTable, toTable, secondDirectionOfBidirectionalRelationship: true, out errorMsg);
	}

	internal void CreateDirectRelationship(Relationship relationship)
	{
		CreateDirectRelationshipInternal(relationship, relationshipGraph);
	}

	internal bool HaveDirectRelationship(Relationship relationship)
	{
		return GetReferenceMeasureGroupDimension((DataModelingTableAmo)relationship.FromColumn.Table, relationship, (ReferenceDimensionMaterialization)0) != null;
	}

	internal void DeleteDirectRelationship(Relationship relationship)
	{
		List<IndirectRelationship> indirectRelationshipList = GetIndirectRelationshipList(relationship, relationshipGraph);
		if (indirectRelationshipList != null)
		{
			foreach (IndirectRelationship item in indirectRelationshipList)
			{
				DeleteIndirectMeasureGroupRelationship((DataModelingTableAmo)item.table, item.relationship);
			}
		}
		DeleteDirectMeasureGroupRelationship(relationship);
		relationship.FromColumn.Table.Sandbox.RequireProcessRecalc();
	}

	internal static IEnumerable<Relationship> GetRelationshipsFromDimension(DataModelingSandbox sandbox)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		List<Relationship> list = new List<Relationship>();
		if (sandbox.Tables != null && sandbox.Tables.Count > 0)
		{
			foreach (DataModelingTableAmo table in sandbox.Tables)
			{
				foreach (Relationship item in (ModelComponentCollection)table.Dimension.Relationships)
				{
					Relationship val = item;
					DataModelingTable tableByID = sandbox.Tables.GetTableByID(val.ToRelationshipEnd.DimensionID);
					if (val.FromRelationshipEnd.DimensionID != ((NamedComponent)table.Dimension).ID || tableByID == null)
					{
						throw new StorageException(StorageSR.NotIMBISandbox);
					}
					RelationshipEndAttribute val2 = null;
					RelationshipEndAttribute val3 = null;
					if (((ModelComponentCollection)val.FromRelationshipEnd.Attributes).Count > 0)
					{
						val2 = val.FromRelationshipEnd.Attributes[0];
					}
					if (((ModelComponentCollection)val.ToRelationshipEnd.Attributes).Count > 0)
					{
						val3 = val.ToRelationshipEnd.Attributes[0];
					}
					if (val2 == null || val3 == null)
					{
						throw new StorageException(StorageSR.NotIMBISandbox);
					}
					DataModelingColumn byID = table.Columns.GetByID(val2.AttributeID);
					DataModelingColumn byID2 = tableByID.Columns.GetByID(val3.AttributeID);
					if (byID == null || byID2 == null)
					{
						throw new StorageException(StorageSR.NotIMBISandbox);
					}
					Relationship relationship = new Relationship(byID, byID2);
					relationship.ID = val.ID;
					list.Add(relationship);
				}
			}
		}
		return list;
	}

	internal static IEnumerable<Relationship> GetRelationshipsFromMeasureGroup(DataModelingSandbox sandbox)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		List<Relationship> list = new List<Relationship>();
		if (sandbox.Tables != null && sandbox.Tables.Count > 0)
		{
			foreach (DataModelingTableAmo table in sandbox.Tables)
			{
				CubeDimension cubeDimension = table.CubeDimension;
				foreach (MeasureGroupDimension item in (ModelComponentCollection)table.MeasureGroup.Dimensions)
				{
					MeasureGroupDimension val = item;
					ReferenceMeasureGroupDimension val2 = (ReferenceMeasureGroupDimension)(object)((val is ReferenceMeasureGroupDimension) ? val : null);
					if (val2 == null || (int)val2.Materialization != 0 || !(val2.IntermediateCubeDimensionID == ((NamedComponent)cubeDimension).ID))
					{
						continue;
					}
					DataModelingColumn fromColumn = table.Columns[((NamedComponent)val2.IntermediateGranularityAttribute.Attribute).Name];
					CubeDimension cubeDimension2 = ((MeasureGroupDimension)val2).CubeDimension;
					DataModelingTable dataModelingTable = sandbox.Tables[((NamedComponent)cubeDimension2).Name];
					DimensionAttribute val3 = null;
					foreach (MeasureGroupAttribute item2 in (ModelComponentCollection)((RegularMeasureGroupDimension)val2).Attributes)
					{
						MeasureGroupAttribute val4 = item2;
						if ((int)val4.Type == 1)
						{
							if (val3 != null)
							{
								throw new StorageException(StorageSR.NotIMBISandbox);
							}
							val3 = val4.Attribute;
						}
					}
					if (val3 == null)
					{
						throw new StorageException(StorageSR.NotIMBISandbox);
					}
					DataModelingColumn toColumn = dataModelingTable.Columns[((NamedComponent)val3).Name];
					Relationship relationship = new Relationship(fromColumn, toColumn);
					relationship.Active = true;
					list.Add(relationship);
				}
			}
		}
		return list;
	}

	internal static Relationship RetrieveRelationshipObject(Relationship relationship)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)relationship.FromColumn.Table;
		if (!string.IsNullOrEmpty(relationship.ID) && dataModelingTableAmo.Dimension.Relationships.Contains(relationship.ID))
		{
			return dataModelingTableAmo.Dimension.Relationships[relationship.ID];
		}
		foreach (Relationship item in (ModelComponentCollection)dataModelingTableAmo.Dimension.Relationships)
		{
			Relationship val = item;
			if (string.CompareOrdinal(val.FromRelationshipEnd.DimensionID, relationship.FromColumn.Table.Id) == 0 && ((ModelComponentCollection)val.FromRelationshipEnd.Attributes).Count == 1 && string.CompareOrdinal(val.FromRelationshipEnd.Attributes[0].AttributeID, relationship.FromColumn.Id) == 0 && string.CompareOrdinal(val.ToRelationshipEnd.DimensionID, relationship.ToColumn.Table.Id) == 0 && ((ModelComponentCollection)val.ToRelationshipEnd.Attributes).Count == 1 && string.CompareOrdinal(val.ToRelationshipEnd.Attributes[0].AttributeID, relationship.ToColumn.Id) == 0)
			{
				return val;
			}
		}
		return null;
	}

	public static void FixMissingIndirectRelationships(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		if (sandbox.IsTabularMetadata)
		{
			throw new TabularNotSupportedException();
		}
		ICollection<IndirectRelationship> missingIndirectRelationships = GetMissingIndirectRelationships(sandbox);
		if (missingIndirectRelationships.Count <= 0)
		{
			return;
		}
		SandboxTransactionProperties sandboxTransactionProperties = new SandboxTransactionProperties();
		sandboxTransactionProperties.Cancellability = TransactionCancellability.Never;
		sandboxTransactionProperties.UIRefreshBehavior = TransactionUIRefreshBehavior.Never;
		sandboxTransactionProperties.MaskOperations = TransactionMaskedOperations.All;
		sandboxTransactionProperties.RecalcBehavior = TransactionRecalcBehavior.AlwaysRecalc;
		using SandboxTransaction sandboxTransaction = sandbox.CreateTransaction(sandboxTransactionProperties);
		foreach (IndirectRelationship item in missingIndirectRelationships)
		{
			CreateIndirectMeasureGroupRelationship((DataModelingTableAmo)item.table, item.relationship);
		}
		sandboxTransaction.Commit();
	}

	internal static void SetRelationshipEnd(RelationshipEnd relationshipEnd, DataModelingColumn column, Multiplicity multiplicity)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		relationshipEnd.DimensionID = column.Table.Id;
		relationshipEnd.Attributes.Add(new RelationshipEndAttribute(column.Id));
		relationshipEnd.Role = string.Empty;
		relationshipEnd.Multiplicity = multiplicity;
	}

	internal static Relationship GetRelationship(IEnumerable<KeyValuePair<DataModelingTable, List<Relationship>>> relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		return GetRelationship(relationshipGraph.ToDictionary((KeyValuePair<DataModelingTable, List<Relationship>> e) => e.Key, (KeyValuePair<DataModelingTable, List<Relationship>> e) => e.Value), fromColumn, toColumn);
	}

	internal void AddRelationshipToGraph(Relationship relationship)
	{
		AddRelationshipToGraph(relationship, relationshipGraph);
	}

	public void RemoveRelationshipFromGraph(Relationship relationship)
	{
		RemoveRelationshipFromGraph(relationship, relationshipGraph);
	}

	internal void RestoreColumnUniqueness(DataModelingColumnAmo column)
	{
		if (column == null || !column.IsSetToUnique || column.IsPrimaryKey || column.IsRowNumber)
		{
			return;
		}
		foreach (Relationship involvingRelationship in GetInvolvingRelationships(column))
		{
			if ((involvingRelationship.FromEndMultiplicity == RelationshipEndMultiplicity.One && involvingRelationship.FromColumn == column) || (involvingRelationship.ToEndMultiplicity == RelationshipEndMultiplicity.One && involvingRelationship.ToColumn == column))
			{
				return;
			}
		}
		column.SetUniqueness(IsUnique: false);
	}

	private static bool CanCreateInactiveRelationship(IDataModelingRelationshipCollection relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn, out StorageSRData errorMessage)
	{
		errorMessage = null;
		if (GetRelationship(relationshipGraph.Original, fromColumn, toColumn) != null)
		{
			errorMessage = new StorageSRData(StorageSR.FailedToCreateRelationship_DuplicateRelationship(fromColumn.Table.Name, fromColumn.Name, toColumn.Table.Name, toColumn.Name));
			return false;
		}
		DataModelingTable table = fromColumn.Table;
		DataModelingTable table2 = toColumn.Table;
		if (table == table2)
		{
			errorMessage = new StorageSRData(StorageSR.FailedToCreateRelationship_SelfReferential(fromColumn.Table.Name));
			return false;
		}
		return true;
	}

	private static bool CanActivateRelationship(Relationship relationship, IDataModelingRelationshipCollection relationshipGraph, out DataModelingTable multiplePathFromTable, out DataModelingTable multiplePathToTable)
	{
		DataModelingTable table = relationship.FromColumn.Table;
		DataModelingTable table2 = relationship.ToColumn.Table;
		return CanCreateDirectRelationship(table, table2, relationshipGraph, out multiplePathFromTable, out multiplePathToTable);
	}

	private void AddRelationship(Relationship relationship, bool createInactive)
	{
		Func<DataModelingSandbox> getSandbox = () => sandbox;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "CreateRelationship");
		TelemetryFacade.AddContextToTelemetryScope(() => sandbox, "UxEntryPoint", () => "ExcelManualCreate", scope, sensitive: false);
		DataModelingColumn fromColumn = relationship.FromColumn;
		DataModelingColumn toColumn = relationship.ToColumn;
		if (!CanCreateInactiveRelationship(relationshipGraph, fromColumn, toColumn, out var errorMessage))
		{
			throw new StorageException(errorMessage);
		}
		if (!createInactive)
		{
			if (!CanCreateDirectRelationship(fromColumn.Table, toColumn.Table, out var _))
			{
				throw new StorageException(errorMessage);
			}
			relationship.Active = true;
			CreateRelationship(relationship);
		}
		else
		{
			relationship.Active = false;
			CreateRelationship(relationship);
		}
	}

	private static Relationship GetRelationship(IDataModelingRelationshipCollection relationshipGraph, DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		DataModelingTable table = fromColumn.Table;
		foreach (Relationship item in relationshipGraph.GetRelationshipsFromTable(table))
		{
			if (item.FromColumn == fromColumn && item.ToColumn == toColumn)
			{
				return item;
			}
		}
		return null;
	}

	internal List<Relationship> GetActiveRelationships(DataModelingTable fromTable, DataModelingTable toTable)
	{
		List<Relationship> list = new List<Relationship>();
		foreach (Relationship item in relationshipGraph.GetRelationshipsFromTable(fromTable))
		{
			if (item.Active && item.FromColumn.Table == fromTable && item.ToColumn.Table == toTable)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static bool CanCreateDirectRelationship(DataModelingTable fromTable, DataModelingTable toTable, IDataModelingRelationshipCollection relationshipGraph, out DataModelingTable multiplePathFromTable, out DataModelingTable multiplePathToTable)
	{
		multiplePathFromTable = null;
		multiplePathToTable = null;
		HashSet<DataModelingTable> ancestorTables;
		HashSet<DataModelingTable> reachableTables;
		try
		{
			ancestorTables = GetAncestorTables(relationshipGraph, fromTable);
			ancestorTables.Add(fromTable);
			reachableTables = GetReachableTables(relationshipGraph, toTable);
		}
		catch
		{
			return false;
		}
		foreach (DataModelingTable item in ancestorTables)
		{
			HashSet<DataModelingTable> reachableTables2 = GetReachableTables(relationshipGraph, item);
			reachableTables2.IntersectWith(reachableTables);
			if (reachableTables2.Count > 0)
			{
				multiplePathFromTable = item;
				HashSet<DataModelingTable>.Enumerator enumerator2 = reachableTables2.GetEnumerator();
				enumerator2.MoveNext();
				multiplePathToTable = enumerator2.Current;
				return false;
			}
		}
		return true;
	}

	private static bool CanCreateDirectRelationship(Relationship relationship, IDataModelingRelationshipCollection relationshipGraph, out DataModelingTable multiplePathFromTable, out DataModelingTable multiplePathToTable)
	{
		return CanCreateDirectRelationship(relationship.FromColumn.Table, relationship.ToColumn.Table, relationshipGraph, out multiplePathFromTable, out multiplePathToTable);
	}

	private static void CreateDirectRelationshipInternal(Relationship relationship, IDataModelingRelationshipCollection relationshipGraph)
	{
		CreateDirectMeasureGroupRelationship(relationship);
		List<IndirectRelationship> indirectRelationshipList = GetIndirectRelationshipList(relationship, relationshipGraph.Original);
		if (indirectRelationshipList == null)
		{
			return;
		}
		foreach (IndirectRelationship item in indirectRelationshipList)
		{
			CreateIndirectMeasureGroupRelationship((DataModelingTableAmo)item.table, item.relationship);
		}
	}

	private static void CreateDirectMeasureGroupRelationship(Relationship relationship)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		DataModelingSandboxAmo dataModelingSandboxAmo = (DataModelingSandboxAmo)relationship.FromColumn.Table.Sandbox.Impl;
		Relationship val = RetrieveRelationshipObject(relationship);
		DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)relationship.FromColumn;
		DataModelingColumnAmo dataModelingColumnAmo2 = (DataModelingColumnAmo)relationship.ToColumn;
		ReferenceMeasureGroupDimension referenceMeasureGroupDimension = GetReferenceMeasureGroupDimension(dataModelingColumnAmo.Table, relationship, (ReferenceDimensionMaterialization)0);
		if (referenceMeasureGroupDimension != null)
		{
			throw new StorageException(StorageSR.FailedToActivateRelationship_AnotherExists(dataModelingColumnAmo.Table.Name, dataModelingColumnAmo2.Table.Name));
		}
		MeasureGroup measureGroup = dataModelingColumnAmo.Table.MeasureGroup;
		referenceMeasureGroupDimension = new ReferenceMeasureGroupDimension();
		((MeasureGroupDimension)referenceMeasureGroupDimension).CubeDimensionID = ((NamedComponent)dataModelingColumnAmo2.Table.CubeDimension).ID;
		MeasureGroupAttribute val2 = new MeasureGroupAttribute(((NamedComponent)dataModelingColumnAmo2.Attribute).ID);
		val2.Type = (MeasureGroupAttributeType)1;
		((RegularMeasureGroupDimension)referenceMeasureGroupDimension).Attributes.Add(val2);
		CubeDimension cubeDimension = dataModelingColumnAmo.Table.CubeDimension;
		referenceMeasureGroupDimension.IntermediateCubeDimensionID = ((NamedComponent)cubeDimension).ID;
		DimensionAttribute attribute = dataModelingColumnAmo.Attribute;
		referenceMeasureGroupDimension.IntermediateGranularityAttributeID = ((NamedComponent)attribute).ID;
		referenceMeasureGroupDimension.Materialization = (ReferenceDimensionMaterialization)0;
		measureGroup = dataModelingColumnAmo.Table.MeasureGroup;
		measureGroup.Dimensions.Add((MeasureGroupDimension)(object)referenceMeasureGroupDimension);
		if (!string.IsNullOrEmpty(val.ID))
		{
			referenceMeasureGroupDimension.RelationshipID = val.ID;
		}
		dataModelingSandboxAmo.UpdateServerObject((MajorObject)(object)dataModelingSandboxAmo.Cube, (UpdateOptions)1);
		dataModelingSandboxAmo.Sandbox.RequireProcessRecalc();
	}

	private static ReferenceMeasureGroupDimension GetReferenceMeasureGroupDimension(DataModelingTableAmo table, Relationship relationship, ReferenceDimensionMaterialization materialization)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		foreach (MeasureGroupDimension item in (ModelComponentCollection)table.MeasureGroup.Dimensions)
		{
			MeasureGroupDimension val = item;
			ReferenceMeasureGroupDimension val2 = (ReferenceMeasureGroupDimension)(object)((val is ReferenceMeasureGroupDimension) ? val : null);
			if (val2 != null && val2.Materialization == materialization)
			{
				DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)relationship.FromColumn;
				DataModelingColumnAmo dataModelingColumnAmo2 = (DataModelingColumnAmo)relationship.ToColumn;
				if (string.CompareOrdinal(((MeasureGroupDimension)val2).CubeDimensionID, ((NamedComponent)dataModelingColumnAmo2.Table.CubeDimension).ID) == 0 && string.CompareOrdinal(val2.IntermediateCubeDimensionID, ((NamedComponent)dataModelingColumnAmo.Table.CubeDimension).ID) == 0 && string.CompareOrdinal(val2.IntermediateGranularityAttributeID, ((NamedComponent)dataModelingColumnAmo.Attribute).ID) == 0 && ((RegularMeasureGroupDimension)val2).Attributes.Find(((NamedComponent)dataModelingColumnAmo2.Attribute).ID) != null)
				{
					return val2;
				}
			}
		}
		return null;
	}

	private static void DeleteDirectMeasureGroupRelationship(Relationship relationship)
	{
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)relationship.FromColumn.Table;
		dataModelingTableAmo.MeasureGroup.Dimensions.Remove((MeasureGroupDimension)(object)GetReferenceMeasureGroupDimension((DataModelingTableAmo)relationship.FromColumn.Table, relationship, (ReferenceDimensionMaterialization)0));
		dataModelingTableAmo.SandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.SandboxImpl.Cube, (UpdateOptions)1);
		dataModelingTableAmo.Sandbox.RequireProcessRecalc();
	}

	private IEnumerable<Relationship> GetInvolvingRelationships(DataModelingColumn column)
	{
		foreach (Relationship rel in RelationshipCollection)
		{
			if (rel.FromColumn == column || rel.ToColumn == column)
			{
				yield return rel;
			}
		}
	}

	private bool IsToColumnUsedInOtherRelationships(Relationship relationship)
	{
		foreach (Relationship item in RelationshipCollection)
		{
			if (item != relationship && item.ToColumn == relationship.ToColumn)
			{
				return true;
			}
		}
		return false;
	}

	private static void AddRelationshipToGraph(Relationship relationship, IDataModelingRelationshipCollection relationshipGraph)
	{
		DataModelingColumn fromColumn = relationship.FromColumn;
		DataModelingColumn toColumn = relationship.ToColumn;
		_ = fromColumn.Table;
		_ = toColumn.Table;
		relationshipGraph.Add(relationship);
	}

	private static void RemoveRelationshipFromGraph(Relationship relationship, IDataModelingRelationshipCollection relationshipGraph)
	{
		relationshipGraph.Remove(relationship);
	}

	private static void ActivateIndirectRelationship(DataModelingTableAmo table, Relationship relationship)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)relationship.FromColumn;
		DataModelingColumnAmo dataModelingColumnAmo2 = (DataModelingColumnAmo)relationship.ToColumn;
		ReferenceMeasureGroupDimension val = new ReferenceMeasureGroupDimension();
		((MeasureGroupDimension)val).CubeDimensionID = ((NamedComponent)dataModelingColumnAmo2.Table.CubeDimension).ID;
		MeasureGroupAttribute val2 = new MeasureGroupAttribute(((NamedComponent)dataModelingColumnAmo2.Attribute).ID);
		val2.Type = (MeasureGroupAttributeType)1;
		((RegularMeasureGroupDimension)val).Attributes.Add(val2);
		CubeDimension cubeDimension = dataModelingColumnAmo.Table.CubeDimension;
		val.IntermediateCubeDimensionID = ((NamedComponent)cubeDimension).ID;
		DimensionAttribute attribute = dataModelingColumnAmo.Attribute;
		val.IntermediateGranularityAttributeID = ((NamedComponent)attribute).ID;
		val.Materialization = (ReferenceDimensionMaterialization)1;
		table.MeasureGroup.Dimensions.Add((MeasureGroupDimension)(object)val);
	}

	private bool DeactivateIndirectRelationship(DataModelingTableAmo table, Relationship relationship)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		foreach (MeasureGroupDimension item in (ModelComponentCollection)table.MeasureGroup.Dimensions)
		{
			MeasureGroupDimension val = item;
			ReferenceMeasureGroupDimension val2 = (ReferenceMeasureGroupDimension)(object)((val is ReferenceMeasureGroupDimension) ? val : null);
			if (val2 != null && (int)val2.Materialization == 1 && ((MeasureGroupDimension)val2).CubeDimensionID == ((NamedComponent)((DataModelingTableAmo)relationship.ToColumn.Table).CubeDimension).ID && val2.IntermediateCubeDimensionID == ((NamedComponent)((DataModelingTableAmo)relationship.FromColumn.Table).CubeDimension).ID)
			{
				table.MeasureGroup.Dimensions.Remove((MeasureGroupDimension)(object)val2);
				return true;
			}
		}
		return false;
	}

	private static List<IndirectRelationship> GetIndirectRelationshipList(Relationship relationship, IDataModelingRelationshipCollection relationshipGraph)
	{
		List<IndirectRelationship> list = new List<IndirectRelationship>();
		DataModelingColumn fromColumn = relationship.FromColumn;
		DataModelingColumn toColumn = relationship.ToColumn;
		DataModelingTable table = fromColumn.Table;
		DataModelingTable table2 = toColumn.Table;
		List<Relationship> linkedRelationships = GetLinkedRelationships(relationshipGraph, table2);
		foreach (DataModelingTable fromTable in relationshipGraph.Original.FromTables)
		{
			HashSet<DataModelingTable> reachableTables = GetReachableTables(relationshipGraph, fromTable);
			if (!reachableTables.Contains(table))
			{
				continue;
			}
			if (fromTable != table)
			{
				list.Add(new IndirectRelationship(fromTable, relationship));
			}
			foreach (Relationship item in linkedRelationships)
			{
				list.Add(new IndirectRelationship(fromTable, item));
			}
		}
		return list;
	}

	private static void CreateIndirectMeasureGroupRelationship(DataModelingTableAmo table, Relationship relationship)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (GetReferenceMeasureGroupDimension(table, relationship, (ReferenceDimensionMaterialization)1) == null)
		{
			DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)relationship.ToColumn;
			DataModelingColumnAmo dataModelingColumnAmo2 = (DataModelingColumnAmo)relationship.FromColumn;
			ReferenceMeasureGroupDimension val = new ReferenceMeasureGroupDimension();
			((MeasureGroupDimension)val).CubeDimensionID = ((NamedComponent)dataModelingColumnAmo.Table.CubeDimension).ID;
			MeasureGroupAttribute val2 = new MeasureGroupAttribute(((NamedComponent)dataModelingColumnAmo.Attribute).ID);
			val2.Type = (MeasureGroupAttributeType)1;
			((RegularMeasureGroupDimension)val).Attributes.Add(val2);
			CubeDimension cubeDimension = dataModelingColumnAmo2.Table.CubeDimension;
			val.IntermediateCubeDimensionID = ((NamedComponent)cubeDimension).ID;
			DimensionAttribute attribute = dataModelingColumnAmo2.Attribute;
			val.IntermediateGranularityAttributeID = ((NamedComponent)attribute).ID;
			val.Materialization = (ReferenceDimensionMaterialization)1;
			table.MeasureGroup.Dimensions.Add((MeasureGroupDimension)(object)val);
			table.SandboxImpl.UpdateServerObject((MajorObject)(object)table.MeasureGroup, (UpdateOptions)1);
			table.Sandbox.RequireProcessRecalc();
		}
	}

	private bool DeleteIndirectMeasureGroupRelationship(DataModelingTableAmo table, Relationship relationship)
	{
		ReferenceMeasureGroupDimension referenceMeasureGroupDimension = GetReferenceMeasureGroupDimension(table, relationship, (ReferenceDimensionMaterialization)1);
		if (referenceMeasureGroupDimension != null)
		{
			table.MeasureGroup.Dimensions.Remove((MeasureGroupDimension)(object)referenceMeasureGroupDimension);
			table.SandboxImpl.UpdateServerObject((MajorObject)(object)table.MeasureGroup, (UpdateOptions)0);
			table.Sandbox.RequireProcessRecalc();
			return true;
		}
		return false;
	}

	private static Dictionary<DataModelingTable, HashSet<DataModelingTable>> CreateSuccessorGraph(IDataModelingRelationshipCollection relationshipGraph, bool reverseDirection, bool ignoreInactiveRelationships)
	{
		Dictionary<DataModelingTable, HashSet<DataModelingTable>> dictionary = new Dictionary<DataModelingTable, HashSet<DataModelingTable>>();
		foreach (Relationship item in relationshipGraph.Original)
		{
			if (!item.Active && ignoreInactiveRelationships)
			{
				continue;
			}
			DataModelingTable dataModelingTable = (reverseDirection ? item.ToColumn.Table : item.FromColumn.Table);
			DataModelingTable dataModelingTable2 = (reverseDirection ? item.FromColumn.Table : item.ToColumn.Table);
			if (!dictionary.ContainsKey(dataModelingTable))
			{
				dictionary[dataModelingTable] = new HashSet<DataModelingTable>();
			}
			dictionary[dataModelingTable].Add(dataModelingTable2);
			if (item.CrossFilterDirection == CrossFilterDirection.Both)
			{
				if (!dictionary.ContainsKey(dataModelingTable2))
				{
					dictionary[dataModelingTable2] = new HashSet<DataModelingTable>();
				}
				dictionary[dataModelingTable2].Add(dataModelingTable);
			}
		}
		return dictionary;
	}

	private static HashSet<DataModelingTable> GetReachableTables(IDataModelingRelationshipCollection relationshipGraph, DataModelingTable sourceTable)
	{
		return GetReachableTables(relationshipGraph, sourceTable, ignoreInactiveRelationships: true);
	}

	private static HashSet<DataModelingTable> GetReachableTables(IDataModelingRelationshipCollection relationshipGraph, DataModelingTable sourceTable, bool ignoreInactiveRelationships)
	{
		HashSet<DataModelingTable> hashSet = new HashSet<DataModelingTable>();
		Dictionary<DataModelingTable, HashSet<DataModelingTable>> successorGraph = CreateSuccessorGraph(relationshipGraph, reverseDirection: false, ignoreInactiveRelationships);
		GetReachableTables(successorGraph, sourceTable, hashSet);
		hashSet.Add(sourceTable);
		return hashSet;
	}

	private static HashSet<DataModelingTable> GetAncestorTables(IEnumerable<KeyValuePair<DataModelingTable, List<Relationship>>> relationshipGraph, DataModelingTable targetTable)
	{
		return GetAncestorTables(relationshipGraph.ToDictionary((KeyValuePair<DataModelingTable, List<Relationship>> e) => e.Key, (KeyValuePair<DataModelingTable, List<Relationship>> e) => e.Value), targetTable);
	}

	private static HashSet<DataModelingTable> GetAncestorTables(IDataModelingRelationshipCollection relationshipGraph, DataModelingTable targetTable)
	{
		HashSet<DataModelingTable> hashSet = new HashSet<DataModelingTable>();
		Dictionary<DataModelingTable, HashSet<DataModelingTable>> successorGraph = CreateSuccessorGraph(relationshipGraph, reverseDirection: true, ignoreInactiveRelationships: true);
		GetReachableTables(successorGraph, targetTable, hashSet);
		return hashSet;
	}

	private static void GetReachableTables(Dictionary<DataModelingTable, HashSet<DataModelingTable>> successorGraph, DataModelingTable sourceTable, HashSet<DataModelingTable> foundReachableTables)
	{
		if (!successorGraph.ContainsKey(sourceTable))
		{
			return;
		}
		foreach (DataModelingTable item in successorGraph[sourceTable])
		{
			if (!foundReachableTables.Contains(item))
			{
				foundReachableTables.Add(item);
				GetReachableTables(successorGraph, item, foundReachableTables);
			}
		}
	}

	private static List<Relationship> GetLinkedRelationships(IDataModelingRelationshipCollection relationshipGraph, DataModelingTable fromTable)
	{
		List<Relationship> list = new List<Relationship>();
		foreach (DataModelingTable reachableTable in GetReachableTables(relationshipGraph, fromTable))
		{
			foreach (Relationship item in relationshipGraph.GetRelationshipsFromTable(reachableTable))
			{
				if (item.Active)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private bool IsToColumnInAnyRelationship(IDataModelingRelationshipCollection relationshipGraph, DataModelingColumn columnToCheck)
	{
		foreach (Relationship item in relationshipGraph.Original)
		{
			if (item.ToColumn == columnToCheck)
			{
				return true;
			}
		}
		return false;
	}

	private static ICollection<IndirectRelationship> GetMissingIndirectRelationships(DataModelingSandbox sandbox)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		if (sandbox.IsTabularMetadata)
		{
			throw new TabularNotSupportedException();
		}
		HashSet<IndirectRelationship> hashSet = new HashSet<IndirectRelationship>();
		foreach (DataModelingTableAmo table in sandbox.Tables)
		{
			foreach (MeasureGroupDimension item in (ModelComponentCollection)table.MeasureGroup.Dimensions)
			{
				MeasureGroupDimension val = item;
				ReferenceMeasureGroupDimension val2 = (ReferenceMeasureGroupDimension)(object)((val is ReferenceMeasureGroupDimension) ? val : null);
				if (val2 == null || (int)val2.Materialization != 1)
				{
					continue;
				}
				DataModelingTable tableByID = sandbox.Tables.GetTableByID(((MeasureGroupDimension)val2).CubeDimensionID);
				DataModelingColumn toColumn = null;
				foreach (MeasureGroupAttribute item2 in (ModelComponentCollection)((RegularMeasureGroupDimension)val2).Attributes)
				{
					MeasureGroupAttribute val3 = item2;
					if ((int)val3.Type == 1)
					{
						toColumn = tableByID.Columns.GetByID(val3.AttributeID);
						break;
					}
				}
				DataModelingTable tableByID2 = sandbox.Tables.GetTableByID(val2.IntermediateCubeDimensionID);
				DataModelingColumn byID = tableByID2.Columns.GetByID(val2.IntermediateGranularityAttributeID);
				Relationship relationship = new Relationship(byID, toColumn);
				relationship.Active = true;
				hashSet.Add(new IndirectRelationship(table, relationship));
			}
		}
		HashSet<IndirectRelationship> hashSet2 = new HashSet<IndirectRelationship>();
		foreach (Relationship item3 in sandbox.Relationships.RelationshipCollection)
		{
			if (!item3.Active)
			{
				continue;
			}
			List<IndirectRelationship> indirectRelationshipList = GetIndirectRelationshipList(item3, sandbox.Relationships.relationshipGraph);
			foreach (IndirectRelationship item4 in indirectRelationshipList)
			{
				if (!hashSet.Contains(item4))
				{
					hashSet2.Add(item4);
				}
			}
		}
		return hashSet2;
	}
}
