using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Xml;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingSandboxTabular : DataModelingSandboxImpl
{
	private class BackgroundExecuteParameters
	{
		public volatile Exception exception;
	}

	private Database _database;

	private int executeEngineCodeCounter;

	private DataModelingTabularModel _dataModelingTabularModel;

	private string _defaultFilePath;

	private CrossFilterDirection _defaultRelationshipFilterDirection;

	internal override bool IsTabularMetadata => true;

	internal DataModelingDataSourceCollection DataSources => base.Sandbox.DataSources;

	private SandboxTransaction CurrentTransaction => base.Sandbox.CurrentTransaction;

	internal override string ModelName => ((NamedMetadataObject)Model).Name;

	internal override bool IsEmpty
	{
		get
		{
			if (Model != null)
			{
				return ((MetadataObjectCollection<Table, Model>)(object)Model.Tables).Count == 0;
			}
			return true;
		}
	}

	internal override int DatabaseCompatibilityLevel => ((Database)_database).CompatibilityLevel;

	internal CrossFilterDirection DefaultRelationshipFilterDirection
	{
		get
		{
			return _defaultRelationshipFilterDirection;
		}
		set
		{
			_defaultRelationshipFilterDirection = value;
		}
	}

	internal string DefaultFilePath
	{
		get
		{
			return _defaultFilePath;
		}
		set
		{
			_defaultFilePath = value;
		}
	}

	internal override bool RealTimeMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)Model.DefaultMode == 1;
		}
		set
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			if (value && (int)Model.DefaultMode == 0)
			{
				SwitchToRealTime();
			}
			else if (!value && (int)Model.DefaultMode == 1)
			{
				SwitchToInMemory();
			}
		}
	}

	internal override DirectQueryMode DirectQueryMode
	{
		get
		{
			throw new TabularNotImplementedException("DirectQueryMode");
		}
	}

	internal override bool SupportsNewRename => true;

	internal IDataModelingTableCollection Tables => base.Sandbox.Tables;

	internal Model Model => _database.Model;

	internal Database Database => _database;

	internal Server Server => base.Sandbox.SandboxConnection.AMOServer;

	internal DataModelingSandboxTabular(DataModelingSandbox sandbox)
		: base(sandbox)
	{
	}

	internal override string GetSandboxVersionAnnotation()
	{
		return null;
	}

	internal override int GetClientCompatLevelFromDatabase(out bool clientCompatLevelRequiresSaving)
	{
		return DataModelingSandbox.GetClientCompatLevelFromDatabase(Database, out clientCompatLevelRequiresSaving);
	}

	internal override void ApplyClientCompatLevel(int newCompatLevel)
	{
		throw new TabularNotImplementedException("TODO: TMXLNOW: ApplyClientCompatLevel");
	}

	internal override IDatabaseModel GetDataModelingCube()
	{
		if (_dataModelingTabularModel == null)
		{
			_dataModelingTabularModel = new DataModelingTabularModel(this);
		}
		return _dataModelingTabularModel;
	}

	internal override void ScheduleDatabaseUpdate()
	{
	}

	internal override void ScheduleCubeUpdate()
	{
	}

	internal override void BeginImpactToTablesAnalyser()
	{
	}

	internal override IEnumerable<string> EndImpactToTablesAnalyser(bool refreshAffectedDimensions)
	{
		return new string[0];
	}

	internal override bool IsValidConnectionName(string connectionName)
	{
		if (string.IsNullOrEmpty(connectionName))
		{
			throw new StorageException(StorageSR.DataSourceNameIsEmpty);
		}
		if (connectionName.IndexOfAny(DataModelingSandbox.invalidChars) != -1)
		{
			throw new StorageException(StorageSR.DataSourceNameContainsInvalidCharactersError(connectionName, DataModelingSandbox.invalidCharsForDataSource_UserFriendly));
		}
		if (string.Equals(connectionName.Trim(), ".", StringComparison.OrdinalIgnoreCase))
		{
			throw new StorageException(StorageSR.DataSourceNameIsReservedWordError(connectionName));
		}
		string text = default(string);
		if (Utils.IsSyntacticallyValidName(connectionName, typeof(DataSource), (ModelType)1, base.Sandbox.DatabaseCompatibilityLevel, ref text))
		{
			return true;
		}
		throw new StorageException(StorageSR.DataSourceNameIsReservedWordError(connectionName));
	}

	internal override bool IsConnectionNameExists(string connectionName)
	{
		if (_database != null && _database.Model != null && ((NamedMetadataObjectCollection<DataSource, Model>)(object)_database.Model.DataSources).Contains(connectionName))
		{
			return true;
		}
		return false;
	}

	internal static string IDToString(object id)
	{
		return id.ToString();
	}

	internal static object IDFromString(string id)
	{
		return id;
	}

	internal override string GetValidTableName(string tableName)
	{
		return Tables.GetNewName(tableName);
	}

	internal override bool IsTableNameExists(string tableName)
	{
		return ((NamedMetadataObjectCollection<Table, Model>)(object)Model.Tables).Contains(tableName);
	}

	internal override void GetImportObject(DataModelingDataSource ds, out IDatabaseModel model)
	{
		try
		{
			model = new DataModelingTabularModel(this);
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	internal override void RollBackImport(IDatabaseModel model, List<string> rollbackList)
	{
		try
		{
			if (rollbackList == null || rollbackList.Count == 0)
			{
				return;
			}
			using ServerTransUtil serverTransUtil = new ServerTransUtil(base.Sandbox, refreshOnRollbackInput: true);
			foreach (string rollback in rollbackList)
			{
				(model as DataModelingTabularModel).RollBackImport(rollback);
			}
			UpdateDatabase();
			serverTransUtil.Commit();
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	internal override string GetAnnotation(string name)
	{
		if (Model == null)
		{
			return null;
		}
		return ((NamedMetadataObjectCollection<Annotation, Model>)(object)Model.Annotations).GetAnnotationValue<Model>(name);
	}

	internal override XmlElement GetAnnotationAsXmlElement(string name)
	{
		if (Model != null)
		{
			return ((NamedMetadataObjectCollection<Annotation, Model>)(object)Model.Annotations).GetAnnotationAsXmlElement<Model>(name);
		}
		return null;
	}

	internal override ReadOnlyCollection<DataModelingTable> GetTablesAssociatedWithDataSource(string dataSourceID)
	{
		DataModelingDataSourceTabular dataModelingDataSourceTabular = (DataModelingDataSourceTabular)DataSources.GetDataSourceByID(dataSourceID);
		List<DataModelingTable> list = new List<DataModelingTable>();
		foreach (DataModelingTableTabular table in Tables)
		{
			if (!table.IsCalculated && ((MetadataObjectCollection<Partition, Table>)(object)table.Table.Partitions).Count > 0 && ((MetadataObjectCollection<Partition, Table>)(object)table.Table.Partitions)[0].GetQueryPartitionDataSource() == dataModelingDataSourceTabular.TabularDataSource)
			{
				list.Add(table);
			}
		}
		return new ReadOnlyCollection<DataModelingTable>(list);
	}

	internal override string GetDatabaseID()
	{
		return ((NamedComponent)Database).Name;
	}

	internal override string GetDataSourceID(DataModelingTable table)
	{
		Table table2 = ((DataModelingTableTabular)table).Table;
		if (!table.IsCalculated && table.Partitions.Count > 0)
		{
			DataSource partitionSource = ((MetadataObjectCollection<Partition, Table>)(object)table2.Partitions)[0].GetPartitionSource();
			if (partitionSource != null)
			{
				return ((NamedMetadataObject)partitionSource).Name;
			}
		}
		return null;
	}

	internal override bool DeleteDataSource(string dataSourceID)
	{
		DataModelingDataSourceTabular dataModelingDataSourceTabular = (DataModelingDataSourceTabular)DataSources.GetDataSourceByID(dataSourceID);
		if (dataModelingDataSourceTabular != null)
		{
			((MetadataObjectCollection<DataSource, Model>)(object)Model.DataSources).Remove(dataModelingDataSourceTabular.TabularDataSource);
			DataSources.RemoveFromCollection(dataSourceID);
			return true;
		}
		return false;
	}

	internal override void GetImpersonationInfo(string dataSourceID, ImpersonationInfo impersonationInfo)
	{
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		Util.DebugVerify(dataSourceByID != null);
		dataSourceByID.ImpersonationInfo.CopyTo(impersonationInfo);
	}

	internal override void UpdateConnectionStringForExcel(DataModelingDataSource dataSource, SqlSecureString connectionString)
	{
		connectionString = base.Sandbox.StripPassword(dataSource.ID, connectionString, out var removedPassword);
		DataModelingDataSourceTabular dataModelingDataSourceTabular = (DataModelingDataSourceTabular)dataSource;
		DataSource tabularDataSource = dataModelingDataSourceTabular.TabularDataSource;
		ProviderDataSource val = (ProviderDataSource)(object)((tabularDataSource is ProviderDataSource) ? tabularDataSource : null);
		if (val == null)
		{
			throw new InvalidOperationException("The Data Source was not the right type to get the Connection String");
		}
		val.ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
		dataModelingDataSourceTabular.IsPasswordRemoved = removedPassword;
	}

	internal override void UpdateConnectionString(SqlSecureString connectionString, string dataSourceID, string oldSourceName, string newSourceName, string annotationValue, string customParamsValue, string providerName)
	{
		Util.DebugVerify(!string.IsNullOrEmpty(dataSourceID));
		Util.DebugVerify(!string.IsNullOrEmpty(oldSourceName), "Source Name cannot be empty");
		Util.DebugVerify(!string.IsNullOrEmpty(newSourceName), "New Source Name connect be empty");
		DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
		Util.Verify(dataSourceByID != null, "Data Source is not found");
		try
		{
			connectionString = base.Sandbox.StripPassword(dataSourceID, connectionString);
			dataSourceByID.ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
			dataSourceByID.ManagedProvider = (string.IsNullOrEmpty(providerName) ? null : providerName);
			if (!string.Equals(oldSourceName, newSourceName, StringComparison.Ordinal))
			{
				dataSourceByID.Name = newSourceName;
			}
			if (!string.IsNullOrEmpty(annotationValue))
			{
				dataSourceByID.SetAnnotation("ConnectionEditUISource", annotationValue);
			}
			if (!string.IsNullOrEmpty(customParamsValue))
			{
				dataSourceByID.SetAnnotation("CustomParameters", customParamsValue);
			}
			dataSourceByID.Update();
			dataSourceByID.SetIsModifiedInPP();
		}
		catch (StorageException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new StorageException(ex2.Message, ex2);
		}
	}

	internal override string GetSourceQueryDefinition(string tableID)
	{
		DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)Tables.GetTableByID(tableID);
		return dataModelingTableTabular.GetExtendedProperty(DataWarehouseUtilities.ExtendedProperty.QueryDefinition);
	}

	internal override string GetLastProcessedTime(string tableID, bool skipRefresh)
	{
		DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)Tables.GetTableByID(tableID);
		Util.DebugVerify(dataModelingTableTabular != null, "Table doesn't exist");
		return ((MetadataObjectCollection<Partition, Table>)(object)dataModelingTableTabular.Table.Partitions)[0].RefreshedTime.ToString();
	}

	internal override string GetTableIDFromName(string tableName)
	{
		return tableName;
	}

	internal override string GetTableNamefromID(string tableID)
	{
		if (((NamedMetadataObjectCollection<Table, Model>)(object)Model.Tables).ContainsName(tableID))
		{
			return tableID;
		}
		throw new InvalidOperationException("The specified table id does not exist");
	}

	internal override bool IsDataSourceWithServiceImpFound()
	{
		return ((IEnumerable<DataSource>)_database.Model.DataSources).Any((DataSource ds) => (int)ds.GetProviderDataSource().ImpersonationMode == 5);
	}

	internal override void AdjustDirectQueryMode()
	{
	}

	internal override void UpdateDatabase()
	{
		ModelOperationResult val = Model.SaveChanges();
		if (val.XmlaResults == null)
		{
			return;
		}
		List<XmlaMessage> list = new List<XmlaMessage>();
		foreach (object item in (IEnumerable)val.XmlaResults)
		{
			XmlaResult val2 = (XmlaResult)((item is XmlaResult) ? item : null);
			if (val2 == null || val2.Messages == null)
			{
				continue;
			}
			foreach (object item2 in (IEnumerable)val2.Messages)
			{
				XmlaMessage val3 = (XmlaMessage)((item2 is XmlaMessage) ? item2 : null);
				if (val3 != null)
				{
					list.Add(val3);
				}
			}
		}
		base.Sandbox.ErrorCache.UpdateWarnings(list);
	}

	internal void UpdateDatabaseAndProcessResults()
	{
		ModelOperationResult val = Model.SaveChanges();
		if (val != null && val.XmlaResults != null)
		{
			base.Sandbox.ProcessResults(val.XmlaResults);
		}
	}

	private void ExecuteEngineCodeInBackground(DataModelingSandbox.OperationType type, bool cancellable, AMOCode code, bool raiseEvents)
	{
		Util.DebugVerify(CurrentTransaction != null);
		Util.DebugVerify(!base.Sandbox.CurrentOperationCancellable);
		Util.DebugVerify(!base.Sandbox.EngineOperationInProgress);
		base.Sandbox.CurrentOperationCancellable = cancellable;
		base.Sandbox.EngineOperationInProgress = true;
		try
		{
			if (raiseEvents)
			{
				base.Sandbox.OnOperationStart(type, cancellable);
			}
			BackgroundExecuteParameters backgroundExecuteParameters = new BackgroundExecuteParameters();
			BackgroundEngineThread.Instance.DoWork(delegate(object par)
			{
				BackgroundExecuteParameters backgroundExecuteParameters2 = par as BackgroundExecuteParameters;
				try
				{
					code();
				}
				catch (Exception exception)
				{
					backgroundExecuteParameters2.exception = exception;
				}
			}, backgroundExecuteParameters);
			base.Sandbox.EngineOperationInProgress = false;
			base.Sandbox.CurrentOperationCancellable = false;
			if (raiseEvents)
			{
				base.Sandbox.OnOperationComplete(type);
			}
			if (backgroundExecuteParameters.exception != null)
			{
				throw backgroundExecuteParameters.exception;
			}
		}
		catch (Exception)
		{
			if (CurrentTransaction.CancelRequested)
			{
				throw new StorageOperationCancelledException();
			}
			throw;
		}
		finally
		{
			base.Sandbox.CurrentOperationCancellable = false;
			base.Sandbox.EngineOperationInProgress = false;
		}
	}

	internal override void DoExecuteEngineCode(DataModelingSandbox.OperationType type, DataModelingSandbox.OperationCancellability cancellable, AMOCode code, bool raiseEvents)
	{
		executeEngineCodeCounter++;
		try
		{
			if (executeEngineCodeCounter > 1)
			{
				code();
			}
			else
			{
				ExecuteEngineCodeInBackground(type, cancellable == DataModelingSandbox.OperationCancellability.Cancellable, code, raiseEvents);
			}
		}
		finally
		{
			executeEngineCodeCounter--;
		}
	}

	public override void EditMeasure(DataModelingUserMeasure measure, string newName, string newFormula)
	{
		if (CurrentTransaction == null)
		{
			throw new InvalidOperationException(StorageSR.ModifyServerObjectOutsideTransaction);
		}
		bool flag = !string.Equals(newName, measure.Name, StringComparison.Ordinal);
		if (!string.Equals(newFormula, measure.Formula, StringComparison.Ordinal))
		{
			measure.TabularMeasure.Expression = newFormula;
		}
		if (flag)
		{
			RenameMeasure(measure, newName);
		}
		base.Sandbox.Measures.UpdateNowOrLater();
		base.Sandbox.RequireSandboxRefresh(measuresRefreshRequired: true);
		base.Sandbox.RequireProcessRecalc();
	}

	internal override void RenameMeasure(DataModelingMeasure measure, string newName)
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01ab: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		if (CurrentTransaction == null)
		{
			throw new InvalidOperationException(StorageSR.ModifyServerObjectOutsideTransaction);
		}
		UpdateDatabase();
		measure.TabularMeasure.Rename(newName);
		measure.Name = newName;
		UpdateDatabase();
		if (measure.TabularMeasure.KPI != null)
		{
			KPI kPI = measure.TabularMeasure.KPI;
			DataModelingKpi dataModelingKpi = new DataModelingKpi(base.Sandbox, measure, cloneKpi: false);
			kPI.StatusDescription = dataModelingKpi.StatusDescription;
			kPI.StatusExpression = dataModelingKpi.Status.ToDaxExpression(dataModelingKpi.ValueMeasureName, dataModelingKpi.Table);
			kPI.StatusGraphic = ((dataModelingKpi.StatusGraphicSet != null) ? dataModelingKpi.StatusGraphicSet.ServerDescriptor : null);
			foreach (KeyValuePair<string, string> item in dataModelingKpi.Status.SaveToAnnotations())
			{
				if (!((NamedMetadataObjectCollection<Annotation, KPI>)(object)kPI.Annotations).ContainsName(item.Key))
				{
					KPIAnnotationCollection annotations = kPI.Annotations;
					Annotation val = new Annotation();
					((NamedMetadataObject)val).Name = item.Key;
					val.Value = item.Value;
					((MetadataObjectCollection<Annotation, KPI>)(object)annotations).Add(val);
				}
				else
				{
					((NamedMetadataObjectCollection<Annotation, KPI>)(object)kPI.Annotations)[item.Key].Value = item.Value;
				}
			}
			UpdateDatabase();
		}
		base.Sandbox.RegisterImpactMove(new ObjectPath(new string[4] { "Tables", measure.Table, "Measures", measure.Name }), new ObjectPath(new string[4] { "Tables", measure.Table, "Measures", newName }));
		foreach (DataModelingMeasure measure2 in base.Sandbox.Measures)
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5]
			{
				"Tables",
				measure2.Table,
				"Measures",
				(measure2 == measure) ? newName : measure2.Name,
				"Formula"
			}));
		}
		base.Sandbox.RequireSandboxRefresh(measuresRefreshRequired: true);
		base.Sandbox.RequireProcessRecalc();
	}

	internal override DataModelingDataSource CreateDataSource(IDataSourceConnection dataSourceConnection, string connectionName, string strippedConnectionString, string managedProvider, bool removedPassword, Dictionary<string, string> annotations)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ProviderDataSource val = new ProviderDataSource();
		((NamedMetadataObject)val).Name = connectionName;
		val.ConnectionString = strippedConnectionString;
		val.ImpersonationMode = DatabaseModelUtil.ConvertImpersonationMode(dataSourceConnection.ImpersonationInfo.ImpersonationMode);
		val.Account = dataSourceConnection.ImpersonationInfo.Account;
		val.Password = dataSourceConnection.ImpersonationInfo.Password;
		val.Provider = managedProvider;
		DataSource val2 = (DataSource)(object)val;
		foreach (KeyValuePair<string, string> annotation in annotations)
		{
			((NamedMetadataObjectCollection<Annotation, DataSource>)(object)val2.Annotations).SetAnnotationValue<DataSource>(annotation.Key, annotation.Value);
		}
		((MetadataObjectCollection<DataSource, Model>)(object)_database.Model.DataSources).Add(val2);
		UpdateDatabase();
		DataModelingDataSource dataModelingDataSource = DataSources.Add(val2);
		dataModelingDataSource.IsPasswordRemoved = removedPassword;
		return dataModelingDataSource;
	}

	internal override void PrepareDatabase(bool xlServer)
	{
		try
		{
			_database = Server.Databases.GetByName(base.Sandbox.CatalogName);
		}
		catch (Exception innerException)
		{
			throw new ArgumentException(StorageSR.InitialCatalogNotFoundExceptionMessage(base.Sandbox.CatalogName), innerException);
		}
	}

	internal override void PrepareCreatedDatabase(bool xlServer, Database amoDatabase)
	{
		((MajorObject)Model.Server).Refresh();
		PrepareDatabase(xlServer);
		Model model = _database.Model;
		((NamedMetadataObject)model).Name = "Model";
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(((Database)amoDatabase).Language);
		model.Culture = cultureInfo.ToString();
		UpdateDatabase();
	}

	internal override void QueryWarnings()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		foreach (DataModelingTable table in Tables)
		{
			foreach (DataModelingPartition partition in table.Partitions)
			{
				bool flag = base.Sandbox.ErrorCache.GetWarning(table.Name, SandboxError.ReferenceType.CalculatedTable) != null;
				DataModelingPartitionTabular dataModelingPartitionTabular = partition as DataModelingPartitionTabular;
				if ((int)dataModelingPartitionTabular.SourceType == 2 && !string.IsNullOrEmpty(dataModelingPartitionTabular.ErrorMessage) && !flag)
				{
					base.Sandbox.ErrorCache.AddWarning(table.Name, dataModelingPartitionTabular.ErrorMessage, SandboxError.ReferenceType.CalculatedTable);
				}
				else if (flag)
				{
					base.Sandbox.ErrorCache.RemoveWarning(table.Name, SandboxError.ReferenceType.CalculatedTable);
				}
			}
			foreach (DataModelingColumn column in table.Columns)
			{
				bool flag2 = base.Sandbox.ErrorCache.GetWarning(table.Name, column.Name, SandboxError.ReferenceType.CalculatedColumn) != null;
				DataModelingColumnTabular dataModelingColumnTabular = column as DataModelingColumnTabular;
				if (!string.IsNullOrEmpty(dataModelingColumnTabular.TabularColumn.ErrorMessage) && !flag2)
				{
					base.Sandbox.ErrorCache.AddWarning(table.Name, column.Name, dataModelingColumnTabular.TabularColumn.ErrorMessage, SandboxError.ReferenceType.CalculatedColumn);
				}
				else if (flag2)
				{
					base.Sandbox.ErrorCache.RemoveWarning(table.Name, column.Name, SandboxError.ReferenceType.CalculatedColumn);
				}
			}
			foreach (DataModelingMeasure measure in table.Measures)
			{
				bool flag3 = base.Sandbox.ErrorCache.GetWarning(table.Name, measure.Name, SandboxError.ReferenceType.Measure) != null;
				Measure tabularMeasure = measure.TabularMeasure;
				if (!string.IsNullOrEmpty(tabularMeasure.ErrorMessage) && !flag3)
				{
					base.Sandbox.ErrorCache.AddWarning(table.Name, ((NamedMetadataObject)tabularMeasure).Name, tabularMeasure.ErrorMessage, SandboxError.ReferenceType.Measure);
				}
				else if (flag3)
				{
					base.Sandbox.ErrorCache.RemoveWarning(table.Name, measure.Name, SandboxError.ReferenceType.Measure);
				}
			}
		}
		foreach (ModelRole item in (MetadataObjectCollection<ModelRole, Model>)(object)Model.Roles)
		{
			foreach (TablePermission item2 in (MetadataObjectCollection<TablePermission, ModelRole>)(object)item.TablePermissions)
			{
				bool flag4 = base.Sandbox.ErrorCache.GetWarning(((NamedMetadataObject)item2.Table).Name, ((NamedMetadataObject)item).Name, SandboxError.ReferenceType.Role) != null;
				if (!string.IsNullOrEmpty(item2.ErrorMessage) && !flag4)
				{
					base.Sandbox.ErrorCache.AddWarning(((NamedMetadataObject)item2.Table).Name, ((NamedMetadataObject)item).Name, item2.ErrorMessage, SandboxError.ReferenceType.Role);
				}
				else if (flag4)
				{
					base.Sandbox.ErrorCache.RemoveWarning(((NamedMetadataObject)item2.Table).Name, ((NamedMetadataObject)item).Name, SandboxError.ReferenceType.Role);
				}
			}
		}
	}

	internal override IDataModelingTableCollection InstantiateTableCollection()
	{
		return new DataModelingFilteredTableCollection(base.Sandbox.Filter, new DataModelingTableCollectionTabular(this));
	}

	internal override IDataModelingMeasureCollection InstantiateMeasureCollection()
	{
		return new DataModelingFilteredMeasureCollection(new DataModelingMeasureCollectionTabular(this));
	}

	internal override XmlaWarningCollection DoProcessRecalc()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		_database.Model.Refresh((RefreshType)3);
		UpdateDatabaseAndProcessResults();
		return new XmlaWarningCollection();
	}

	private void SwitchToRealTime()
	{
		ValidateSwitchToRealTime();
		Model.DefaultMode = (ModeType)1;
		base.Sandbox.RequireProcessRecalc();
	}

	private void SwitchToInMemory()
	{
		ValidateSwitchToInMemory();
		Model.DefaultMode = (ModeType)0;
	}

	private void ValidateSwitchToRealTime()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (DataModelingTable table in Tables)
		{
			DataModelingPartitionTabular[] source = table.Partitions.Select((DataModelingPartition x) => x as DataModelingPartitionTabular).ToArray();
			bool isModelDefaultDataViewFull = (int)Model.DefaultDataView == 3 || (int)Model.DefaultDataView == 0;
			if (source.Count((DataModelingPartitionTabular x) => (int)x.DataView == 0 || ((int)x.DataView == 3 && isModelDefaultDataViewFull)) > 1)
			{
				if (dictionary.Count == 0)
				{
					dictionary.Add("MultiplePartitionsNotSupported", StorageSR.RealTime_MultiplePartitionsNotSupported);
				}
				string key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "MultiplePartitionsNotSupported", ':', table.Id);
				dictionary.Add(key, StorageSR.RealTime_MultiplePartitions(table.Name));
			}
		}
		ProviderInfo providerInfo = new ProviderInfo();
		providerInfo.IsRealTimeMode = true;
		providerInfo.CompatLevel = base.Sandbox.ClientCompatLevel;
		DataModelingDataSourceCollection dataSources = DataSources;
		if (dataSources.Count > 1)
		{
			dictionary.Add("MultipleSourcesNotSupported", StorageSR.RealTime_MultipleSourcesNotSupported);
		}
		else if (dataSources.Count == 1)
		{
			try
			{
				if (!providerInfo.IsRealTimeSupported(dataSources[0].DataSourceType) && !base.Sandbox.IsValidSQLServerSource(dataSources[0].ID))
				{
					string key2 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "InvalidSQLSourceVersion", ':', dataSources[0].ID);
					dictionary.Add(key2, StorageSR.RealTime_UnsupportedSQLVersion(dataSources[0].Name));
				}
			}
			catch (StorageException)
			{
			}
		}
		foreach (DataModelingDataSource item in dataSources)
		{
			if (!providerInfo.IsRealTimeSupported(item.DataSourceType))
			{
				string key3 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "DataSourceInvalid", ':', item.ID);
				dictionary.Add(key3, StorageSR.RealTime_UnsupportedProvider(item.Name));
			}
		}
		foreach (DataModelingTable table2 in Tables)
		{
			if (!base.Sandbox.IsExternalDataSource(table2.Id))
			{
				string key4 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "CopyPasteTableNotSupported", ':', table2.Id);
				dictionary.Add(key4, StorageSR.RealTime_CopyPastedDataNotSupported(table2.Name));
			}
		}
		if (dictionary.Count > 0)
		{
			throw new StorageException(StorageSR.RealTime_SwitchFailed, dictionary);
		}
	}

	private void ValidateSwitchToInMemory()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (DataModelingTable table in Tables)
		{
			DataModelingPartitionTabular[] source = table.Partitions.Select((DataModelingPartition x) => x as DataModelingPartitionTabular).ToArray();
			if (source.Count((DataModelingPartitionTabular x) => (int)x.DataView == 1) > 0)
			{
				if (dictionary.Count == 0)
				{
					dictionary.Add("SamplePartitionsNotSupportedInMemory", StorageSR.InMemorySamplePartitionsNotSupported);
				}
				string key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "SamplePartitionsNotSupportedInMemory", ':', table.Id);
				dictionary.Add(key, StorageSR.InMemorySamplePartitions(table.Name));
			}
		}
		if (dictionary.Count > 0)
		{
			throw new StorageException(StorageSR.InMemory_SwitchFailedSamplePartitions, dictionary);
		}
	}

	internal override Dictionary<string, SandboxError> DeserializeErrors(string xml)
	{
		return null;
	}

	internal override void RefreshCube()
	{
		RefreshDatabase();
	}

	internal override void RefreshDatabase()
	{
		((MajorObject)Model.Server).Refresh();
	}

	internal void RemoveSamplePartitions()
	{
		foreach (DataModelingTable table in Tables)
		{
			List<DataModelingPartition> list = table.Partitions.Where((DataModelingPartition x) => (int)((DataModelingPartitionTabular)x).DataView == 1).ToList();
			foreach (DataModelingPartition item in list)
			{
				table.Partitions.Remove(item);
			}
		}
	}
}
