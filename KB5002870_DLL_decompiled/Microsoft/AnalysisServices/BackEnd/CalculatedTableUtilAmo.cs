using System;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CalculatedTableUtilAmo : CalculatedTableUtil
{
	public const string CalcTableDataSourceId = ".";

	private DataModelingSandboxAmo SandboxImpl => (DataModelingSandboxAmo)base.Sandbox.Impl;

	public CalculatedTableUtilAmo(DataModelingSandboxAmo impl)
		: base(impl.Sandbox)
	{
	}

	protected override string CreateTableInternal(string tableName, string description, string query)
	{
		string newID = ((NamedComponentCollection)SandboxImpl.Database.Dimensions).GetNewID(tableName.Replace(" ", "_") + "_" + Guid.NewGuid().ToString());
		Dimension val = CreateDimension(tableName, description, newID);
		CreateMeasureGroup(val, query);
		return ((NamedComponent)val).Name;
	}

	public override void UpdateCalcTableQuery(string tableName, string query)
	{
		UpdateMeasureGroup(tableName, query);
	}

	private MeasureGroup CreateMeasureGroup(Dimension dimension, string query)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)SandboxImpl.Cube.MeasureGroups).GetNewName(((NamedComponent)dimension).Name);
		MeasureGroup val = SandboxImpl.Cube.MeasureGroups.Add(newName, ((NamedComponent)dimension).ID);
		val.StorageMode = (StorageMode)3;
		val.ErrorConfiguration = new ErrorConfiguration();
		val.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		val.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		val.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		Measure val2 = DataModelingCube.AddDefaultMeasure(val);
		val2.Source = CreateRowBindingDataItem();
		val2.Visible = false;
		CubeDimension val3 = SandboxImpl.Cube.Dimensions.Add(((NamedComponent)dimension).ID);
		DegenerateMeasureGroupDimension val4 = new DegenerateMeasureGroupDimension(((NamedComponent)val3).ID);
		val4.ShareDimensionStorage = (StorageSharingMode)1;
		val.Dimensions.Add((MeasureGroupDimension)(object)val4);
		DimensionAttribute keyAttribute = val3.Dimension.KeyAttribute;
		MeasureGroupAttribute val5 = ((RegularMeasureGroupDimension)val4).Attributes.Add(((NamedComponent)keyAttribute).ID);
		val5.Type = (MeasureGroupAttributeType)1;
		val5.KeyColumns.Add(new DataItem(((NamedComponent)val3).Name, ((NamedComponent)keyAttribute).Name, OleDbType.Integer));
		Partition val6 = val.Partitions.Add(((NamedComponent)dimension).Name, ((NamedComponent)dimension).ID);
		val6.StorageMode = (StorageMode)3;
		val6.Source = (TabularBinding)new QueryBinding(".", query);
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)1);
		});
		return val;
	}

	private static DataItem CreateRowBindingDataItem()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		RowBinding val = new RowBinding();
		val.TableID = "TableID";
		DataItem val2 = new DataItem();
		val2.DataType = OleDbType.BigInt;
		val2.DataSize = 8;
		val2.Source = (Binding)(object)val;
		return val2;
	}

	private Dimension CreateDimension(string tableName, string description, string tableID)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		Database database = SandboxImpl.Database;
		((NamedComponentCollection)database.Dimensions).GetNewName(tableName);
		Dimension dim = database.Dimensions.Add(tableName, tableID);
		((NamedComponent)dim).Description = description;
		dim.StorageMode = (DimensionStorageMode)2;
		dim.UnknownMember = (UnknownMemberBehavior)3;
		dim.UnknownMemberName = null;
		dim.ErrorConfiguration = new ErrorConfiguration();
		dim.ErrorConfiguration.KeyNotFound = (ErrorOption)0;
		dim.ErrorConfiguration.NullKeyNotAllowed = (ErrorOption)2;
		dim.ErrorConfiguration.KeyDuplicate = (ErrorOption)2;
		QueryBinding source = new QueryBinding(".", string.Empty);
		dim.Source = (Binding)(object)source;
		DimensionAttribute val = AddRowNumberAttribute(dim);
		_ = val.AttributeRelationships;
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			((MajorObject)dim).Update((UpdateOptions)1);
		});
		return dim;
	}

	private DimensionAttribute CreateDimensionAttribute(string attrName, OleDbType attrType, Dimension dimension)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		string syntacticallyValidName = Utils.GetSyntacticallyValidName(attrName, typeof(DimensionAttribute), (ModelType)1, base.Sandbox.DatabaseCompatibilityLevel);
		DimensionAttribute val = new DimensionAttribute(((NamedComponentCollection)dimension.Attributes).GetNewName(syntacticallyValidName), ((NamedComponentCollection)dimension.Attributes).GetNewID(syntacticallyValidName));
		DataItem val2 = new DataItem((Binding)null, attrType);
		val2.NullProcessing = (NullProcessing)0;
		val.KeyColumns.Add(val2);
		val.OrderBy = (OrderBy)0;
		return val;
	}

	private void UpdateMeasureGroup(string tableName, string query)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		string id = base.Sandbox.Tables[tableName].Id;
		MeasureGroup val = SandboxImpl.Cube.MeasureGroups[id];
		Partition val2 = val.Partitions[id];
		val2.StorageMode = (StorageMode)3;
		val2.Source = (TabularBinding)new QueryBinding(".", query);
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)1);
		});
	}

	private static DimensionAttribute AddRowNumberAttribute(Dimension dim)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string newName = ((NamedComponentCollection)dim.Attributes).GetNewName(DataModelingColumn.RowNumberColumn);
		DimensionAttribute val = dim.Attributes.Add(newName);
		RowNumberBinding source = new RowNumberBinding();
		DataItem val2 = new DataItem();
		val2.DataType = OleDbType.Integer;
		val2.DataSize = 4;
		val2.Source = (Binding)(object)source;
		val2.NullProcessing = (NullProcessing)1;
		val.KeyColumns.Add(val2);
		val.Type = (AttributeType)237;
		val.OrderBy = (OrderBy)0;
		val.AttributeHierarchyVisible = false;
		val.Usage = (AttributeUsage)1;
		return val;
	}
}
