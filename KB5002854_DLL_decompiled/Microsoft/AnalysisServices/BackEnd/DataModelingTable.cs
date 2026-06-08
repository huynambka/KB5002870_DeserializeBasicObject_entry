using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingTable : IDataModelingTable, IDataModelingObject, ITranslatableObject, IDataModelingCompatibilityObject, IDisposable
{
	public abstract class DataModelingTableCollection : IDataModelingTableCollection, ICollection<DataModelingTable>, IEnumerable<DataModelingTable>, IEnumerable
	{
		protected DataModelingSandbox sandbox;

		public abstract DataModelingTable this[string name] { get; }

		public abstract int Count { get; }

		public bool IsReadOnly => false;

		public bool ContainsName(string tableName)
		{
			return this[tableName] != null;
		}

		public bool ContainsID(string tableId)
		{
			return GetTableByID(tableId) != null;
		}

		public abstract DataModelingTable GetTableByID(string tableId);

		public abstract string GetNewName(string name);

		public abstract string GetSyntacticallyValidName(string name);

		public void Refresh()
		{
			Refresh(refreshPartitions: true);
		}

		protected abstract void Refresh(bool refreshPartitions);

		public IEnumerable<string> GetAllExistingNames()
		{
			return this.Select((DataModelingTable table) => table.Name);
		}

		private void CleanupPerspectiveReferences(DataModelingTable dataModelingTable)
		{
			foreach (DataModelingPerspective item in sandbox.Perspectives.Where((DataModelingPerspective p) => p.GetPerspectiveTables().Contains(dataModelingTable)))
			{
				item.Remove(dataModelingTable);
			}
		}

		public abstract void Add(DataModelingTable item);

		public void Clear()
		{
			throw new NotSupportedException();
		}

		public bool Contains(DataModelingTable item)
		{
			if (item != null)
			{
				return GetTableByID(item.Id) != null;
			}
			return false;
		}

		public void CopyTo(DataModelingTable[] array, int arrayIndex)
		{
			using IEnumerator<DataModelingTable> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				DataModelingTable current = enumerator.Current;
				array[arrayIndex++] = current;
			}
		}

		protected abstract void RemoveFromModel(DataModelingTable item, SandboxUpdateOptions updateOptions);

		public bool RemoveByExcel(DataModelingTable item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			DataModelingSandbox dataModelingSandbox = item.Sandbox;
			if (item.IsLinkedTable)
			{
				return dataModelingSandbox.ExcelOperations.DeleteLinkedTable(item.Name);
			}
			if (dataModelingSandbox.ExcelOperations.DeleteLastTableOnConnection(item.Name))
			{
				return true;
			}
			return false;
		}

		public bool Remove(DataModelingTable item)
		{
			return Remove(item, SandboxUpdateOptions.Default);
		}

		public bool Remove(DataModelingTable item, SandboxUpdateOptions updateOptions)
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Expected O, but got Unknown
			if (!Contains(item))
			{
				return false;
			}
			DataModelingSandbox dataModelingSandbox = item.Sandbox;
			try
			{
				if (dataModelingSandbox.Cultures != null)
				{
					dataModelingSandbox.Cultures.RemoveTranslations(item);
				}
				dataModelingSandbox.Measures.DeleteMeasuresInTable(item.Name);
				dataModelingSandbox.AddTableDataSourceModifiedAnnotation(item.Id);
				dataModelingSandbox.Relationships.DeleteRelationshipsInTable(item.Name);
				CleanupPerspectiveReferences(item);
				foreach (DataModelingTablePermission permission in item.Permissions)
				{
					if (permission is DataModelingTablePermissionTabular)
					{
						((DataModelingTablePermissionTabular)permission).RemoveMeFromDimension();
					}
				}
				dataModelingSandbox.RequireProcessRecalc();
				if (!DataModelingSandbox.IsCalledFromExcel)
				{
					dataModelingSandbox.RegisterImpactDelete(new ObjectPath(new string[2] { "Tables", item.Name }));
				}
				RemoveFromModel(item, updateOptions);
			}
			catch (PQDataSourceAnnotationByPPException)
			{
				throw;
			}
			catch (StorageOperationCancelledException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				throw new StorageException(StorageSR.FailToDeleteTable(item.Name), innerException);
			}
			return true;
		}

		public abstract IEnumerator<DataModelingTable> GetEnumerator();

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	protected const string DBSCHEMA_TM_ROWNUMBER_EXPLICIT_NAME = "RowNumber-2662979B-1795-4F74-8F37-6A1BA8059B61";

	protected const string DBSCHEMA_TM_ROWNUMBER_COLUMN_ID_PREFIX = "RowNumber 2662979B 1795 4F74 8F37 6A1BA8059B61";

	protected DataModelingPartitionCollection partitionCollection;

	protected IDataModelingColumnCollection columnCollection;

	protected DataModelingHierarchyCollection hierarchyCollection;

	protected DataModelingView tableDataView;

	private DataModelingSandbox sandbox;

	private bool disposed;

	protected bool isPrivate;

	private DataModelingTranslationCollection translations;

	public abstract string DBTableName { get; }

	public DataModelingView TableDataView => tableDataView;

	public string Name
	{
		get
		{
			return GetName();
		}
		set
		{
			Util.DebugVerify(!string.IsNullOrEmpty(value), "Table name cannot be empty");
			string name = GetName();
			string syntacticallyValidName = sandbox.Tables.GetSyntacticallyValidName(value);
			if (!string.Equals(name, syntacticallyValidName, StringComparison.Ordinal))
			{
				DataModelingTable dataModelingTable = sandbox.Tables[syntacticallyValidName];
				if (dataModelingTable != null && dataModelingTable != this)
				{
					throw new DuplicateNameException(StorageSR.DuplicateTableName(syntacticallyValidName));
				}
				Sandbox.AddTableDataSourceModifiedAnnotation(Id);
				if (sandbox.SupportsNewRename)
				{
					RenameWithFixup(syntacticallyValidName);
				}
				else
				{
					RenameWithoutFixup(syntacticallyValidName);
				}
			}
		}
	}

	public abstract string Id { get; }

	public abstract string Description { get; set; }

	public int ColumnCount => Columns.Count;

	public int MeasureCount => Measures.Count;

	public int NoneEmptyHierarchyAndLevelCount
	{
		get
		{
			int num = 0;
			foreach (DataModelingHierarchy hierarchy in Hierarchies)
			{
				if (hierarchy.IsEmptyHierarchy)
				{
					continue;
				}
				num++;
				foreach (DataModelingHierarchyLevel level in hierarchy.Levels)
				{
					_ = level;
					num++;
				}
			}
			return num;
		}
	}

	public abstract DataModelingTableType Type { get; }

	public abstract bool IsLinkedTable { get; }

	public bool IsPrivate
	{
		get
		{
			return isPrivate;
		}
		set
		{
			SetIsPrivate(value, SandboxUpdateOptions.Default);
		}
	}

	public abstract DataModelingTablePermissionCollection Permissions { get; }

	public DataModelingTranslationCollection Translations
	{
		get
		{
			if (translations == null)
			{
				translations = LoadTranslations();
			}
			return translations;
		}
	}

	public IList<int> ExistingLocales => Translations.ExistingLocales;

	public IDataModelingObjectCollection<DataModelingMeasure> Measures => new FilteredView<DataModelingMeasure, DataModelingMeasure>(sandbox.Measures, (DataModelingMeasure measure) => string.CompareOrdinal(measure.Table, Name) == 0);

	public DataModelingSandbox Sandbox => sandbox;

	public abstract DataModelingColumn PrimaryKeyColumn { get; }

	public abstract DataModelingColumn RowNumberColumn { get; }

	public IDataModelingColumnCollection Columns => columnCollection;

	public IDataModelingColumnCollection ColumnsCache { get; set; }

	public DataModelingHierarchyCollection Hierarchies
	{
		get
		{
			if (hierarchyCollection == null)
			{
				hierarchyCollection = new DataModelingHierarchyCollection(sandbox, this);
			}
			return hierarchyCollection;
		}
	}

	public DataModelingPartitionCollection Partitions => partitionCollection;

	public abstract bool IsCalculated { get; }

	public abstract string QueryForCalculatedTable { get; }

	internal abstract bool IsExternalDataSource { get; }

	internal abstract bool IsInternalDataSource { get; }

	public abstract bool IsPushedData { get; }

	public abstract string SourceTableName { get; }

	public bool HasColumnsReorderedInPPAnnotation => !string.IsNullOrEmpty(GetDimAnnotation("COLUMNS_REORDERED_IN_PP"));

	public int CompatibilityLevel
	{
		get
		{
			if (!IsCalculated)
			{
				return 1103;
			}
			return 1200;
		}
	}

	public string ObjectType => StorageSR.TableObjectType;

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	protected DataModelingTable(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
	}

	protected void Initialize()
	{
		partitionCollection = new DataModelingPartitionCollection(this);
		columnCollection = InstantiateColumnCollection();
		if (sandbox.ClientCompatLevel != 100)
		{
			hierarchyCollection = new DataModelingHierarchyCollection(sandbox, this);
		}
		tableDataView = new DataModelingView(this);
	}

	protected abstract IDataModelingColumnCollection InstantiateColumnCollection();

	protected abstract string GetName();

	protected abstract void RenameWithFixup(string newName);

	protected abstract void RenameWithoutFixup(string newName);

	public abstract void SetDescription(string value, SandboxUpdateOptions updateOptions);

	public abstract void SetIsPrivate(bool value, SandboxUpdateOptions updateOptions);

	protected abstract DataModelingTranslationCollection LoadTranslations();

	public void ResetDateTableMark()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		DataModelingColumn primaryKeyColumn = PrimaryKeyColumn;
		ResetPrimaryKeyFromColumnToRowNumber(primaryKeyColumn);
		Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", Name, "DateMark" }));
	}

	internal void ResetPrimaryKeyFromColumnToRowNumber(DataModelingColumn oldPrimaryKey)
	{
		bool resetUniqueness = !Sandbox.Relationships.IsToColumnInAnyRelationship(oldPrimaryKey);
		ResetPrimaryKeyFromColumnToRowNumber(oldPrimaryKey, resetUniqueness);
	}

	internal abstract void ResetPrimaryKeyFromColumnToRowNumber(DataModelingColumn oldPrimaryKey, bool resetUniqueness);

	public void SetDateTableMark(string columnName)
	{
		SetDateTableMark(Columns[columnName]);
	}

	public abstract void SetDateTableMark(DataModelingColumn column);

	public abstract IDataModelingColumn AddCalculatedColumn(string columnName);

	public DataModelingHierarchy CreateHierarchy(string name, IEnumerable<string> levelSourceColumnNames)
	{
		IEnumerable<string> columnNamesOrderedByCardinalities = GetColumnNamesOrderedByCardinalities(levelSourceColumnNames);
		IEnumerable<string> levelNames = new List<string>(columnNamesOrderedByCardinalities);
		return CreateHierarchy(name, levelNames, columnNamesOrderedByCardinalities);
	}

	public DataModelingHierarchy CreateHierarchy(string name, IEnumerable<string> levelNames, IEnumerable<string> levelSourceColumnNames)
	{
		DataModelingHierarchy dataModelingHierarchy = new DataModelingHierarchy(Hierarchies, Name);
		dataModelingHierarchy.Name = name;
		AddHierarchyLevels(dataModelingHierarchy, levelNames, levelSourceColumnNames);
		Hierarchies.Add(dataModelingHierarchy);
		return dataModelingHierarchy;
	}

	public DataModelingPartition CreatePartition(string id, string name, string queryString)
	{
		if (sandbox.DatabaseCompatibilityLevel >= 1200)
		{
			return new DataModelingPartitionTabular((DataModelingTableTabular)this, name, queryString);
		}
		return new DataModelingPartitionAmo((DataModelingTableAmo)this, id, name, queryString);
	}

	public void AddOrderedLevelsIntoEmptyHierarchy(IEnumerable<string> levelSourceColumnNames, DataModelingHierarchy emptyHierarchy)
	{
		IEnumerable<string> columnNamesOrderedByCardinalities = GetColumnNamesOrderedByCardinalities(levelSourceColumnNames);
		IEnumerable<string> levelNames = new List<string>(columnNamesOrderedByCardinalities);
		AddHierarchyLevels(emptyHierarchy, levelNames, columnNamesOrderedByCardinalities);
	}

	private void AddHierarchyLevels(DataModelingHierarchy hierarchy, IEnumerable<string> levelNames, IEnumerable<string> levelSourceColumnNames)
	{
		IEnumerator<string> enumerator = levelNames.GetEnumerator();
		IEnumerator<string> enumerator2 = levelSourceColumnNames.GetEnumerator();
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			ColumnRef columnRef = new ColumnRef(Name, enumerator2.Current);
			DataModelingHierarchyLevel dataModelingHierarchyLevel = new DataModelingHierarchyLevel(hierarchy);
			dataModelingHierarchyLevel.Name = enumerator.Current;
			dataModelingHierarchyLevel.ColumnRef = columnRef;
			hierarchy.AddLevel(dataModelingHierarchyLevel);
		}
	}

	public IEnumerable<string> GetColumnNamesOrderedByCardinalities(IEnumerable<string> columnNames)
	{
		foreach (string columnName in columnNames)
		{
			if (!Columns[columnName].IsAttributeHierarchyQueriable)
			{
				return columnNames;
			}
		}
		Dictionary<DataModelingColumn, long> columnCardinalities = GetColumnCardinalities(columnNames);
		return from modelingColumn in columnCardinalities.Keys
			orderby columnCardinalities[modelingColumn]
			select modelingColumn.Name;
	}

	internal abstract void MarkColumnAsPrimaryKey(DataModelingColumn column);

	internal abstract void AddLinkedTableAnnotation();

	internal abstract void RemoveLinkedTableAnnotation();

	internal abstract void ScheduleUpdate();

	public void UpdateNowOrLater()
	{
		ScheduleUpdate();
	}

	internal virtual void Refresh()
	{
		ColumnsCache = columnCollection;
		columnCollection = InstantiateColumnCollection();
		hierarchyCollection = new DataModelingHierarchyCollection(sandbox, this);
		partitionCollection = new DataModelingPartitionCollection(this);
		tableDataView = new DataModelingView(this);
		if (sandbox.Relationships != null)
		{
			sandbox.CreateRelationshipGraph();
		}
	}

	internal void RefreshPartition()
	{
		partitionCollection = new DataModelingPartitionCollection(this);
	}

	internal IDataStorage GetStorage()
	{
		string dataSourceID = sandbox.GetDataSourceID(this);
		if (string.IsNullOrEmpty(dataSourceID))
		{
			return null;
		}
		EditMappingUtility editMappingUtility = new EditMappingUtility(sandbox);
		return editMappingUtility.GetDataSourceConnection(dataSourceID, sandbox);
	}

	internal void OnMetadataChanged(MetadataChangeEventArgs args)
	{
		foreach (DataModelingColumn item in columnCollection)
		{
			item.OnMetadataChanged(args);
		}
	}

	internal int GetIdByQuery(string queryText)
	{
		int result = -1;
		using (new GeminiAdomdCommand())
		{
			try
			{
				AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(queryText);
				try
				{
					if (val.Read())
					{
						string value = Convert.ToString(val["ID"], CultureInfo.InvariantCulture);
						if (!string.IsNullOrEmpty(value))
						{
							result = Convert.ToInt32(value, CultureInfo.InvariantCulture);
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (AdomdConnectionException)
			{
				return result;
			}
		}
		return result;
	}

	public void DiscoverPartitionRowCount(Dictionary<string, long> dicPartitionRows)
	{
		if (dicPartitionRows == null)
		{
			dicPartitionRows = new Dictionary<string, long>();
		}
		else
		{
			dicPartitionRows.Clear();
		}
		try
		{
			lock (sandbox.AdomdConnectionManager)
			{
				string commandText;
				if (sandbox.DatabaseCompatibilityLevel >= 1200)
				{
					string queryText = string.Format(CultureInfo.InvariantCulture, "SELECT [ID] FROM $SYSTEM.TMSCHEMA_TABLES WHERE [Name] = '{0}'", Id);
					int idByQuery = GetIdByQuery(queryText);
					string queryText2 = string.Format(CultureInfo.InvariantCulture, "SELECT [ID] FROM $SYSTEM.TMSCHEMA_COLUMNS WHERE [TableID] = '{0}' AND [ExplicitName] = '{1}'", idByQuery, "RowNumber-2662979B-1795-4F74-8F37-6A1BA8059B61");
					int idByQuery2 = GetIdByQuery(queryText2);
					if (idByQuery == -1 || idByQuery2 == -1)
					{
						return;
					}
					string text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", "RowNumber 2662979B 1795 4F74 8F37 6A1BA8059B61", idByQuery2);
					commandText = string.Format(CultureInfo.InvariantCulture, "SELECT [PARTITION_NAME], [RECORDS_COUNT] FROM $SYSTEM.DISCOVER_STORAGE_TABLE_COLUMN_SEGMENTS WHERE [COLUMN_ID] ='{0}' AND [MEASURE_GROUP_NAME] ='{1}'", text, Id);
				}
				else
				{
					commandText = string.Format(CultureInfo.InvariantCulture, "SELECT [PARTITION_NAME], [RECORDS_COUNT] FROM $SYSTEM.DISCOVER_STORAGE_TABLE_COLUMN_SEGMENTS WHERE ([COLUMN_ID] = '{0}' OR [COLUMN_ID] = '{1}') AND [TABLE_ID] = '{2}'", DataModelingColumn.RowNumberColumn, "__XL_RowNumber", Id);
				}
				_ = StorageSR.Execution_Mode_Not_Available;
				using (new GeminiAdomdCommand())
				{
					AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
					try
					{
						while (val.Read())
						{
							string text2 = Convert.ToString(val["PARTITION_NAME"], CultureInfo.InvariantCulture);
							if (!string.IsNullOrEmpty(text2))
							{
								string value = Convert.ToString(val["RECORDS_COUNT"], CultureInfo.InvariantCulture);
								long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
								if (dicPartitionRows.ContainsKey(text2))
								{
									dicPartitionRows[text2] += num;
								}
								else
								{
									dicPartitionRows.Add(text2, num);
								}
							}
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (AdomdErrorResponseException)
		{
		}
		catch (AdomdException)
		{
			throw;
		}
	}

	internal Dictionary<DataModelingColumn, long> GetColumnCardinalities()
	{
		if (Columns == null || Columns.Count == 0)
		{
			return new Dictionary<DataModelingColumn, long>();
		}
		IEnumerable<string> columnNames = from col in Columns
			where col.IsAttributeHierarchyQueriable
			select col.Name;
		return GetColumnCardinalities(columnNames);
	}

	internal Dictionary<DataModelingColumn, long> GetColumnCardinalities(IEnumerable<string> columnNames)
	{
		//IL_0235: Expected O, but got Unknown
		Dictionary<DataModelingColumn, long> dictionary = new Dictionary<DataModelingColumn, long>();
		if (Columns == null || Columns.Count == 0 || columnNames == null || columnNames.Count() == 0)
		{
			return dictionary;
		}
		List<int> list = new List<int>();
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "WITH"));
		StringBuilder stringBuilder2 = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "SELECT {{"));
		for (int i = 0; i < Columns.Count; i++)
		{
			DataModelingColumn dataModelingColumn = Columns[i];
			if (columnNames.Contains(dataModelingColumn.Name))
			{
				list.Add(i);
				string text = SandboxNameValidators.EscapeSpecialCharacters(dataModelingColumn.Name);
				string text2 = string.Format(CultureInfo.InvariantCulture, "[{0}_Cardinality]", text.Replace(' ', '_'));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " MEMBER {0} AS ", text2));
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}].[All].Children_Cardinality ", Name, text));
				stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "{0}, ", text2));
			}
		}
		stringBuilder2.Remove(stringBuilder2.Length - 2, 2);
		stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "}} ON 0 FROM [{0}]", Sandbox.ModelName));
		try
		{
			string commandText = stringBuilder.ToString() + stringBuilder2.ToString();
			using (new GeminiAdomdCommand())
			{
				AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
				try
				{
					if (val.Read())
					{
						for (int j = 0; j < list.Count; j++)
						{
							int index = list[j];
							dictionary.Add(Columns[index], val.GetInt64(j));
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		catch (AdomdConnectionException)
		{
			throw;
		}
		catch (AdomdException ex2)
		{
			AdomdException ex3 = ex2;
			throw new StorageException(((Exception)(object)ex3).Message, (Exception)(object)ex3);
		}
		catch
		{
		}
		return dictionary;
	}

	public abstract void ApplyColumnsFormatting(Dictionary<string, FormatInformation> columnsFormatting);

	protected void ApplyColumnsFormattingInternal(Dictionary<string, FormatInformation> columnsFormatting)
	{
		foreach (DataModelingColumn item in columnCollection)
		{
			if (columnsFormatting.ContainsKey(item.Name))
			{
				item.ApplyFormatting(columnsFormatting[item.Name], requireUpdate: false);
			}
		}
	}

	public bool IsProviderManaged()
	{
		IDataStorage storage = GetStorage();
		if (storage != null && storage.DataSourceConnection != null)
		{
			return storage.DataSourceConnection.IsProviderManaged;
		}
		return false;
	}

	public override string ToString()
	{
		return Name;
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	public abstract void SetMgAnnotationAndUpdate(string key, string value);

	public abstract string GetAnnotation(string key);

	public abstract string GetDimAnnotation(string key);

	public string GetUserDefinedQuery()
	{
		string dimAnnotation = GetDimAnnotation("IsQueryEditorUsed");
		if (!string.IsNullOrEmpty(dimAnnotation) && dimAnnotation.Equals("true", StringComparison.OrdinalIgnoreCase))
		{
			return Sandbox.GetSourceQueryDefinition(Id);
		}
		return null;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && columnCollection != null)
			{
				columnCollection.Clear();
			}
			disposed = true;
		}
	}

	internal static string QuoteTableName(string tableName)
	{
		string text = tableName.Replace("'", "''");
		return string.Format(CultureInfo.InvariantCulture, "'{0}'", text);
	}

	private void OnPropertyChanged(Expression<Func<object>> property, object oldValue)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(NotifyHelper.Name<object>(property), oldValue));
		}
	}

	public void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		collector.ParseDataModelingTable(this);
		foreach (DataModelingColumn column in Columns)
		{
			if (!column.IsRowNumber)
			{
				column.ReadTranslationsFromModel(collector);
			}
		}
		foreach (DataModelingMeasure measure in Measures)
		{
			measure.ReadTranslationsFromModel(collector);
		}
		foreach (DataModelingHierarchy hierarchy in Hierarchies)
		{
			if (!hierarchy.IsEmptyHierarchy)
			{
				hierarchy.ReadTranslationsFromModel(collector);
			}
		}
	}

	public void WriteTranslationsToModel(ITranslationHolder holder)
	{
		foreach (DataModelingColumn item in columnCollection)
		{
			if (!item.IsRowNumber)
			{
				item.WriteTranslationsToModel(holder);
			}
		}
		foreach (DataModelingMeasure measure in Measures)
		{
			measure.WriteTranslationsToModel(holder);
		}
		foreach (DataModelingHierarchy hierarchy in Hierarchies)
		{
			if (!hierarchy.IsEmptyHierarchy)
			{
				hierarchy.WriteTranslationsToModel(holder);
			}
		}
		holder.WriteDataModelingTable(this);
	}

	public IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		return Translations.GetAllTranslations();
	}

	public void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		Translations.WriteAllTranslations(translationFeed);
		Description = defaultDescription;
	}
}
