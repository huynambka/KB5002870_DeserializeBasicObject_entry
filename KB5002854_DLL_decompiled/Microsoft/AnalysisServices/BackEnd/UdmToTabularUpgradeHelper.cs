using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class UdmToTabularUpgradeHelper
{
	private readonly DataModelingSandbox _dataModelingSandbox;

	private readonly DataModelingSandboxAmo _dataModelingSandboxAmo;

	private readonly Model _model;

	private HashSet<Column> _uniqueColumns;

	private bool _cleanupAnnotations;

	private bool RequireProcessFull { get; set; }

	internal UdmToTabularUpgradeHelper(DataModelingSandbox sandbox, Model model, bool cleanupAnnotations = false)
	{
		Util.Verify(!sandbox.IsTabularMetadata);
		_dataModelingSandbox = sandbox;
		_dataModelingSandboxAmo = (DataModelingSandboxAmo)sandbox.Impl;
		_model = model;
		_uniqueColumns = new HashSet<Column>();
		_cleanupAnnotations = cleanupAnnotations;
		RequireProcessFull = false;
		Util.Verify(_dataModelingSandboxAmo.Cube != null, "Won't upgrade an empty database");
	}

	public static void UpgradeToTabular(string connectionString, string databaseName, bool cleanupAnnotations = false)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(connectionString);
		oleDbConnectionStringBuilder.Add("Initial Catalog", databaseName);
		bool requireProcessFull = false;
		using (DataModelingSandboxConnection sandboxConnectionInput = new DataModelingSandboxConnection(oleDbConnectionStringBuilder.ConnectionString))
		{
			using DataModelingSandbox dataModelingSandbox = DataModelingSandbox.CreateInstance("Connection Holder", sandboxConnectionInput);
			DataModelingKpi.GraphicSetProvider = new DummyKpiGraphicSetProvider();
			dataModelingSandbox.SandboxConnection.Open();
			dataModelingSandbox.Open(null, lightweight: true);
			Util.Verify(!dataModelingSandbox.IsTabularMetadata);
			DataModelingSandboxAmo dataModelingSandboxAmo = (DataModelingSandboxAmo)dataModelingSandbox.Impl;
			Util.Verify(dataModelingSandbox.AMOServer.Databases.FindByName(databaseName) == dataModelingSandboxAmo.Database);
			UpgradeToTabular(dataModelingSandbox, out requireProcessFull, cleanupAnnotations);
		}
		if (!requireProcessFull)
		{
			return;
		}
		Server val = new Server();
		try
		{
			((Server)val).Connect(oleDbConnectionStringBuilder.ConnectionString);
			Database val2 = val.Databases.FindByName(databaseName);
			foreach (Table item in (MetadataObjectCollection<Table, Model>)(object)val2.Model.Tables)
			{
				if ((int)((MetadataObjectCollection<Partition, Table>)(object)item.Partitions)[0].SourceType == 2)
				{
					((NamedMetadataObjectCollection<Table, Model>)(object)val2.Model.Tables)[((NamedMetadataObject)item).Name].RequestRefresh((RefreshType)1);
				}
			}
			val2.Model.RequestRefresh((RefreshType)3);
			val2.Model.SaveChanges();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void UpgradeToTabular(DataModelingSandbox sandbox, out bool requireProcessFull, bool cleanupAnnotations = false)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		try
		{
			Util.Verify(!sandbox.IsTabularMetadata);
			Database byName = sandbox.AMOServer.Databases.GetByName(sandbox.DatabaseName);
			Database val = ConvertDatabase((DataModelingSandboxAmo)sandbox.Impl, ((NamedComponent)byName).ID, ((NamedComponent)byName).Name, cleanupAnnotations, out requireProcessFull);
			XElement xElement = Scripter.ScriptUpgradeModelAsXElement(val.Model, ((NamedComponent)val).ID);
			string text = xElement.ToString();
			XmlaResultCollection val2 = ((Server)sandbox.AMOServer).Execute(text);
			if (!val2.ContainsErrors)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (XmlaResult item in (IEnumerable)val2)
			{
				XmlaResult val3 = item;
				foreach (XmlaMessage item2 in (IEnumerable)val3.Messages)
				{
					XmlaMessage val4 = item2;
					if (val4 is XmlaError)
					{
						stringBuilder.Append(val4.Description + Environment.NewLine);
					}
				}
			}
			throw new StorageException(stringBuilder.ToString());
		}
		catch (Exception)
		{
			throw;
		}
	}

	public static void FixupMeasuresInOldModel(string connectionString, string databaseName)
	{
		OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(connectionString);
		oleDbConnectionStringBuilder.Add("Initial Catalog", databaseName);
		using DataModelingSandboxConnection sandboxConnectionInput = new DataModelingSandboxConnection(oleDbConnectionStringBuilder.ConnectionString);
		using DataModelingSandbox dataModelingSandbox = DataModelingSandbox.CreateInstance("Connection Holder", sandboxConnectionInput);
		DataModelingKpi.GraphicSetProvider = new DummyKpiGraphicSetProvider();
		dataModelingSandbox.SandboxConnection.Open();
		dataModelingSandbox.Open();
		Util.Verify(!dataModelingSandbox.IsTabularMetadata);
		IDataModelingMeasureCollection measures = dataModelingSandbox.Measures;
		if (measures.Count == 0)
		{
			return;
		}
		using SandboxTransaction sandboxTransaction = dataModelingSandbox.CreateTransaction();
		DataModelingUserMeasure dataModelingUserMeasure = new DataModelingUserMeasure();
		dataModelingUserMeasure.Name = Guid.NewGuid().ToString();
		dataModelingUserMeasure.Table = measures[0].Table;
		dataModelingUserMeasure.Formula = "1";
		DataModelingUserMeasure item = dataModelingUserMeasure;
		dataModelingSandbox.Measures.Add(item);
		dataModelingSandbox.Measures.Remove(item);
		sandboxTransaction.Commit();
	}

	private void ConvertModel()
	{
		ConvertModelObject();
		foreach (DataModelingDataSourceAmo dataSource in _dataModelingSandbox.DataSources)
		{
			((MetadataObjectCollection<DataSource, Model>)(object)_model.DataSources).Add(ConvertDataSource(dataSource));
		}
		foreach (DataModelingTableAmo table in _dataModelingSandbox.Tables)
		{
			((MetadataObjectCollection<Table, Model>)(object)_model.Tables).Add(ConvertTable(table));
		}
		HashSet<Column> hashSet = new HashSet<Column>();
		foreach (Relationship item in _dataModelingSandbox.Relationships.RelationshipCollection)
		{
			SingleColumnRelationship val = ConvertRelationship(item);
			((MetadataObjectCollection<Relationship, Model>)(object)_model.Relationships).Add((Relationship)(object)val);
			hashSet.Add(val.ToColumn);
		}
		foreach (DataModelingPerspective perspective in _dataModelingSandbox.Perspectives)
		{
			((MetadataObjectCollection<Perspective, Model>)(object)_model.Perspectives).Add(ConvertPerspective(perspective));
		}
		ConvertRoles(_dataModelingSandbox).ForEach(delegate(ModelRole role)
		{
			((MetadataObjectCollection<ModelRole, Model>)(object)_model.Roles).Add(role);
		});
		foreach (Column uniqueColumn in _uniqueColumns)
		{
			if (!hashSet.Contains(uniqueColumn))
			{
				uniqueColumn.IsUnique = true;
				uniqueColumn.IsNullable = false;
			}
		}
	}

	private static void ConvertModel(DataModelingSandbox sandbox, Model model, bool cleanupAnnotations, out bool requireProcessFull)
	{
		UdmToTabularUpgradeHelper udmToTabularUpgradeHelper = new UdmToTabularUpgradeHelper(sandbox, model, cleanupAnnotations);
		udmToTabularUpgradeHelper.ConvertModel();
		requireProcessFull = udmToTabularUpgradeHelper.RequireProcessFull;
	}

	private static Database ConvertDatabase(DataModelingSandboxAmo sandboxImpl, string dbId, string dbName, bool cleanupAnnotations, out bool requireProcessFull)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		Database val = new Database();
		((NamedComponent)val).Description = ((NamedComponent)sandboxImpl.Database).Description;
		((NamedComponent)val).ID = dbId;
		((NamedComponent)val).Name = dbName;
		((Database)val).StorageEngineUsed = (StorageEngineUsed)3;
		((Database)val).Language = ((Database)sandboxImpl.Database).Language;
		Database val2 = val;
		val2.Model = new Model();
		ConvertModel(sandboxImpl.Sandbox, val2.Model, cleanupAnnotations, out requireProcessFull);
		return val2;
	}

	private string ConvertLinguisticSchema(string linguisticSchema)
	{
		XDocument xDocument = XDocument.Parse(linguisticSchema);
		XElement xElement = null;
		if (xDocument.Root.Name == "LinguisticSchemas")
		{
			xDocument.Root.Name = "LinguisticMetadata";
			xElement = xDocument.Root;
		}
		else
		{
			if (!(xDocument.Root.Name == "LinguisticSchema"))
			{
				throw new NotSupportedException();
			}
			xElement = new XElement("LinguisticMetadata");
			xElement.Add(xDocument.Root);
		}
		using StringWriter stringWriter = new StringWriter();
		using (XmlWriter writer = XmlWriter.Create(stringWriter, new XmlWriterSettings
		{
			Indent = false,
			OmitXmlDeclaration = true
		}))
		{
			xElement.WriteTo(writer);
		}
		return stringWriter.ToString();
	}

	private void ConvertModelObject()
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected I4, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		((NamedMetadataObject)_model).Name = _dataModelingSandbox.ModelName;
		_model.Description = ((_dataModelingSandboxAmo.Cube != null) ? ((NamedComponent)_dataModelingSandboxAmo.Cube).Description : null);
		if (_dataModelingSandboxAmo.Cube != null && _dataModelingSandboxAmo.Cube.Language != 0)
		{
			_model.Culture = CultureInfo.GetCultureInfo(_dataModelingSandboxAmo.Cube.Language).ToString();
			_model.Collation = _dataModelingSandboxAmo.Cube.Collation;
		}
		else
		{
			_model.Culture = CultureInfo.GetCultureInfo(((Database)_dataModelingSandboxAmo.Database).Language).ToString();
			_model.Collation = ((Database)_dataModelingSandboxAmo.Database).Collation;
		}
		string annotation = _dataModelingSandbox.GetAnnotation("LinguisticSchemas");
		if (!string.IsNullOrEmpty(annotation))
		{
			Culture val = new Culture();
			((NamedMetadataObject)val).Name = _model.Culture;
			Culture val2 = val;
			((MetadataObjectCollection<Culture, Model>)(object)_model.Cultures).Add(val2);
			LinguisticMetadata val3 = new LinguisticMetadata();
			val3.Content = ConvertLinguisticSchema(annotation);
			val2.LinguisticMetadata = val3;
		}
		DirectQueryMode directQueryMode = _dataModelingSandboxAmo.Database.DirectQueryMode;
		switch ((int)directQueryMode)
		{
		case 0:
		case 1:
			_model.DefaultMode = (ModeType)0;
			break;
		case 2:
		case 3:
			_model.DefaultMode = (ModeType)1;
			break;
		default:
			throw new NotSupportedException();
		}
		ConvertAnnotations<Model>((NamedMetadataObjectCollection<Annotation, Model>)(object)_model.Annotations, ((ModelComponent)((DataModelingSandboxAmo)_dataModelingSandbox.Impl).Cube).Annotations);
	}

	private DataSource ConvertDataSource(DataModelingDataSourceAmo dataModelingDataSourceAmo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		DataSource aMODataSource = dataModelingDataSourceAmo.AMODataSource;
		ProviderDataSource val = new ProviderDataSource();
		val.Account = aMODataSource.ImpersonationInfo.Account;
		val.ConnectionString = aMODataSource.ConnectionString;
		((DataSource)val).Description = ((NamedComponent)aMODataSource).Description;
		val.ImpersonationMode = ConvertImpersonationMode(aMODataSource.ImpersonationInfo.ImpersonationMode);
		val.Isolation = ConvertIsolation(aMODataSource.Isolation);
		val.MaxConnections = aMODataSource.MaxActiveConnections;
		((NamedMetadataObject)val).Name = ((NamedComponent)aMODataSource).Name;
		val.Password = aMODataSource.ImpersonationInfo.Password;
		val.Provider = aMODataSource.ManagedProvider;
		val.Timeout = (int)aMODataSource.Timeout.TotalSeconds;
		ProviderDataSource val2 = val;
		ConvertAnnotations<DataSource>((NamedMetadataObjectCollection<Annotation, DataSource>)(object)((DataSource)val2).Annotations, ((ModelComponent)aMODataSource).Annotations);
		return (DataSource)(object)val2;
	}

	private DatasourceIsolation ConvertIsolation(DataSourceIsolation dataSourceIsolation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		return (DatasourceIsolation)((int)dataSourceIsolation switch
		{
			0 => 1, 
			1 => 2, 
			_ => throw new NotSupportedException(), 
		});
	}

	private ImpersonationMode ConvertImpersonationMode(ImpersonationMode impersonationMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		return (ImpersonationMode)((int)impersonationMode switch
		{
			0 => 1, 
			4 => 2, 
			2 => 3, 
			3 => 4, 
			1 => 5, 
			5 => 6, 
			_ => throw new NotSupportedException(), 
		});
	}

	private static bool IsCalcPartition(DataModelingPartition dataModelingPartition)
	{
		if (dataModelingPartition.Table.IsCalculated)
		{
			return true;
		}
		TabularBinding source = ((DataModelingPartitionAmo)dataModelingPartition).AMOPartition.Source;
		QueryBinding val = (QueryBinding)(object)((source is QueryBinding) ? source : null);
		if (val != null && string.Equals(val.DataSourceID, ".", StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	private Table ConvertTable(DataModelingTableAmo amoTbl)
	{
		Table val = ConvertTableObject(amoTbl);
		if (!amoTbl.IsPushedData)
		{
			foreach (DataModelingPartition partition in amoTbl.Partitions)
			{
				if (IsCalcPartition(partition))
				{
					throw new NotSupportedException("Upgrading calculated tables is not supported");
				}
				((MetadataObjectCollection<Partition, Table>)(object)val.Partitions).Add(ConvertPartition(partition));
			}
		}
		else
		{
			((MetadataObjectCollection<Partition, Table>)(object)val.Partitions).Add(CreatePastedTablePartition(amoTbl.Partitions[0]));
			CreatePastedTableColumns(amoTbl, val);
		}
		ConvertColumns(amoTbl, val);
		foreach (DataModelingHierarchy hierarchy in amoTbl.Hierarchies)
		{
			((MetadataObjectCollection<Hierarchy, Table>)(object)val.Hierarchies).Add(ConvertHierarchy(hierarchy, val.Columns));
		}
		foreach (DataModelingMeasure measure in amoTbl.Measures)
		{
			((MetadataObjectCollection<Measure, Table>)(object)val.Measures).Add(ConvertMeasure(measure));
		}
		return val;
	}

	private Partition CreatePastedTablePartition(DataModelingPartition dataModelingPartition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		Partition val = new Partition();
		((NamedMetadataObject)val).Name = dataModelingPartition.Name;
		Partition val2 = val;
		DataModelingTableAmo dataModelingTableAmo = dataModelingPartition.Table as DataModelingTableAmo;
		if (dataModelingTableAmo.HasPushedDataInDsv)
		{
			val2.Source = (PartitionSource)new CalculatedPartitionSource();
			DataSourceView val3 = _dataModelingSandboxAmo.Database.DataSourceViews[0];
			DataTable dataTable = val3.Schema.Tables[dataModelingPartition.Table.DBTableName];
			PushedDataInfo pushedDataInfo = new PushedDataInfo(PushedDataInfo.PasteType.PasteCreate, CopyPasteActionType.Embedding);
			PushedDataSource pushedDataSource = new PushedDataSource(_dataModelingSandbox, dataTable, recordColumnDataType: false);
			CreateTableParameters createTableParameters = new CreateTableParameters();
			createTableParameters.tableName = dataModelingPartition.Table.Name;
			DataModelingColumn[] array = dataModelingPartition.Table.Columns.Where((DataModelingColumn c) => !c.IsRowNumber && !c.IsCalculated).ToArray();
			createTableParameters.columnNames = new string[array.Count()];
			createTableParameters.columnTypes = new OleDbType[array.Count()];
			createTableParameters.columnFormats = new FormatInformation[array.Count()];
			for (int num = 0; num < array.Count(); num++)
			{
				DataModelingColumn dataModelingColumn = array[num];
				if (!dataModelingColumn.IsRowNumber)
				{
					createTableParameters.columnNames[num] = dataModelingColumn.Name;
					createTableParameters.columnTypes[num] = dataModelingColumn.DataType;
					createTableParameters.columnFormats[num] = dataModelingColumn.FormatInformation;
				}
			}
			createTableParameters.pushedDataSource = pushedDataSource;
			createTableParameters.pushedDataInfo = pushedDataInfo;
			string expression = PushedDataTableImplTabular.CreateDaxExpression(createTableParameters, ((Database)_dataModelingSandboxAmo.Database).Language);
			((CalculatedPartitionSource)val2.Source).Expression = expression;
			RequireProcessFull = true;
		}
		return val2;
	}

	private void ConvertColumns(DataModelingTableAmo dataModelingTableAmo, Table tomTable)
	{
		foreach (DataModelingColumnAmo column in dataModelingTableAmo.Columns)
		{
			if (!column.IsRowNumber)
			{
				ConvertColumn(column, tomTable);
			}
		}
		foreach (DataModelingColumnAmo column2 in dataModelingTableAmo.Columns)
		{
			if (!string.IsNullOrEmpty(column2.SortByColumnName))
			{
				Column val = ((NamedMetadataObjectCollection<Column, Table>)(object)tomTable.Columns)[column2.Name];
				Util.DebugVerify(val.IsAvailableInMDX);
				val.SortByColumn = ((NamedMetadataObjectCollection<Column, Table>)(object)tomTable.Columns)[column2.SortByColumnName];
			}
		}
	}

	private void CreatePastedTableColumns(DataModelingTableAmo dataModelingTableAmo, Table tomTable)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (((MetadataObjectCollection<Partition, Table>)(object)tomTable.Partitions)[0].Source == null)
		{
			return;
		}
		string expression = ((CalculatedPartitionSource)((MetadataObjectCollection<Partition, Table>)(object)tomTable.Partitions)[0].Source).Expression;
		AdomdDataReader val = _dataModelingSandbox.AdomdConnectionManager.ExecuteReader($"EVALUATE {expression}");
		try
		{
			for (int i = 0; i < val.FieldCount; i++)
			{
				CalculatedTableColumn val2 = new CalculatedTableColumn();
				val2.SourceColumn = val.GetName(i);
				((NamedMetadataObject)val2).Name = dataModelingTableAmo.Columns[i].Name;
				CalculatedTableColumn val3 = val2;
				((MetadataObjectCollection<Column, Table>)(object)tomTable.Columns).Add((Column)(object)val3);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Table ConvertTableObject(DataModelingTableAmo dataModelingTableAmo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		Table val = new Table();
		val.Description = dataModelingTableAmo.Description;
		val.IsHidden = dataModelingTableAmo.IsPrivate;
		((NamedMetadataObject)val).Name = dataModelingTableAmo.Name;
		val.DataCategory = ConvertTableType(dataModelingTableAmo.Type);
		Table val2 = val;
		DataSourceViewCollection dataSourceViews = _dataModelingSandboxAmo.Database.DataSourceViews;
		DataSourceView val3 = ((((ModelComponentCollection)dataSourceViews).Count > 0) ? dataSourceViews[0] : null);
		if (val3 != null && val3.Schema.Tables.Contains(dataModelingTableAmo.Id))
		{
			DataTable dataTable = val3.Schema.Tables[dataModelingTableAmo.Id];
			ConvertExtendedProperties<Table>((NamedMetadataObjectCollection<Annotation, Table>)(object)val2.Annotations, dataTable.ExtendedProperties);
		}
		ConvertAnnotations<Table>((NamedMetadataObjectCollection<Annotation, Table>)(object)val2.Annotations, ((ModelComponent)dataModelingTableAmo.CubeDimension).Annotations);
		return val2;
	}

	private string ConvertTableType(DataModelingTableType dataModelingTableType)
	{
		return dataModelingTableType switch
		{
			DataModelingTableType.Date => ((object)(DimensionType)1).ToString(), 
			DataModelingTableType.Regular => null, 
			_ => throw new NotSupportedException(), 
		};
	}

	private string GetPartitionQueryFromDsv(DataModelingPartition dataModelingPartition)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Partition aMOPartition = ((DataModelingPartitionAmo)dataModelingPartition).AMOPartition;
		DsvTableBinding val = (DsvTableBinding)aMOPartition.Source;
		DataTable dataTable = aMOPartition.DataSourceView.Schema.Tables[val.TableID];
		string text = (string)dataTable.ExtendedProperties["QueryDefinition"];
		if (string.IsNullOrEmpty(text))
		{
			string text2 = (string)dataTable.ExtendedProperties["DbSchemaName"];
			string text3 = (string)dataTable.ExtendedProperties["DbTableName"];
			if (string.IsNullOrEmpty(text2))
			{
				return $"select * from [{text3}]";
			}
			return $"select * from [{text2}].[{text3}]";
		}
		return text;
	}

	private string GetPartitionQuery(DataModelingPartition dataModelingPartition)
	{
		TabularBinding source = ((DataModelingPartitionAmo)dataModelingPartition).AMOPartition.Source;
		DsvTableBinding val = (DsvTableBinding)(object)((source is DsvTableBinding) ? source : null);
		if (val != null)
		{
			return GetPartitionQueryFromDsv(dataModelingPartition);
		}
		return dataModelingPartition.Query;
	}

	private Partition ConvertPartition(DataModelingPartition dataModelingPartition)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected I4, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		Partition aMOPartition = ((DataModelingPartitionAmo)dataModelingPartition).AMOPartition;
		DataSource dataSource = aMOPartition.DataSource;
		Partition val = new Partition();
		val.Description = dataModelingPartition.Description;
		((NamedMetadataObject)val).Name = dataModelingPartition.Name;
		DirectQueryUsage queryUsage = dataModelingPartition.QueryUsage;
		switch ((int)queryUsage)
		{
		case 1:
			val.Mode = (ModeType)0;
			break;
		case 2:
			val.Mode = (ModeType)1;
			break;
		case 0:
			if (dataModelingPartition.Table.IsLinkedTable || dataModelingPartition.Table.IsPushedData)
			{
				val.Mode = (ModeType)0;
			}
			else
			{
				val.Mode = (ModeType)2;
			}
			break;
		default:
			throw new NotSupportedException();
		}
		if (dataSource != null)
		{
			QueryPartitionSource val2 = new QueryPartitionSource();
			val2.DataSource = ((NamedMetadataObjectCollection<DataSource, Model>)(object)_model.DataSources)[((NamedComponent)dataSource).Name];
			val2.Query = GetPartitionQuery(dataModelingPartition);
			val.Source = (PartitionSource)(object)val2;
		}
		ConvertAnnotations<Partition>((NamedMetadataObjectCollection<Annotation, Partition>)(object)val.Annotations, ((ModelComponent)((DataModelingPartitionAmo)dataModelingPartition).AMOPartition).Annotations);
		return val;
	}

	private static bool HasOneToOneAttributeRelationship(DimensionAttribute primaryAttr, DimensionAttribute foreignAttr)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		AttributeRelationship val = primaryAttr.AttributeRelationships.Find(((NamedComponent)foreignAttr).ID);
		if (val != null)
		{
			return (int)val.Cardinality == 1;
		}
		return false;
	}

	private static bool IsUnique(DataModelingColumnAmo amoCol)
	{
		DimensionAttribute attribute = amoCol.Attribute;
		Dimension parent = attribute.Parent;
		DimensionAttribute keyAttribute = parent.KeyAttribute;
		foreach (DimensionAttribute item in from DimensionAttribute a in (IEnumerable)parent.Attributes
			where (int)a.Type == 237 || a == keyAttribute
			select a)
		{
			if (attribute == item || HasOneToOneAttributeRelationship(item, attribute))
			{
				return true;
			}
		}
		return false;
	}

	private void ConvertColumn(DataModelingColumnAmo dataModelingColumnAmo, Table tomTable)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		Util.DebugVerify(!dataModelingColumnAmo.IsRowNumber);
		bool isCalculated = dataModelingColumnAmo.IsCalculated;
		DimensionAttribute attribute = dataModelingColumnAmo.Attribute;
		Binding source = attribute.KeyColumns[0].Source;
		ColumnBinding val = (ColumnBinding)(object)((source is ColumnBinding) ? source : null);
		Column val2 = null;
		if (isCalculated)
		{
			val2 = (Column)new CalculatedColumn();
			((CalculatedColumn)val2).IsDataTypeInferred = dataModelingColumnAmo.IsAutoDataType;
			((CalculatedColumn)val2).Expression = dataModelingColumnAmo.Expression;
			((MetadataObjectCollection<Column, Table>)(object)tomTable.Columns).Add(val2);
		}
		else
		{
			string sourceColumn = ((val != null) ? val.ColumnID : null);
			if (dataModelingColumnAmo.Table.HasPushedDataInDsv)
			{
				val2 = ((NamedMetadataObjectCollection<Column, Table>)(object)tomTable.Columns)[dataModelingColumnAmo.Name];
			}
			else
			{
				val2 = (Column)new DataColumn();
				((DataColumn)val2).SourceColumn = sourceColumn;
				((MetadataObjectCollection<Column, Table>)(object)tomTable.Columns).Add(val2);
			}
		}
		if ((int)attribute.Type == 239)
		{
			val2.DataCategory = attribute.ExtendedType;
		}
		else if ((int)attribute.Type != 180 && (int)attribute.Type != 237)
		{
			val2.DataCategory = ((object)attribute.Type).ToString();
		}
		val2.SummarizeBy = ConvertEnum<AggregateFunction>((Enum)(object)dataModelingColumnAmo.DefaultAggregation);
		val2.TableDetailPosition = dataModelingColumnAmo.TableDetailPosition ?? (-1);
		val2.Description = dataModelingColumnAmo.Description;
		val2.FormatString = dataModelingColumnAmo.FormatString;
		val2.KeepUniqueRows = ConvertGroupingBehavior(attribute.GroupingBehavior);
		val2.IsDefaultImage = dataModelingColumnAmo.RepresentativeImage;
		val2.IsHidden = dataModelingColumnAmo.IsPrivate;
		val2.IsAvailableInMDX = dataModelingColumnAmo.Attribute.AttributeHierarchyEnabled;
		((NamedMetadataObject)val2).Name = dataModelingColumnAmo.Name;
		val2.IsKey = dataModelingColumnAmo.IsPrimaryKey;
		if (!val2.IsKey && IsUnique(dataModelingColumnAmo))
		{
			_uniqueColumns.Add(val2);
		}
		if (!isCalculated || !dataModelingColumnAmo.IsAutoDataType)
		{
			val2.DataType = DatabaseModelUtil.ConvertToDataType(dataModelingColumnAmo.DataType);
		}
		if (attribute.VisualizationProperties != null)
		{
			val2.Alignment = ConvertEnum<Alignment>((Enum)(object)attribute.VisualizationProperties.Alignment);
			val2.IsDefaultLabel = attribute.VisualizationProperties.DisplayKeyPosition != -1;
		}
		ConvertAnnotations<Column>((NamedMetadataObjectCollection<Annotation, Column>)(object)val2.Annotations, ((ModelComponent)dataModelingColumnAmo.Attribute).Annotations);
	}

	private bool ConvertGroupingBehavior(GroupingBehavior groupingBehavior)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		return (int)groupingBehavior switch
		{
			0 => false, 
			1 => true, 
			_ => throw new NotSupportedException(), 
		};
	}

	private DestType ConvertEnum<DestType>(Enum srcValue) where DestType : struct
	{
		try
		{
			return (DestType)Enum.Parse(typeof(DestType), srcValue.ToString(), ignoreCase: true);
		}
		catch (Exception)
		{
			throw new NotSupportedException();
		}
	}

	private Hierarchy ConvertHierarchy(DataModelingHierarchy dataModelingHierarchy, ColumnCollection tomColumns)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		Hierarchy val = new Hierarchy();
		val.Description = dataModelingHierarchy.Description;
		val.IsHidden = false;
		((NamedMetadataObject)val).Name = dataModelingHierarchy.Name;
		Hierarchy val2 = val;
		int num = 0;
		foreach (DataModelingHierarchyLevel level in dataModelingHierarchy.Levels)
		{
			Level val3 = new Level();
			val3.Column = ((NamedMetadataObjectCollection<Column, Table>)(object)tomColumns)[level.ColumnRef.ColumnName];
			val3.Description = level.Description;
			val3.Ordinal = num;
			((NamedMetadataObject)val3).Name = level.Name;
			Level val4 = val3;
			((MetadataObjectCollection<Level, Hierarchy>)(object)val2.Levels).Add(val4);
			num++;
		}
		return val2;
	}

	internal static string GetFormatString(DataModelingMeasure dmMeasure)
	{
		return dmMeasure.FormatInformation?.FormatStringForCaptions;
	}

	private Measure ConvertMeasure(DataModelingMeasure dataModelingMeasure)
	{
		Measure val = DataModelingMeasureCollectionTabular.CreateTOMMeasure(dataModelingMeasure);
		if (dataModelingMeasure is DataModelingKpi modelingKpi)
		{
			val.KPI = DataModelingMeasureCollectionTabular.CreateTOMKPI(modelingKpi, val);
		}
		return val;
	}

	private SingleColumnRelationship ConvertRelationship(Relationship dmRel)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		SingleColumnRelationship val = RelationshipO16TabularWriterStrategy.ConvertRelationship(dmRel, _model);
		if ((int)val.FromCardinality == 1 && (int)val.ToCardinality == 1)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Cannot upgrade relationship '{0}' because it is one-to-one", ((NamedMetadataObject)val).Name));
		}
		return val;
	}

	private Perspective ConvertPerspective(DataModelingPerspective dataModelingPerspective)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		Perspective val = new Perspective();
		val.Description = dataModelingPerspective.Description;
		((NamedMetadataObject)val).Name = dataModelingPerspective.Name;
		Perspective val2 = val;
		List<DataModelingTable> perspectiveTables = dataModelingPerspective.GetPerspectiveTables();
		foreach (DataModelingTable item in perspectiveTables)
		{
			PerspectiveTable val3 = new PerspectiveTable();
			((NamedMetadataObject)val3).Name = item.Name;
			val3.Table = ((NamedMetadataObjectCollection<Table, Model>)(object)_model.Tables)[item.Name];
			PerspectiveTable val4 = val3;
			foreach (ColumnRef item2 in dataModelingPerspective.GetReferencesByTable(item.Name).OfType<ColumnRef>())
			{
				PerspectiveColumn val5 = new PerspectiveColumn();
				((NamedMetadataObject)val5).Name = item2.ColumnName;
				val5.Column = ((NamedMetadataObjectCollection<Column, Table>)(object)((NamedMetadataObjectCollection<Table, Model>)(object)_model.Tables)[item.Name].Columns)[item2.ColumnName];
				((MetadataObjectCollection<PerspectiveColumn, PerspectiveTable>)(object)val4.PerspectiveColumns).Add(val5);
			}
			foreach (MeasureRef item3 in dataModelingPerspective.GetReferencesByTable(item.Name).OfType<MeasureRef>())
			{
				PerspectiveMeasure val6 = new PerspectiveMeasure();
				((NamedMetadataObject)val6).Name = item3.MeasureName;
				val6.Measure = ((NamedMetadataObjectCollection<Measure, Table>)(object)((NamedMetadataObjectCollection<Table, Model>)(object)_model.Tables)[item.Name].Measures)[item3.MeasureName];
				((MetadataObjectCollection<PerspectiveMeasure, PerspectiveTable>)(object)val4.PerspectiveMeasures).Add(val6);
			}
			foreach (HierarchyRef item4 in dataModelingPerspective.GetReferencesByTable(item.Name).OfType<HierarchyRef>())
			{
				PerspectiveHierarchy val7 = new PerspectiveHierarchy();
				((NamedMetadataObject)val7).Name = item4.HierarchyName;
				val7.Hierarchy = ((NamedMetadataObjectCollection<Hierarchy, Table>)(object)((NamedMetadataObjectCollection<Table, Model>)(object)_model.Tables)[item.Name].Hierarchies)[item4.HierarchyName];
				((MetadataObjectCollection<PerspectiveHierarchy, PerspectiveTable>)(object)val4.PerspectiveHierarchies).Add(val7);
			}
			((MetadataObjectCollection<PerspectiveTable, Perspective>)(object)val2.PerspectiveTables).Add(val4);
		}
		return val2;
	}

	private List<ModelRole> ConvertRoles(DataModelingSandbox dataModelingSandbox)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		List<ModelRole> list = new List<ModelRole>();
		foreach (DataModelingRole dataModelingRole in dataModelingSandbox.Roles)
		{
			ModelRole val = new ModelRole();
			((NamedMetadataObject)val).Name = dataModelingRole.Name;
			val.Description = dataModelingRole.Description;
			ModelRole tomModelRole = val;
			tomModelRole.ModelPermission = (ModelPermission)Enum.Parse(typeof(ModelPermission), dataModelingRole.Permission.ToString());
			foreach (DataModelingRoleExternalMember externalMember in dataModelingRole.ExternalMembers)
			{
				ExternalModelRoleMember val2 = new ExternalModelRoleMember();
				((NamedMetadataObject)val2).Name = externalMember.Name;
				val2.IdentityProvider = externalMember.IdentityProvider;
				((MetadataObjectCollection<ModelRoleMember, ModelRole>)(object)tomModelRole.Members).Add((ModelRoleMember)(object)val2);
			}
			foreach (DataModelingRoleMember member in dataModelingRole.Members)
			{
				WindowsModelRoleMember val3 = new WindowsModelRoleMember();
				((ModelRoleMember)val3).MemberName = member.Name;
				((ModelRoleMember)val3).MemberID = member.Sid;
				((MetadataObjectCollection<ModelRoleMember, ModelRole>)(object)tomModelRole.Members).Add((ModelRoleMember)(object)val3);
			}
			foreach (DataModelingTable dataModelingTable in dataModelingSandbox.Tables)
			{
				dataModelingTable.Permissions.Where((DataModelingTablePermission e) => e.RoleId == dataModelingRole.Id).ToList().ForEach(delegate(DataModelingTablePermission perm)
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Expected O, but got Unknown
					TablePermission val4 = new TablePermission();
					val4.Table = ((NamedMetadataObjectCollection<Table, Model>)(object)_model.Tables)[dataModelingTable.Name];
					val4.FilterExpression = perm.AllowedRowsExpression;
					((MetadataObjectCollection<TablePermission, ModelRole>)(object)tomModelRole.TablePermissions).Add(val4);
				});
			}
			list.Add(tomModelRole);
		}
		return list;
	}

	private void ConvertAnnotations<T>(NamedMetadataObjectCollection<Annotation, T> tomAnnotations, AnnotationCollection amoAnnotations) where T : MetadataObject
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		foreach (Annotation item in (IEnumerable)amoAnnotations)
		{
			Annotation val = item;
			if ((!_cleanupAnnotations || !(val.Name == "Format") || FormatInformation.RequiresSerializationToAnnotation(FormatInformation.ConvertFromXmlString(val.Value.OuterXml))) && (!_cleanupAnnotations || !Annotations.MarkedForRemoval.Contains(val.Name)))
			{
				Annotation val2 = new Annotation();
				((NamedMetadataObject)val2).Name = val.Name;
				val2.Value = ((val.Value != null) ? val.Value.OuterXml : null);
				Annotation val3 = val2;
				((MetadataObjectCollection<Annotation, T>)(object)tomAnnotations).Add(val3);
			}
		}
	}

	private void ConvertExtendedProperties<T>(NamedMetadataObjectCollection<Annotation, T> tomAnnotations, PropertyCollection amoExtendedProperties) where T : MetadataObject
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		foreach (object key in amoExtendedProperties.Keys)
		{
			string text = DataModelingTableTabular.AnnotationForExtendedProperty(key.ToString());
			if (!_cleanupAnnotations || !Annotations.MarkedForRemoval.Contains(text))
			{
				Annotation val = new Annotation();
				((NamedMetadataObject)val).Name = text;
				val.Value = amoExtendedProperties[key].ToString();
				Annotation val2 = val;
				((MetadataObjectCollection<Annotation, T>)(object)tomAnnotations).Add(val2);
			}
		}
	}
}
