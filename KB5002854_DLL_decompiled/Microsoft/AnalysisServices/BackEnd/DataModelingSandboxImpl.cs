using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingSandboxImpl
{
	internal DataModelingSandbox Sandbox { get; private set; }

	internal abstract string ModelName { get; }

	internal abstract bool IsEmpty { get; }

	internal abstract int DatabaseCompatibilityLevel { get; }

	internal abstract bool RealTimeMode { get; set; }

	internal abstract bool IsTabularMetadata { get; }

	internal abstract DirectQueryMode DirectQueryMode { get; }

	internal abstract bool SupportsNewRename { get; }

	protected DataModelingSandboxImpl(DataModelingSandbox sandbox)
	{
		Sandbox = sandbox;
	}

	internal abstract void ApplyClientCompatLevel(int clientCompatLevel);

	internal virtual void OnOpen()
	{
	}

	internal virtual void OnClose()
	{
	}

	internal abstract void PrepareDatabase(bool xlServer);

	internal abstract void PrepareCreatedDatabase(bool xlServer, Database amoDatabase);

	internal abstract void UpdateConnectionStringForExcel(DataModelingDataSource dataSource, SqlSecureString connectionString);

	internal abstract DataModelingDataSource CreateDataSource(IDataSourceConnection dataSourceConnection, string connectionName, string strippedConnectionString, string managedProvider, bool removedPassword, Dictionary<string, string> annotations);

	internal abstract void GetImpersonationInfo(string dataSourceID, ImpersonationInfo impersonationInfo);

	internal abstract bool IsDataSourceWithServiceImpFound();

	internal abstract string GetSourceQueryDefinition(string tableID);

	internal abstract string GetLastProcessedTime(string tableID, bool skipRefresh);

	internal abstract string GetTableIDFromName(string tableName);

	internal abstract string GetTableNamefromID(string tableID);

	internal abstract IDataModelingTableCollection InstantiateTableCollection();

	internal abstract IDataModelingMeasureCollection InstantiateMeasureCollection();

	internal abstract string GetSandboxVersionAnnotation();

	internal abstract int GetClientCompatLevelFromDatabase(out bool clientCompatLevelRequiresSaving);

	internal abstract void QueryWarnings();

	internal abstract Dictionary<string, SandboxError> DeserializeErrors(string xml);

	internal abstract IDatabaseModel GetDataModelingCube();

	internal abstract void ScheduleCubeUpdate();

	internal abstract void ScheduleDatabaseUpdate();

	internal abstract XmlaWarningCollection DoProcessRecalc();

	internal abstract void DoExecuteEngineCode(DataModelingSandbox.OperationType type, DataModelingSandbox.OperationCancellability cancellable, AMOCode code, bool raiseEvents);

	internal abstract void BeginImpactToTablesAnalyser();

	internal abstract IEnumerable<string> EndImpactToTablesAnalyser(bool refreshAffectedDimensions);

	internal abstract bool IsValidConnectionName(string connectionName);

	internal abstract bool IsConnectionNameExists(string connectionName);

	internal abstract string GetValidTableName(string tableName);

	internal abstract bool IsTableNameExists(string tableName);

	internal abstract void GetImportObject(DataModelingDataSource ds, out IDatabaseModel model);

	internal abstract void RollBackImport(IDatabaseModel model, List<string> rollbackList);

	internal abstract string GetAnnotation(string name);

	internal abstract XmlElement GetAnnotationAsXmlElement(string name);

	internal abstract ReadOnlyCollection<DataModelingTable> GetTablesAssociatedWithDataSource(string dataSourceID);

	internal abstract string GetDatabaseID();

	internal abstract string GetDataSourceID(DataModelingTable table);

	internal abstract bool DeleteDataSource(string dataSourceID);

	internal abstract void UpdateConnectionString(SqlSecureString connectionString, string dataSourceID, string oldSourceName, string newSourceName, string annotationValue, string customParamsValue, string providerName);

	internal abstract void AdjustDirectQueryMode();

	internal abstract void UpdateDatabase();

	public abstract void EditMeasure(DataModelingUserMeasure measure, string newName, string newFormula);

	internal abstract void RenameMeasure(DataModelingMeasure measure, string newName);

	internal abstract void RefreshCube();

	internal abstract void RefreshDatabase();
}
