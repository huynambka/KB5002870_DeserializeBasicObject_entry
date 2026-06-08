using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Core;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingSandboxAmo : DataModelingSandboxImpl
{
	private const string CUBE_ID = "Model";

	private const string DATASOURCE_VIEW_ID = "Sandbox";

	private const string DS_OUT_OF_LINE_BINDING = "<DataSource xmlns:xsi=\"{0}\" xsi:type=\"{1}\"><ID>{2}</ID><Name>{3}</Name>{4}<ConnectionString>{5}</ConnectionString></DataSource>";

	private Database amoDatabase;

	private int ImpactToTablesAnalyserCallCounter;

	private Dictionary<string, DateTime> dimensionsUpdateTimeAtBegin;

	private Dictionary<string, DateTime> dimensionsUpdateTimeAtEnd;

	private List<Dimension> affectedDimensions;

	private string modelCubeID;

	private string modelDataSourceViewID;

	private string defaultMeasureName;

	internal Server AMOServer => base.Sandbox.AMOServer;

	internal SandboxTransactionAmo CurrentTransaction => (SandboxTransactionAmo)base.Sandbox.CurrentTransaction;

	public Database Database => amoDatabase;

	public Cube Cube
	{
		get
		{
			if (amoDatabase == null || ((ModelComponentCollection)amoDatabase.Cubes).Count == 0)
			{
				return null;
			}
			return amoDatabase.Cubes[0];
		}
	}

	internal IDataModelingTableCollection Tables => base.Sandbox.Tables;

	internal IDataModelingMeasureCollection Measures => base.Sandbox.Measures;

	internal RelationshipGraph Relationships => base.Sandbox.Relationships;

	internal DataModelingDataSourceCollection DataSources => base.Sandbox.DataSources;

	internal override string ModelName
	{
		get
		{
			if (Cube != null)
			{
				return ((NamedComponent)Cube).Name;
			}
			return "Model";
		}
	}

	internal override bool IsEmpty
	{
		get
		{
			if (Cube != null)
			{
				return ((ModelComponentCollection)Cube.Dimensions).Count == 0;
			}
			return true;
		}
	}

	internal override int DatabaseCompatibilityLevel => ((Database)Database).CompatibilityLevel;

	internal override bool RealTimeMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if ((int)amoDatabase.DirectQueryMode != 0)
			{
				return true;
			}
			return false;
		}
		set
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if (value && (int)amoDatabase.DirectQueryMode == 0)
			{
				SwitchToRealTime();
			}
			else if (!value && (int)amoDatabase.DirectQueryMode != 0)
			{
				SwitchToInMemory();
			}
		}
	}

	internal string DefaultMeasureName => defaultMeasureName;

	internal override bool IsTabularMetadata => false;

	internal override DirectQueryMode DirectQueryMode => Database.DirectQueryMode;

	internal override bool SupportsNewRename
	{
		get
		{
			if (((Server)AMOServer).DefaultCompatibilityLevel >= 1200 && DatabaseCompatibilityLevel >= 1103)
			{
				return true;
			}
			return false;
		}
	}

	internal DataModelingSandboxAmo(DataModelingSandbox sandbox)
		: base(sandbox)
	{
		modelCubeID = "Model";
		modelDataSourceViewID = "Sandbox";
	}

	internal override void OnOpen()
	{
		LoadDefaultMeasureName();
	}

	internal override string GetSandboxVersionAnnotation()
	{
		if (!((ModelComponent)Database).Annotations.Contains("SandboxVersion"))
		{
			return null;
		}
		return ((ModelComponent)Database).Annotations.GetText("SandboxVersion");
	}

	internal override int GetClientCompatLevelFromDatabase(out bool clientCompatLevelRequiresSaving)
	{
		return DataModelingSandbox.GetClientCompatLevelFromDatabase(Database, out clientCompatLevelRequiresSaving);
	}

	internal override void ApplyClientCompatLevel(int newCompatLevel)
	{
		DataModelingSandbox.SetClientCompatLevelToDatabase(Database, newCompatLevel);
		if (CurrentTransaction == null)
		{
			((MajorObject)Database).Update();
		}
		else
		{
			UpdateServerObject((MajorObject)(object)Database);
		}
	}

	internal override void OnClose()
	{
		try
		{
			if (amoDatabase != null)
			{
				((Component)(object)amoDatabase).Dispose();
			}
		}
		catch (ObjectDisposedException)
		{
		}
	}

	internal override IDatabaseModel GetDataModelingCube()
	{
		return new DataModelingCube(this);
	}

	internal override void ScheduleDatabaseUpdate()
	{
		if (DataModelingSandbox.IsCalledFromExcel)
		{
			base.Sandbox.DeferredUpdates.RegisterDatabase();
		}
		else
		{
			UpdateServerObject((MajorObject)(object)Database, (UpdateOptions)1);
		}
	}

	internal override void ScheduleCubeUpdate()
	{
		if (DataModelingSandbox.IsCalledFromExcel)
		{
			base.Sandbox.DeferredUpdates.RegisterCube();
		}
		else
		{
			UpdateServerObject((MajorObject)(object)Cube, (UpdateOptions)1);
		}
	}

	internal override void BeginImpactToTablesAnalyser()
	{
		if (ImpactToTablesAnalyserCallCounter++ <= 0)
		{
			DiscoverDimensionsUpdateDate(out dimensionsUpdateTimeAtBegin);
			dimensionsUpdateTimeAtEnd = null;
			affectedDimensions = null;
		}
	}

	internal override IEnumerable<string> EndImpactToTablesAnalyser(bool refreshAffectedDimensions)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		ImpactToTablesAnalyserCallCounter--;
		if (ImpactToTablesAnalyserCallCounter != 0)
		{
			return null;
		}
		DiscoverDimensionsUpdateDate(out dimensionsUpdateTimeAtEnd);
		affectedDimensions = new List<Dimension>();
		try
		{
			bool flag = false;
			foreach (Dimension item in (ModelComponentCollection)Database.Dimensions)
			{
				Dimension val = item;
				DateTime value;
				bool flag2 = dimensionsUpdateTimeAtEnd.TryGetValue(((NamedComponent)val).Name, out value);
				DateTime value2;
				bool flag3 = dimensionsUpdateTimeAtBegin.TryGetValue(((NamedComponent)val).Name, out value2);
				if (!flag2 || !flag3 || (!Globals.PowerPivotStopCheckingUpdateTime && value2 < value))
				{
					affectedDimensions.Add(val);
					if (refreshAffectedDimensions)
					{
						flag = true;
						((MajorObject)val).Refresh(true);
					}
				}
			}
			if (refreshAffectedDimensions && flag)
			{
				base.Sandbox.OnMetadataChanged(new MetadataChangeEventArgs(base.Sandbox));
			}
		}
		catch
		{
			if (refreshAffectedDimensions)
			{
				((MajorObject)AMOServer).Refresh(true);
				base.Sandbox.OnMetadataChanged(new MetadataChangeEventArgs(base.Sandbox));
			}
		}
		dimensionsUpdateTimeAtBegin = null;
		dimensionsUpdateTimeAtEnd = null;
		base.Sandbox.ErrorCache.CleanCalculatedColumnsErrorCache(Database.Dimensions);
		base.Sandbox.ErrorCache.CleanCalculatedTablesErrorCache(Database.Dimensions);
		return affectedDimensions.Select((Dimension dim) => ((NamedComponent)dim).Name);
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
		return ((NamedComponentCollection)amoDatabase.DataSources).ContainsName(connectionName);
	}

	internal override string GetValidTableName(string tableName)
	{
		if (Cube != null)
		{
			string newName = ((NamedComponentCollection)Cube.Dimensions).GetNewName(tableName);
			string text = newName;
			int num = 0;
			while (((NamedComponentCollection)Cube.Dimensions).ContainsName(text) || Cube.Dimensions.Contains(text))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", newName, ++num);
			}
			if (amoDatabase != null && ((ModelComponentCollection)amoDatabase.DataSourceViews).Count == 1)
			{
				while (amoDatabase.DataSourceViews[0].Schema.Tables.Contains(text))
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", newName, ++num);
				}
			}
			return text;
		}
		return ((NamedComponentCollection)amoDatabase.DataSources).GetNewID(tableName);
	}

	internal override bool IsTableNameExists(string tableName)
	{
		if (Cube == null || Cube.Dimensions == null)
		{
			return false;
		}
		if (!((NamedComponentCollection)Cube.Dimensions).ContainsName(tableName))
		{
			return false;
		}
		return true;
	}

	internal override void GetImportObject(DataModelingDataSource ds, out IDatabaseModel model)
	{
		try
		{
			HandleEmptyCube(ds, updateMetaData: false);
			model = new DataModelingCube(this);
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
				model.RollBackImport(rollback);
			}
			UpdateDatabase();
			serverTransUtil.Commit();
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	internal ReadOnlyCollection<DataSource> DataSourceConnections()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		List<DataSource> list = new List<DataSource>();
		foreach (DataSource item in (ModelComponentCollection)amoDatabase.DataSources)
		{
			DataSource val = item;
			if (!string.Equals(((NamedComponent)val).ID, "PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25", StringComparison.Ordinal))
			{
				list.Add(val);
			}
		}
		return new ReadOnlyCollection<DataSource>(list);
	}

	internal override void UpdateDatabase()
	{
		((MajorObject)Database).Update((UpdateOptions)1);
	}

	private static string GetDataSourceIdFromTable(DataTable dataTable, DataSourceView dsv)
	{
		string property = DataWarehouseUtilities.GetProperty(dataTable, DataWarehouseUtilities.ExtendedProperty.DataSourceID);
		if (!string.IsNullOrEmpty(property))
		{
			return property;
		}
		return dsv.DataSourceID;
	}

	internal override string GetAnnotation(string name)
	{
		if (((ModelComponent)Database).Annotations.Contains(name))
		{
			Annotation val = ((ModelComponent)Database).Annotations[name];
			return val.Value.OuterXml;
		}
		return null;
	}

	internal override XmlElement GetAnnotationAsXmlElement(string name)
	{
		if (((ModelComponent)Database).Annotations.Contains(name))
		{
			Annotation val = ((ModelComponent)Database).Annotations[name];
			return val.Value as XmlElement;
		}
		return null;
	}

	internal override ReadOnlyCollection<DataModelingTable> GetTablesAssociatedWithDataSource(string dataSourceID)
	{
		List<DataModelingTable> list = new List<DataModelingTable>();
		if (((ModelComponentCollection)Database.DataSourceViews).Count != 0)
		{
			DataSourceView val = Database.DataSourceViews[0];
			foreach (DataTable table in val.Schema.Tables)
			{
				string dataSourceIdFromTable = GetDataSourceIdFromTable(table, val);
				if (string.CompareOrdinal(dataSourceID, dataSourceIdFromTable) == 0)
				{
					string property = DataWarehouseUtilities.GetProperty(table, DataWarehouseUtilities.ExtendedProperty.FriendlyName);
					list.Add(Tables[property]);
				}
			}
		}
		return new ReadOnlyCollection<DataModelingTable>(list);
	}

	internal override string GetDatabaseID()
	{
		return ((NamedComponent)Database).ID;
	}

	internal override string GetDataSourceID(DataModelingTable table)
	{
		if (((ModelComponentCollection)Database.DataSourceViews).Count < 1)
		{
			return string.Empty;
		}
		new List<DataModelingTable>();
		DataSourceView val = Database.DataSourceViews[0];
		foreach (DataTable table2 in val.Schema.Tables)
		{
			if (string.Equals(table2.TableName, table.Id, StringComparison.OrdinalIgnoreCase))
			{
				string text = GetDataSourceIdFromTable(table2, val);
				if (string.Equals(text, "PushedDataSource-F052E9FD-98DA-441C-A0C0-B84DA82E5F25", StringComparison.Ordinal))
				{
					text = string.Empty;
				}
				return text;
			}
		}
		return string.Empty;
	}

	internal DataTable GetSchemaTable(DataModelingTable table)
	{
		if (table == null)
		{
			return null;
		}
		if (Database == null || ((ModelComponentCollection)Database.DataSourceViews).Count < 1)
		{
			return null;
		}
		DataSourceView val = Database.DataSourceViews[0];
		if (val != null && val.Schema != null && val.Schema.Tables != null)
		{
			foreach (DataTable table2 in val.Schema.Tables)
			{
				if (string.Equals(table2.TableName, table.Id, StringComparison.OrdinalIgnoreCase))
				{
					return table2;
				}
			}
		}
		return null;
	}

	internal DataTable GetDataTableForDataSource(string dataSourceID)
	{
		if (string.IsNullOrEmpty(dataSourceID))
		{
			return null;
		}
		if (((ModelComponentCollection)Database.DataSourceViews).Count == 0)
		{
			return null;
		}
		DataSourceView val = Database.DataSourceViews[0];
		foreach (DataTable table in val.Schema.Tables)
		{
			string dataSourceIdFromTable = GetDataSourceIdFromTable(table, val);
			if (string.CompareOrdinal(dataSourceID, dataSourceIdFromTable) == 0)
			{
				return table;
			}
		}
		return null;
	}

	internal override bool DeleteDataSource(string dataSourceID)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		try
		{
			DataSources.RemoveFromCollection(dataSourceID);
			if (amoDatabase.DataSources.Contains(dataSourceID))
			{
				if (((ModelComponentCollection)amoDatabase.DataSources).Count == 1)
				{
					if (Cube != null)
					{
						Cube.Source = null;
					}
					if (amoDatabase.DataSourceViews.Contains("Sandbox"))
					{
						DeleteServerObject((MajorObject)(object)amoDatabase.DataSourceViews["Sandbox"]);
					}
				}
				else if (((ModelComponentCollection)amoDatabase.DataSources).Count > 1 && amoDatabase.DataSourceViews.Contains("Sandbox"))
				{
					string dataSourceID2 = amoDatabase.DataSourceViews["Sandbox"].DataSourceID;
					if (string.Equals(dataSourceID, dataSourceID2, StringComparison.OrdinalIgnoreCase))
					{
						foreach (DataSource item in (ModelComponentCollection)amoDatabase.DataSources)
						{
							DataSource val = item;
							if (!((NamedComponent)val).ID.Equals(dataSourceID, StringComparison.OrdinalIgnoreCase))
							{
								amoDatabase.DataSourceViews["Sandbox"].DataSourceID = ((NamedComponent)val).ID;
								UpdateServerObject((MajorObject)(object)amoDatabase, (UpdateOptions)1);
								break;
							}
						}
					}
				}
				DeleteServerObject((MajorObject)(object)amoDatabase.DataSources[dataSourceID]);
			}
			return true;
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	internal override void GetImpersonationInfo(string dataSourceID, ImpersonationInfo impersonationInfo)
	{
		if (amoDatabase.DataSources.Contains(dataSourceID))
		{
			amoDatabase.DataSources[dataSourceID].ImpersonationInfo.CopyTo(impersonationInfo);
		}
	}

	internal override void UpdateConnectionStringForExcel(DataModelingDataSource modelingDataSource, SqlSecureString connectionString)
	{
		Util.Verify(amoDatabase.DataSources.Contains(modelingDataSource.ID), "Data Source is not found");
		DataSource val = amoDatabase.DataSources[modelingDataSource.ID];
		SetConnectionStringInternal(val, connectionString);
		base.Sandbox.DeferredUpdates.RegisterDataSource(val);
	}

	internal override void UpdateConnectionString(SqlSecureString connectionString, string dataSourceID, string oldSourceName, string newSourceName, string annotationValue, string customParamsValue, string providerName)
	{
		if (amoDatabase.DataSources.Contains(dataSourceID))
		{
			try
			{
				DataSource val = amoDatabase.DataSources[dataSourceID];
				connectionString = base.Sandbox.StripPassword(dataSourceID, connectionString);
				val.ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
				if (string.IsNullOrEmpty(providerName))
				{
					providerName = null;
				}
				val.ManagedProvider = providerName;
				if (!string.Equals(oldSourceName, newSourceName, StringComparison.Ordinal))
				{
					DataModelingDataSource dataSourceByID = DataSources.GetDataSourceByID(dataSourceID);
					if (dataSourceByID != null)
					{
						dataSourceByID.Name = newSourceName;
					}
					else
					{
						((NamedComponent)val).Name = newSourceName;
					}
				}
				if (!string.IsNullOrEmpty(annotationValue))
				{
					if (((ModelComponent)val).Annotations.Contains("ConnectionEditUISource"))
					{
						((ModelComponent)val).Annotations.Remove("ConnectionEditUISource");
					}
					((ModelComponent)val).Annotations.Add("ConnectionEditUISource", annotationValue);
				}
				if (!string.IsNullOrEmpty(customParamsValue))
				{
					if (((ModelComponent)val).Annotations.Contains("CustomParameters"))
					{
						((ModelComponent)val).Annotations.Remove("CustomParameters");
					}
					((ModelComponent)val).Annotations.Add("CustomParameters", customParamsValue);
				}
				((MajorObject)val).Update((UpdateOptions)1);
				base.Sandbox.AddDataSourceModifiedAnnotation(dataSourceID);
				return;
			}
			catch (Exception ex)
			{
				throw new StorageException(ex.Message, ex);
			}
		}
		throw new StorageException("Data Source is not found");
	}

	private string GetProviderName(string dataSourceID)
	{
		if (amoDatabase.DataSources.Contains(dataSourceID))
		{
			return amoDatabase.DataSources[dataSourceID].ManagedProvider;
		}
		return string.Empty;
	}

	internal DataTable GetDSVDataTable(DataModelingTable table)
	{
		if (((ModelComponentCollection)Database.DataSourceViews).Count != 1)
		{
			return null;
		}
		DataSourceView val = Database.DataSourceViews[0];
		foreach (DataTable table2 in val.Schema.Tables)
		{
			if (string.Equals(table2.TableName, table.Id, StringComparison.OrdinalIgnoreCase))
			{
				return table2;
			}
		}
		return null;
	}

	internal override string GetSourceQueryDefinition(string tableID)
	{
		DataModelingTable tableByID = Tables.GetTableByID(tableID);
		DataTable dSVDataTable = GetDSVDataTable(tableByID);
		return DataWarehouseUtilities.GetProperty(dSVDataTable, DataWarehouseUtilities.ExtendedProperty.QueryDefinition);
	}

	internal override string GetLastProcessedTime(string tableID, bool skipRefresh)
	{
		Dimension val = Database.Dimensions[tableID];
		if (!skipRefresh)
		{
			((MajorObject)val).Refresh();
		}
		if (DateTime.Compare(((ProcessableMajorObject)val).LastProcessed, ((MajorObject)val).LastSchemaUpdate) < 0)
		{
			return ((MajorObject)val).LastSchemaUpdate.ToString();
		}
		return ((ProcessableMajorObject)val).LastProcessed.ToString();
	}

	internal override string GetTableIDFromName(string tableName)
	{
		if (Cube == null)
		{
			return string.Empty;
		}
		if (!((NamedComponentCollection)Cube.Dimensions).ContainsName(tableName))
		{
			return string.Empty;
		}
		return ((NamedComponent)Cube.Dimensions.GetByName(tableName)).ID;
	}

	internal override string GetTableNamefromID(string tableID)
	{
		return ((NamedComponent)Cube.Dimensions[tableID]).Name;
	}

	internal override bool IsDataSourceWithServiceImpFound()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		if (amoDatabase == null || ((ModelComponentCollection)amoDatabase.DataSources).Count == 0)
		{
			return false;
		}
		foreach (DataSource item in (ModelComponentCollection)amoDatabase.DataSources)
		{
			DataSource val = item;
			if (val.ImpersonationInfo != null && (int)val.ImpersonationInfo.ImpersonationMode == 1)
			{
				return true;
			}
		}
		return false;
	}

	internal override void AdjustDirectQueryMode()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		bool flag = false;
		if ((int)Database.DirectQueryMode != 0)
		{
			foreach (DataSource item in (ModelComponentCollection)Database.DataSources)
			{
				DataSource val = item;
				if (val.QueryImpersonationInfo != null && (int)val.QueryImpersonationInfo.ImpersonationMode != 0)
				{
					flag = true;
					val.QueryImpersonationInfo = new ImpersonationInfo((ImpersonationMode)0);
				}
			}
		}
		if (flag || (int)Database.DirectQueryMode == 2 || (int)Database.DirectQueryMode == 3)
		{
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.AlwaysExecute, delegate
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				Database.DirectQueryMode = (DirectQueryMode)1;
				UpdateOptions val2 = (UpdateOptions)(Tables.Count > 0);
				((MajorObject)Database).Update(val2);
			});
		}
	}

	internal void ProcessTablesWithInternalDataSource()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		foreach (DataModelingTableAmo item in Tables.Cast<DataModelingTableAmo>())
		{
			Binding source = item.Dimension.Source;
			DsvTableBinding val = (DsvTableBinding)(object)((source is DsvTableBinding) ? source : null);
			if (val != null && (int)val.DataEmbeddingStyle == 1)
			{
				((ProcessableMajorObject)item.Dimension).Process();
			}
		}
	}

	internal void UpdateServerObject(MajorObject serverObject, UpdateOptions updateOptions)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentTransaction == null)
		{
			throw new InvalidOperationException(StorageSR.ModifyServerObjectOutsideTransaction);
		}
		CurrentTransaction.AddUpdateEntry(serverObject, updateOptions);
	}

	internal void UpdateServerObject(MajorObject serverObject)
	{
		if (CurrentTransaction == null)
		{
			throw new InvalidOperationException(StorageSR.ModifyServerObjectOutsideTransaction);
		}
		CurrentTransaction.AddUpdateEntry(serverObject, (UpdateOptions)0);
	}

	internal void UpdateServerObjectForTest(MajorObject serverObject, UpdateOptions updateOptions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateServerObject(serverObject, updateOptions);
	}

	public override void EditMeasure(DataModelingUserMeasure measure, string newName, string newFormula)
	{
		newFormula = ManageNewLineCharacter(newFormula);
		bool flag = string.Compare(newName, measure.Name, StringComparison.Ordinal) != 0;
		bool flag2 = string.Compare(newFormula, measure.Formula, StringComparison.Ordinal) != 0;
		if (flag && SupportsNewRename)
		{
			if (flag2)
			{
				DMMeasureCollectionO15Writer.UpdateMeasureFormula(this, measure, newFormula);
			}
			RenameMeasure(measure, newName);
			return;
		}
		Measures.SuspendUpdate();
		if (!string.IsNullOrEmpty(newName) && flag)
		{
			measure.Name = newName;
		}
		if (!string.IsNullOrEmpty(newFormula) && flag2)
		{
			measure.Formula = newFormula;
		}
		Measures.ResumeUpdate();
	}

	private static string ManageNewLineCharacter(string formulaString)
	{
		if (string.IsNullOrEmpty(formulaString))
		{
			return formulaString;
		}
		bool flag = formulaString.Contains('\r');
		bool flag2 = formulaString.Contains('\n');
		if (flag && flag2)
		{
			formulaString = formulaString.Replace("\r", string.Empty);
		}
		else if (flag)
		{
			formulaString = formulaString.Replace('\r', '\n');
		}
		return formulaString;
	}

	internal override void RenameMeasure(DataModelingMeasure measure, string newName)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_013f: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		if (CurrentTransaction == null)
		{
			throw new InvalidOperationException(StorageSR.ModifyServerObjectOutsideTransaction);
		}
		DMMeasureCollectionO15Writer.UpdateMeasureAnnotationsMeasureName(this, measure, newName);
		DMMeasureCollectionO15Writer.UpdateMeasureAnnotationsKPIGoalMeasure(this, Measures, measure.Name, newName);
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)Tables[measure.Table];
		RenameServerObjectTableScriptMeasure(dataModelingTableAmo.Dimension, measure.Name, newName);
		if (measure is DataModelingKpi dataModelingKpi)
		{
			DMMeasureCollectionO15Writer.UpdateMeasureAnnotationsKPIMainObjectMeasureName(this, dataModelingKpi, newName);
			string newScriptMeasureName = string.Format(CultureInfo.InvariantCulture, "_{0} Goal", newName);
			string newScriptMeasureName2 = string.Format(CultureInfo.InvariantCulture, "_{0} Status", newName);
			RenameServerObjectTableScriptMeasure(dataModelingTableAmo.Dimension, dataModelingKpi.GoalMeasureName, newScriptMeasureName);
			RenameServerObjectTableScriptMeasure(dataModelingTableAmo.Dimension, dataModelingKpi.StatusMeasureName, newScriptMeasureName2);
		}
		base.Sandbox.RegisterImpactMove(new ObjectPath(new string[4] { "Tables", measure.Table, "Measures", measure.Name }), new ObjectPath(new string[4] { "Tables", measure.Table, "Measures", newName }));
		foreach (DataModelingMeasure measure2 in Measures)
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

	internal override void DoExecuteEngineCode(DataModelingSandbox.OperationType type, DataModelingSandbox.OperationCancellability cancellable, AMOCode code, bool raiseEvents = true)
	{
		if (((Server)AMOServer).CaptureXml)
		{
			code();
			return;
		}
		((Server)AMOServer).CaptureXml = true;
		((Server)AMOServer).CaptureLog.Clear();
		try
		{
			code();
		}
		finally
		{
			((Server)AMOServer).CaptureXml = false;
		}
		base.Sandbox.ExecuteCaptureLogAndProcessResults(type, cancellable == DataModelingSandbox.OperationCancellability.Cancellable, raw: false, raiseEvents);
	}

	internal override void RefreshCube()
	{
		((MajorObject)Cube).Refresh(true);
	}

	internal override void RefreshDatabase()
	{
		((MajorObject)Database).Refresh(true);
	}

	internal void DeleteServerObject(MajorObject serverObject)
	{
		if (CurrentTransaction == null)
		{
			throw new InvalidOperationException(StorageSR.ModifyServerObjectOutsideTransaction);
		}
		CurrentTransaction.AddDropEntry(serverObject);
	}

	internal void RenameServerObjectTable(Dimension dimension, string newName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		CurrentTransaction.AddTableRenameEntry(dimension, newName, base.Sandbox.fixupExpressions);
	}

	internal void RenameServerObjectColumn(DimensionAttribute dimensionAttribute, string newName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		CurrentTransaction.AddColumnRenameEntry(dimensionAttribute, newName, base.Sandbox.fixupExpressions);
	}

	internal void RenameServerObjectTableScriptMeasure(Dimension dimension, string scriptMeasureName, string newScriptMeasureName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CurrentTransaction.AddTableScriptMeasureRenameEntry(dimension, scriptMeasureName, newScriptMeasureName, base.Sandbox.fixupExpressions);
	}

	internal override DataModelingDataSource CreateDataSource(IDataSourceConnection dataSourceConnection, string connectionName, string strippedConnectionString, string managedProvider, bool removedPassword, Dictionary<string, string> annotations)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		string text = Guid.NewGuid().ToString();
		DataSource val = (DataSource)(object)Database.DataSources.AddNew(connectionName, text);
		val.ImpersonationInfo = dataSourceConnection.ImpersonationInfo;
		val.ConnectionStringSecurity = (ConnectionStringSecurity)(removedPassword ? 1 : 0);
		val.ConnectionString = strippedConnectionString;
		val.ManagedProvider = managedProvider;
		foreach (KeyValuePair<string, string> annotation in annotations)
		{
			((ModelComponent)val).Annotations.Add(annotation.Key, annotation.Value);
		}
		DataModelingDataSource result = DataSources.Add(val);
		string dataSourceViewID = string.Empty;
		if (!TryGetDataSourceView(out dataSourceViewID))
		{
			dataSourceViewID = CreateDataSourceView(((NamedComponent)val).ID, updateMetaData: false);
		}
		if (Cube == null)
		{
			CreateCube();
		}
		if (Cube.Source == null)
		{
			Cube.Source = new DataSourceViewBinding(dataSourceViewID);
		}
		return result;
	}

	private void SetConnectionStringInternal(DataSource ds, SqlSecureString connectionString)
	{
		connectionString = base.Sandbox.StripPassword(((NamedComponent)ds).ID, connectionString, out var removedPassword);
		ds.ConnectionString = Convert.ToString(connectionString, CultureInfo.InvariantCulture);
		if (removedPassword)
		{
			ds.ConnectionStringSecurity = (ConnectionStringSecurity)1;
		}
	}

	internal SqlSecureString GetOutOfLineBinding(string dataSourceID, string dimensionName, bool forTestConnection, bool withPartition, bool generateNewDataSourceID, out string newDatasourceID)
	{
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		if (generateNewDataSourceID)
		{
			newDatasourceID = Guid.NewGuid().ToString();
		}
		else
		{
			newDatasourceID = dataSourceID;
		}
		OutOfLineBindingData outOfLineBindingData = base.Sandbox.GetOutOfLineBindingData(dataSourceID, forTestConnection);
		if (outOfLineBindingData == null)
		{
			return SqlSecureString.Empty;
		}
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(outOfLineBindingData.SecureConnectionString, CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(base.Sandbox.GetExtendedProperties()))
		{
			connectionStringBuilder["Extended Properties"] = base.Sandbox.GetExtendedProperties();
		}
		string providerName = GetProviderName(dataSourceID);
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
		using (xmlWriter)
		{
			xmlWriter.WriteStartElement("DataSource");
			xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			xmlWriter.WriteAttributeString("xsi", "type", null, base.Sandbox.GetDataSourceType(dataSourceID));
			xmlWriter.WriteElementString("ID", newDatasourceID);
			xmlWriter.WriteElementString("Name", base.Sandbox.GetDataSourceName(dataSourceID));
			if (!string.IsNullOrEmpty(providerName))
			{
				xmlWriter.WriteElementString("ManagedProvider", providerName);
			}
			xmlWriter.WriteElementString("ConnectionString", connectionStringBuilder.ToString());
			if (outOfLineBindingData.ExtAuthInfo != null && outOfLineBindingData.ExtAuthInfo.Impersonate)
			{
				xmlWriter.WriteStartElement("ImpersonationInfo");
				xmlWriter.WriteElementString("ImpersonationMode", "ImpersonateAccount");
				xmlWriter.WriteElementString("Account", ((object)outOfLineBindingData.ExtAuthInfo.AccountId).ToString());
				if (outOfLineBindingData.ExtAuthInfo.Password != (SqlSecureString)null && outOfLineBindingData.ExtAuthInfo.Password.Length > 0)
				{
					xmlWriter.WriteElementString("Password", ((object)outOfLineBindingData.ExtAuthInfo.Password).ToString());
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}
		if (withPartition)
		{
			string tableIDFromName = GetTableIDFromName(dimensionName);
			List<string> list = new List<string>();
			list.Add(tableIDFromName);
			stringBuilder.Append(GetDataSourceViewBinding(newDatasourceID, list));
			stringBuilder.Append(GetPartitionBinding(tableIDFromName, newDatasourceID, ignoreBindings: false, addCubeBinding: true));
		}
		return new SqlSecureString(stringBuilder.ToString());
	}

	internal SqlSecureString GetOutOfLineBinding(string dataSourceID, string dimensionName, bool withPartition)
	{
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		if (!base.Sandbox.GetSecureConnectionString(dataSourceID, out var secureConnString))
		{
			return SqlSecureString.Empty;
		}
		string connectionString = base.Sandbox.GetConnectionString(dataSourceID);
		ConnectionStringBuilder connectionStringBuilder = new ConnectionStringBuilder(connectionString);
		if (connectionStringBuilder.ContainsParameter("Persist Security Info") && string.Equals(connectionStringBuilder["Persist Security Info"], "false", StringComparison.OrdinalIgnoreCase))
		{
			if (secureConnString == (SqlSecureString)null)
			{
				secureConnString = SqlSecureString.Empty;
			}
			connectionStringBuilder = new ConnectionStringBuilder(Convert.ToString(secureConnString, CultureInfo.InvariantCulture));
			string managedProviderName = base.Sandbox.GetManagedProviderName(dataSourceID);
			string text = string.Empty;
			if (!string.IsNullOrEmpty(managedProviderName))
			{
				text = string.Format(CultureInfo.InvariantCulture, "<ManagedProvider>{0}</ManagedProvider>", managedProviderName);
			}
			if (connectionStringBuilder.ContainsParameter("Inline Service Document"))
			{
				string s = connectionStringBuilder["Inline Service Document"];
				string text2 = HttpUtility.HtmlEncode(s);
				try
				{
					text2 = text2.Replace("&quot;", "\"");
					connectionStringBuilder["Inline Service Document"] = text2;
				}
				catch
				{
				}
			}
			string text3 = string.Format(CultureInfo.InvariantCulture, "<DataSource xmlns:xsi=\"{0}\" xsi:type=\"{1}\"><ID>{2}</ID><Name>{3}</Name>{4}<ConnectionString>{5}</ConnectionString></DataSource>", "http://www.w3.org/2001/XMLSchema-instance", base.Sandbox.GetDataSourceType(dataSourceID), dataSourceID, base.Sandbox.GetDataSourceName(dataSourceID), text, SecurityElement.Escape(connectionStringBuilder.ToString()));
			if (withPartition)
			{
				string tableIDFromName = GetTableIDFromName(dimensionName);
				List<string> list = new List<string>();
				list.Add(tableIDFromName);
				text3 += GetDataSourceViewBinding(dataSourceID, list);
				MeasureGroup measureGroupForDimension = DataModelingTableAmo.GetMeasureGroupForDimension(Cube, tableIDFromName);
				text3 += GetPartitionBinding(tableIDFromName, dataSourceID, from Partition r in (IEnumerable)measureGroupForDimension.Partitions
					select ((NamedComponent)r).ID, ignoreBindings: false, addCubeBinding: true);
			}
			return new SqlSecureString(text3);
		}
		return SqlSecureString.Empty;
	}

	internal string GetPartitionBinding(string dimensionID, string dataSourceID, IEnumerable<string> collectionPartitionID, bool ignoreBindings, bool addCubeBinding)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriter xmlWriter = XmlWriter.Create(stringBuilder);
		Dimension val = Database.Dimensions[dimensionID];
		xmlWriter.WriteStartElement("Bindings", "http://schemas.microsoft.com/analysisservices/2003/engine");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		if (addCubeBinding)
		{
			AddCubeBinding(ref xmlWriter, val);
		}
		MeasureGroup measureGroupForDimension = DataModelingTableAmo.GetMeasureGroupForDimension(Cube, dimensionID);
		foreach (string item in collectionPartitionID)
		{
			Partition val2 = measureGroupForDimension.Partitions[item];
			xmlWriter.WriteStartElement("Binding");
			xmlWriter.WriteElementString("DatabaseID", ((NamedComponent)val.Parent).ID);
			xmlWriter.WriteElementString("CubeID", ((NamedComponent)Cube).ID);
			xmlWriter.WriteElementString("MeasureGroupID", dimensionID);
			xmlWriter.WriteElementString("PartitionID", ((NamedComponent)val2).ID);
			xmlWriter.WriteStartElement("Source");
			xmlWriter.WriteAttributeString("xsi", "type", null, "QueryBinding");
			xmlWriter.WriteElementString("DataSourceID", dataSourceID);
			TabularBinding source = val2.Source;
			QueryBinding val3 = (QueryBinding)(object)((source is QueryBinding) ? source : null);
			xmlWriter.WriteElementString("QueryDefinition", val3.QueryDefinition);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		if (!ignoreBindings)
		{
			xmlWriter.WriteEndElement();
		}
		xmlWriter.Flush();
		string text = Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
		if (!ignoreBindings)
		{
			int num = text.IndexOf("<Bindings", 0, StringComparison.Ordinal);
			if (num == -1)
			{
				return string.Empty;
			}
			return text.Substring(num);
		}
		int num2 = text.IndexOf("<Binding>", 0, StringComparison.Ordinal);
		if (num2 == -1)
		{
			return string.Empty;
		}
		return text.Substring(num2);
	}

	internal string GetPartitionBinding(string dimensionID, string dataSourceID, bool ignoreBindings, bool addCubeBinding)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriter xmlWriter = XmlWriter.Create(stringBuilder);
		Dimension val = Database.Dimensions[dimensionID];
		xmlWriter.WriteStartElement("Bindings", "http://schemas.microsoft.com/analysisservices/2003/engine");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		if (addCubeBinding)
		{
			AddCubeBinding(ref xmlWriter, val);
		}
		xmlWriter.WriteStartElement("Binding");
		xmlWriter.WriteElementString("DatabaseID", ((NamedComponent)val.Parent).ID);
		xmlWriter.WriteElementString("CubeID", ((NamedComponent)Cube).ID);
		xmlWriter.WriteElementString("MeasureGroupID", dimensionID);
		xmlWriter.WriteElementString("PartitionID", dimensionID);
		xmlWriter.WriteStartElement("Source");
		xmlWriter.WriteAttributeString("xsi", "type", null, "QueryBinding");
		xmlWriter.WriteElementString("DataSourceID", dataSourceID);
		MeasureGroup val2 = Cube.MeasureGroups[dimensionID];
		Partition val3 = val2.Partitions[dimensionID];
		TabularBinding source = val3.Source;
		QueryBinding val4 = (QueryBinding)(object)((source is QueryBinding) ? source : null);
		xmlWriter.WriteElementString("QueryDefinition", val4.QueryDefinition);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		if (!ignoreBindings)
		{
			xmlWriter.WriteEndElement();
		}
		xmlWriter.Flush();
		string text = Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
		if (!ignoreBindings)
		{
			int num = text.IndexOf("<Bindings", 0, StringComparison.Ordinal);
			if (num == -1)
			{
				return string.Empty;
			}
			return text.Substring(num);
		}
		int num2 = text.IndexOf("<Binding>", 0, StringComparison.Ordinal);
		if (num2 == -1)
		{
			return string.Empty;
		}
		return text.Substring(num2);
	}

	private void AddCubeBinding(ref XmlWriter xmlWriter, Dimension dimension)
	{
		xmlWriter.WriteStartElement("Binding");
		xmlWriter.WriteElementString("DatabaseID", ((NamedComponent)dimension.Parent).ID);
		xmlWriter.WriteElementString("CubeID", ((NamedComponent)Cube).ID);
		xmlWriter.WriteStartElement("Source");
		xmlWriter.WriteAttributeString("xsi", "type", null, "DataSourceViewBinding");
		xmlWriter.WriteElementString("DataSourceViewID", "Temp_DSV");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	internal string GetDataSourceViewBinding(string newDataSourceID, List<string> tables)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		DataSourceView val = new DataSourceView("Temp_DSV");
		val.DataSourceID = newDataSourceID;
		val.Schema = new DataSet();
		val.Schema.Locale = CultureInfo.GetCultureInfo(((Database)Database).Language);
		foreach (string table2 in tables)
		{
			DataTable table = Database.DataSourceViews[0].Schema.Tables[table2].Clone();
			DataWarehouseUtilities.RemoveProperty(table, DataWarehouseUtilities.ExtendedProperty.DataSourceID);
			val.Schema.Tables.Add(table);
		}
		return SerializeDataSourceViewTable(val);
	}

	private string SerializeDataSourceViewTable(DataSourceView dsv)
	{
		try
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Encoding = Encoding.UTF8;
			StringBuilder stringBuilder = new StringBuilder();
			using XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
			Utils.Serialize(xmlWriter, (MajorObject)(object)dsv, false);
			xmlWriter.Flush();
			string text = Convert.ToString(stringBuilder, CultureInfo.InvariantCulture);
			int startIndex = text.IndexOf("<DataSourceView", StringComparison.OrdinalIgnoreCase);
			return text.Substring(startIndex);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	internal bool TryGetDataSourceView(out string dataSourceViewID)
	{
		dataSourceViewID = null;
		if (amoDatabase.DataSourceViews.Contains("Sandbox"))
		{
			dataSourceViewID = ((NamedComponent)amoDatabase.DataSourceViews["Sandbox"]).ID;
			modelDataSourceViewID = dataSourceViewID;
			return true;
		}
		if (((ModelComponentCollection)amoDatabase.DataSourceViews).Count >= 1)
		{
			dataSourceViewID = ((NamedComponent)amoDatabase.DataSourceViews[0]).ID;
			modelDataSourceViewID = dataSourceViewID;
			return true;
		}
		return false;
	}

	internal string CreateDataSourceView(string dataSourceID, bool updateMetaData)
	{
		string text = (modelDataSourceViewID = "Sandbox");
		try
		{
			string newName = ((NamedComponentCollection)amoDatabase.DataSourceViews).GetNewName(text);
			string newID = ((NamedComponentCollection)amoDatabase.DataSourceViews).GetNewID(newName);
			DataSourceView val = amoDatabase.DataSourceViews.Add(newName, newID);
			val.DataSourceID = dataSourceID;
			val.Schema = new DataSet();
			val.Schema.Locale = CultureInfo.GetCultureInfo(((Database)amoDatabase).Language);
			if (updateMetaData)
			{
				((MajorObject)val).Update();
			}
			return ((NamedComponent)val).ID;
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.FailedToCreateDSV(ex.Message), ex);
		}
	}

	internal void EnsureCube()
	{
		if (Cube == null)
		{
			CreateCube();
		}
	}

	private void CreateCube()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		string text = "Model";
		try
		{
			string newName = ((NamedComponentCollection)amoDatabase.Cubes).GetNewName(text);
			string text2 = (modelCubeID = ((NamedComponentCollection)amoDatabase.Cubes).GetNewID(newName));
			Cube val = amoDatabase.Cubes.Add(newName, text2);
			val.StorageMode = (StorageMode)3;
			val.MdxScripts.Add();
			MdxScript val2 = val.MdxScripts[0];
			Command val3 = new Command();
			defaultMeasureName = "__" + StorageSR.DefaultNoMeasuresDefinedMeasureName;
			((ModelComponent)val).Annotations.Add("DefaultMeasure", defaultMeasureName);
			val3.Text = GenerateDefaultCommandText();
			val2.Commands.Add(val3);
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.UnableToCreateCube(ex.Message), ex);
		}
	}

	private string GenerateDefaultCommandText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CALCULATE; \nCREATE MEMBER CURRENTCUBE.Measures.[");
		stringBuilder.Append(defaultMeasureName);
		stringBuilder.Append("] AS 1, VISIBLE = 0; \nALTER CUBE CURRENTCUBE UPDATE DIMENSION Measures, Default_Member = [");
		stringBuilder.Append(defaultMeasureName);
		stringBuilder.Append("]; ");
		return stringBuilder.ToString();
	}

	internal override void PrepareDatabase(bool xlServer)
	{
		//IL_0073: Expected O, but got Unknown
		try
		{
			amoDatabase = AMOServer.Databases.GetByName(base.Sandbox.CatalogName);
			if (xlServer)
			{
				((MajorObject)amoDatabase).Refresh(true, (RefreshType)1);
			}
			if (Cube == null)
			{
				CreateCube();
			}
			else if (((ModelComponentCollection)amoDatabase.Cubes).Count >= 1)
			{
				modelCubeID = ((NamedComponent)amoDatabase.Cubes[0]).ID;
			}
		}
		catch (AmoException ex)
		{
			AmoException innerException = ex;
			throw new ArgumentException(StorageSR.InitialCatalogNotFoundExceptionMessage(base.Sandbox.CatalogName), (Exception)(object)innerException);
		}
	}

	internal override void PrepareCreatedDatabase(bool xlServer, Database amoDatabase)
	{
		this.amoDatabase = amoDatabase;
		EnsureCube();
	}

	internal override void QueryWarnings()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		if (Tables == null)
		{
			return;
		}
		if (Tables.Count == 0)
		{
			if (base.Sandbox.ErrorCache != null)
			{
				base.Sandbox.ErrorCache.UpdateWarnings((IEnumerable)new XmlaWarningCollection());
			}
			return;
		}
		Dimension val = null;
		foreach (DataModelingTableAmo table in Tables)
		{
			if (table != null && table.Dimension != null)
			{
				if (val == null)
				{
					val = table.Dimension;
				}
				else if (((ModelComponentCollection)val.Attributes).Count > ((ModelComponentCollection)table.Dimension.Attributes).Count)
				{
					val = table.Dimension;
				}
			}
		}
		if (val != null)
		{
			try
			{
				XmlaWarningCollection val2 = new XmlaWarningCollection();
				((MajorObject)val).Update((UpdateOptions)0, (UpdateMode)0, val2);
				base.Sandbox.ErrorCache.UpdateWarnings((IEnumerable)val2);
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (base.Sandbox.ErrorCache != null)
		{
			base.Sandbox.ErrorCache.UpdateWarnings((IEnumerable)new XmlaWarningCollection());
		}
	}

	internal void DiscoverDimensionsUpdateDate(out Dictionary<string, DateTime> dicUpdateTime)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		DataSet dataSet = null;
		dicUpdateTime = new Dictionary<string, DateTime>();
		AdomdRestrictionCollection val = new AdomdRestrictionCollection();
		val.Add("CUBE_SOURCE", (object)"2");
		try
		{
			using (new GeminiAdomdCommand())
			{
				dataSet = base.Sandbox.AdomdConnectionManager.GetSchemaDataSet("MDSCHEMA_CUBES", val);
			}
			if (dataSet == null || dataSet.Tables.Count != 1)
			{
				return;
			}
			DataTable dataTable = dataSet.Tables[0];
			foreach (DataRow row in dataTable.Rows)
			{
				string text = row["CUBE_NAME"] as string;
				text = text.Substring(1);
				if (row["LAST_DATA_UPDATE"] is DateTime)
				{
					DateTime value = (DateTime)row["LAST_DATA_UPDATE"];
					dicUpdateTime.Add(text, value);
				}
			}
		}
		catch
		{
		}
	}

	private bool IsCubeExists(string cubeName)
	{
		return ((NamedComponentCollection)amoDatabase.Cubes).ContainsName(cubeName);
	}

	private void HandleEmptyCube(DataModelingDataSource ds, bool updateMetaData)
	{
		if (!IsCubeExists(modelCubeID) && !TryGetDataSourceView(out var dataSourceViewID))
		{
			dataSourceViewID = CreateDataSourceView(ds.ID, updateMetaData);
		}
	}

	private void LoadDefaultMeasureName()
	{
		if (Cube != null)
		{
			defaultMeasureName = ((ModelComponent)Cube).Annotations.GetText("DefaultMeasure");
		}
		if (string.IsNullOrEmpty(defaultMeasureName))
		{
			defaultMeasureName = "__" + StorageSR.DefaultNoMeasuresDefinedMeasureName;
		}
	}

	internal void Upgrade(int targetClientCompatLevel)
	{
		string stage = StorageSR.UpgradeStageStart;
		try
		{
			int clientCompatLevel = base.Sandbox.ClientCompatLevel;
			base.Sandbox.ClientCompatLevel = targetClientCompatLevel;
			stage = StorageSR.UpgradeStageRelations;
			UpgradeRelationships(clientCompatLevel, targetClientCompatLevel);
			stage = StorageSR.UpgradeStageHierarchies;
			UpgradeHierarchies(clientCompatLevel, targetClientCompatLevel);
			stage = StorageSR.UpgradeStageMeasures;
			UpgradeMeasures(clientCompatLevel, targetClientCompatLevel);
			stage = StorageSR.UpgradeStageFinishing;
			UpdateServerObject((MajorObject)(object)amoDatabase, (UpdateOptions)1);
		}
		catch (Exception ex)
		{
			UpgradeException ex2 = new UpgradeException(ex, stage);
			throw ex2;
		}
	}

	internal void UpgradeLinkedTablesToO15(LinkedTables linkedTables)
	{
		if (linkedTables == null || linkedTables.LinkedTableList == null || linkedTables.LinkedTableList.Count <= 0)
		{
			return;
		}
		string upgradeStageStart = StorageSR.UpgradeStageStart;
		try
		{
			((Database)amoDatabase).CompatibilityLevel = 300;
			UpdateServerObject((MajorObject)(object)amoDatabase, (UpdateOptions)1);
			foreach (LinkedTableInfo linkedTable in linkedTables.LinkedTableList)
			{
				DataModelingTable tableByID = Tables.GetTableByID(linkedTable.GeminiTableId);
				if (tableByID == null)
				{
					continue;
				}
				int num = 0;
				foreach (DataModelingColumnAmo column in tableByID.Columns)
				{
					if (!column.IsSpecialColumn)
					{
						PushedDataTableImplAmo.SetShortColumnIdAnnotation(column.Attribute, PushedDataTable.CreateExcelColumnName(num++));
					}
				}
			}
		}
		catch (Exception ex)
		{
			UpgradeException ex2 = new UpgradeException(ex, upgradeStageStart);
			throw ex2;
		}
	}

	public void UpgradeToDenaliRTM()
	{
		if (DatabaseCompatibilityLevel < 1100)
		{
			SandboxTransactionProperties sandboxTransactionProperties = new SandboxTransactionProperties();
			sandboxTransactionProperties.Cancellability = TransactionCancellability.Never;
			sandboxTransactionProperties.UIRefreshBehavior = TransactionUIRefreshBehavior.Never;
			sandboxTransactionProperties.MaskOperations = TransactionMaskedOperations.All;
			sandboxTransactionProperties.Description = StorageSR.TransactionDescription_Upgrading;
			sandboxTransactionProperties.RecalcBehavior = TransactionRecalcBehavior.AlwaysRecalc;
			using SandboxTransaction sandboxTransaction = base.Sandbox.CreateTransaction(sandboxTransactionProperties);
			Upgrade(200);
			sandboxTransaction.Commit();
		}
	}

	public void UpgradeToO15()
	{
		if (DatabaseCompatibilityLevel < 1100)
		{
			SandboxTransactionProperties sandboxTransactionProperties = new SandboxTransactionProperties();
			sandboxTransactionProperties.Cancellability = TransactionCancellability.Never;
			sandboxTransactionProperties.UIRefreshBehavior = TransactionUIRefreshBehavior.Never;
			sandboxTransactionProperties.MaskOperations = TransactionMaskedOperations.All;
			sandboxTransactionProperties.Description = StorageSR.TransactionDescription_Upgrading;
			sandboxTransactionProperties.RecalcBehavior = TransactionRecalcBehavior.AlwaysRecalc;
			using SandboxTransaction sandboxTransaction = base.Sandbox.CreateTransaction(sandboxTransactionProperties);
			Upgrade(300);
			sandboxTransaction.Commit();
		}
	}

	public void UpgradeToO16(bool skipNestedSynchronization)
	{
		Util.DebugVerify(DatabaseCompatibilityLevel < 1200);
		SandboxTransactionProperties sandboxTransactionProperties = new SandboxTransactionProperties();
		sandboxTransactionProperties.Cancellability = TransactionCancellability.Never;
		sandboxTransactionProperties.UIRefreshBehavior = TransactionUIRefreshBehavior.Never;
		sandboxTransactionProperties.MaskOperations = TransactionMaskedOperations.All;
		sandboxTransactionProperties.Description = StorageSR.TransactionDescription_Upgrading;
		sandboxTransactionProperties.RecalcBehavior = TransactionRecalcBehavior.AlwaysRecalc;
		sandboxTransactionProperties.SkipNestedSynchronization = skipNestedSynchronization;
		using SandboxTransaction sandboxTransaction = base.Sandbox.CreateTransaction(sandboxTransactionProperties);
		Upgrade(400);
		sandboxTransaction.RequireSandboxRefresh();
		sandboxTransaction.Commit();
	}

	internal override IDataModelingTableCollection InstantiateTableCollection()
	{
		return new DataModelingFilteredTableCollection(base.Sandbox.Filter, new DataModelingTableCollectionAmo(this));
	}

	internal override IDataModelingMeasureCollection InstantiateMeasureCollection()
	{
		return new DataModelingFilteredMeasureCollection(new DataModelingMeasureCollectionAmo(this));
	}

	internal override XmlaWarningCollection DoProcessRecalc()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		ErrorConfiguration val = new ErrorConfiguration();
		XmlaWarningCollection val2 = new XmlaWarningCollection();
		val.KeyNotFound = (ErrorOption)0;
		((ProcessableMajorObject)Database).Process((ProcessType)10, val, val2);
		return val2;
	}

	private void SwitchToRealTime()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		ValidateSwitchToRealTime();
		try
		{
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.AlwaysExecute, delegate
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				Database.DirectQueryMode = (DirectQueryMode)1;
				UpdateOptions val = (UpdateOptions)(Tables.Count > 0);
				((MajorObject)Database).Update(val);
			});
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[1] { "RealTimeMode" }));
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.RealTime_SwitchEngineError(ex.Message));
		}
	}

	private void SwitchToInMemory()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		ValidateSwitchToInMemory();
		try
		{
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.AlwaysExecute, delegate
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				Database.DirectQueryMode = (DirectQueryMode)0;
				UpdateOptions val = (UpdateOptions)(Tables.Count > 0);
				((MajorObject)Database).Update(val);
			});
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[1] { "RealTimeMode" }));
		}
		catch (Exception ex)
		{
			throw new StorageException(StorageSR.InMemory_SwitchEngineError(ex.Message));
		}
	}

	private void ValidateSwitchToRealTime()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ProviderInfo providerInfo = new ProviderInfo();
		providerInfo.IsRealTimeMode = true;
		providerInfo.CompatLevel = base.Sandbox.ClientCompatLevel;
		ReadOnlyCollection<DataSource> readOnlyCollection = DataSourceConnections();
		if (readOnlyCollection.Count > 1)
		{
			dictionary.Add("MultipleSourcesNotSupported", StorageSR.RealTime_MultipleSourcesNotSupported);
		}
		else if (readOnlyCollection.Count == 1)
		{
			try
			{
				if (providerInfo.IsProviderSupported(readOnlyCollection[0]) && !base.Sandbox.IsValidSQLServerSource(((NamedComponent)readOnlyCollection[0]).ID))
				{
					string key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "InvalidSQLSourceVersion", ':', ((NamedComponent)readOnlyCollection[0]).ID);
					dictionary.Add(key, StorageSR.RealTime_UnsupportedSQLVersion(((NamedComponent)readOnlyCollection[0]).Name));
				}
			}
			catch (StorageException)
			{
			}
		}
		foreach (DataSource item in readOnlyCollection)
		{
			if (!providerInfo.IsProviderSupported(item))
			{
				string key2 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "DataSourceInvalid", ':', ((NamedComponent)item).ID);
				dictionary.Add(key2, StorageSR.RealTime_UnsupportedProvider(((NamedComponent)item).Name));
			}
		}
		foreach (DataModelingTable table in Tables)
		{
			if (!base.Sandbox.IsExternalDataSource(table.Id))
			{
				string key3 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "CopyPasteTableNotSupported", ':', table.Id);
				dictionary.Add(key3, StorageSR.RealTime_CopyPastedDataNotSupported(table.Name));
			}
		}
		foreach (DataModelingTable table2 in Tables)
		{
			foreach (DataModelingColumn column in table2.Columns)
			{
				if (column.IsCalculated)
				{
					string key4 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{1}{3}", "CalculatedColumnNotSupported", ':', table2.Id, column.Id);
					dictionary.Add(key4, StorageSR.RealTime_CalculatedColumnNotSupported(table2.Name, column.Name));
				}
			}
		}
		if (dictionary.Count > 0)
		{
			throw new StorageException(StorageSR.RealTime_SwitchFailed, dictionary);
		}
	}

	private void ValidateSwitchToInMemory()
	{
	}

	internal override Dictionary<string, SandboxError> DeserializeErrors(string xml)
	{
		if (Cube == null)
		{
			return null;
		}
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(DataModelingSandbox.SerializedSandboxErrorCache));
		try
		{
			DataModelingSandbox.SerializedSandboxErrorCache serializedSandboxErrorCache;
			using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
			{
				XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(stream, XmlDictionaryReaderQuotas.Max);
				serializedSandboxErrorCache = (DataModelingSandbox.SerializedSandboxErrorCache)dataContractSerializer.ReadObject(reader, verifyObjectName: true);
			}
			if (GetMaxAMOProcessedTime() <= serializedSandboxErrorCache.LastProcessedTime)
			{
				return serializedSandboxErrorCache.ErrorCacheDictionary;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private DateTime GetMaxAMOProcessedTime()
	{
		DateTime dateTime = ((IEnumerable)amoDatabase.Dimensions).OfType<Dimension>().Max((Dimension d) => ((ProcessableMajorObject)d).LastProcessed);
		DateTime dateTime2 = ((IEnumerable)Cube.MeasureGroups).OfType<MeasureGroup>().Max((MeasureGroup mg) => ((ProcessableMajorObject)mg).LastProcessed);
		if (dateTime < dateTime2)
		{
			return dateTime2;
		}
		return dateTime;
	}

	private void UpgradeHierarchies(int origClientCompatLevel, int targetClientCompatLevel)
	{
		foreach (DataModelingTable table in Tables)
		{
			if (table.Hierarchies != null)
			{
				ICollection<DataModelingHierarchy> objectCollection = new List<DataModelingHierarchy>(table.Hierarchies);
				ICleaner<DataModelingHierarchyCollection, DataModelingHierarchy> hierarchyCollectionCleaner = DMHierarchyReaderWriterFactory.GetHierarchyCollectionCleaner(origClientCompatLevel, (CompatibilityType)0);
				hierarchyCollectionCleaner.Clean(table.Hierarchies, this);
				IWriter<ICollection<DataModelingHierarchy>, DataModelingHierarchy> hierarchyCollectionWriter = DMHierarchyReaderWriterFactory.GetHierarchyCollectionWriter(table, targetClientCompatLevel, (CompatibilityType)0);
				hierarchyCollectionWriter.WriteToServer(objectCollection, base.Sandbox);
			}
		}
	}

	private void UpgradeMeasures(int origClientCompatLevel, int targetClientCompatLevel)
	{
		if (Cube != null)
		{
			ICollection<DataModelingMeasure> objectCollection = new List<DataModelingMeasure>(Measures);
			ICleaner<IDataModelingMeasureCollection, DataModelingMeasure> measureCollectionCleaner = DMMeasureReaderWriterFactory.GetMeasureCollectionCleaner(origClientCompatLevel, (CompatibilityType)0);
			measureCollectionCleaner.Clean(Measures, this);
			IWriter<ICollection<DataModelingMeasure>, DataModelingMeasure> measureCollectionWriter = DMMeasureReaderWriterFactory.GetMeasureCollectionWriter(targetClientCompatLevel, (CompatibilityType)0);
			DMMeasureCollectionWriter dMMeasureCollectionWriter = measureCollectionWriter as DMMeasureCollectionWriter;
			dMMeasureCollectionWriter.IsUpgrading = true;
			dMMeasureCollectionWriter.WriteToServer(objectCollection, base.Sandbox);
		}
	}

	private void UpgradeRelationships(int origClientCompatLevel, int targetClientCompatLevel)
	{
		RelationshipGraph relationships = Relationships;
		ICollection<Relationship> objectCollection = new List<Relationship>(relationships.RelationshipCollection);
		ICleaner<ICollection<Relationship>, Relationship> relationshipCollectionCleaner = RelationshipReaderWriterFactory.GetRelationshipCollectionCleaner(origClientCompatLevel, (CompatibilityType)0);
		relationshipCollectionCleaner.Clean(relationships.RelationshipCollection, this);
		IWriter<ICollection<Relationship>, Relationship> relationshipCollectionWriter = RelationshipReaderWriterFactory.GetRelationshipCollectionWriter(targetClientCompatLevel, base.Sandbox.GetUpgradeClientCompatLevel(), (CompatibilityType)0);
		relationshipCollectionWriter.WriteToServer(objectCollection, base.Sandbox);
	}
}
