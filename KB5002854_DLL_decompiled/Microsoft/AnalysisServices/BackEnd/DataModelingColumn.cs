using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingColumn : IDataModelingColumn, IDataModelingObject, ITranslatableObject, IDataModelingCompatibilityObject, IDisposable
{
	public const string DefaultRowNumberColumnName_XL = "__XL_RowNumber";

	protected const int DefaultDetailsOffValue = -1;

	private const int DefaultDetailsOnValue = 0;

	public static readonly string RowNumberColumn = "RowNumber";

	private DataModelingTable table;

	private bool disposed;

	private bool isNewCalculated;

	protected OleDbType calcColDataType;

	private string friendlyName;

	private FormatInformation formatInformation;

	private readonly bool isCalculated;

	private DataModelingTranslationCollection translations;

	private bool _isUniqueCache;

	private bool _isUniqueCacheSet;

	private object _isUniqueLock = new object();

	public bool IsCalculatedTableNormalColumn
	{
		get
		{
			if (Table.IsCalculated)
			{
				return !IsCalculated;
			}
			return false;
		}
	}

	internal abstract string FormatString { get; }

	public string DBTableName => Table.DBTableName;

	public abstract string DBColumnName { get; }

	public string Name
	{
		get
		{
			return GetName();
		}
		set
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected O, but got Unknown
			//IL_0111: Expected O, but got Unknown
			string name = GetName();
			if (!string.Equals(name, value, StringComparison.Ordinal))
			{
				if (!IsCalculated)
				{
					Sandbox.AddTableDataSourceModifiedAnnotation(Table.Id);
				}
				Util.DebugVerify(!isNewCalculated, "Brand new calc columns should not be renamed, just set the right name on creation");
				if (IsRowNumber)
				{
					throw new StorageException(StorageSR.RenameDeleteRowNumberColumnNotAllowed);
				}
				DataModelingColumn dataModelingColumn = table.Columns[value];
				if (dataModelingColumn != null && dataModelingColumn != this)
				{
					throw new DuplicateNameException(StorageSR.DuplicateColumnName(value, Table.Name), new StorageException(StorageSR.DuplicateColumnName(value, Table.Name)));
				}
				Sandbox.RequireProcessRecalc();
				Sandbox.RegisterImpactMove(new ObjectPath(new string[4] { "Tables", Table.Name, "Columns", name }), new ObjectPath(new string[4] { "Tables", Table.Name, "Columns", value }));
				if (Sandbox.SupportsNewRename)
				{
					RenameWithFixup(value);
				}
				else
				{
					RenameWithoutFixup(value);
				}
			}
		}
	}

	public abstract string Id { get; }

	public OleDbType DataType
	{
		get
		{
			if (IsCalculated || IsCalculatedTableNormalColumn)
			{
				if (calcColDataType == OleDbType.Empty)
				{
					calcColDataType = GetCalculatedColumnDataType();
				}
				return calcColDataType;
			}
			return GetDataType();
		}
		set
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected O, but got Unknown
			SetDataTypeInMetadata(value);
			if (!DataModelingSandbox.IsCalledFromExcel)
			{
				Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", Name, "Datatype" }));
				if (!IsCalculated && !IsCalculatedTableNormalColumn)
				{
					Sandbox.AddTableDataSourceModifiedAnnotation(Table.Id);
				}
			}
		}
	}

	public abstract bool IsAutoDataType { get; }

	public FormatInformation FormatInformation
	{
		get
		{
			return GetFormatInformation();
		}
		set
		{
			SetFormatInformation(value);
		}
	}

	public bool IsPrivate
	{
		get
		{
			return IsPrivateInMetadata();
		}
		set
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected O, but got Unknown
			if (value != IsPrivateInMetadata())
			{
				Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.Cancellable, delegate
				{
					SetIsPrivateInMetadata(value);
				});
				Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", Name, "PrivateState" }));
			}
		}
	}

	public bool IsUnique
	{
		get
		{
			if (IsUniqueEnforced())
			{
				return true;
			}
			if (!_isUniqueCacheSet)
			{
				lock (_isUniqueLock)
				{
					if (!_isUniqueCacheSet)
					{
						_isUniqueCache = false;
						if (IsAttributeHierarchyQueriable)
						{
							DataModelingColumn rowNumberColumn = Table.RowNumberColumn;
							if (this == rowNumberColumn)
							{
								_isUniqueCache = true;
							}
							else
							{
								Dictionary<DataModelingColumn, long> columnCardinalities = Table.GetColumnCardinalities(new string[2] { Name, rowNumberColumn.Name });
								if (columnCardinalities.TryGetValue(rowNumberColumn, out var value) && columnCardinalities.TryGetValue(this, out var value2))
								{
									_isUniqueCache = value2 == value;
								}
							}
						}
					}
					_isUniqueCacheSet = true;
				}
			}
			return _isUniqueCache;
		}
	}

	public long ColumnCardinality
	{
		get
		{
			if (IsAttributeHierarchyQueriable)
			{
				Dictionary<DataModelingColumn, long> columnCardinalities = Table.GetColumnCardinalities(new string[1] { Name });
				if (columnCardinalities.TryGetValue(this, out var value))
				{
					return value;
				}
			}
			throw new StorageException("Column Cardinality was not found");
		}
	}

	public abstract bool IsRowNumber { get; }

	public abstract bool IsColumnQueriable { get; }

	public abstract bool IsAttributeHierarchyQueriable { get; }

	public abstract bool IsInErrorState { get; }

	public DataModelingTable Table
	{
		get
		{
			return table;
		}
		protected set
		{
			table = value;
		}
	}

	protected DataModelingSandbox Sandbox => table.Sandbox;

	public string FriendlyName
	{
		get
		{
			return friendlyName;
		}
		set
		{
			friendlyName = value;
		}
	}

	public bool IsIncluded
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public abstract bool IsPrimaryKey { get; }

	public bool IsExternal => false;

	public bool IsSortable
	{
		get
		{
			if (!IsAttributeHierarchyQueriable)
			{
				return false;
			}
			string sortByColumnName = SortByColumnName;
			if (!string.IsNullOrEmpty(sortByColumnName))
			{
				DataModelingColumn dataModelingColumn = Table.Columns[sortByColumnName];
				if (!dataModelingColumn.IsAttributeHierarchyQueriable)
				{
					return false;
				}
			}
			return true;
		}
	}

	public abstract string SortByColumnName { get; }

	public bool IsSpecialColumn
	{
		get
		{
			if (!IsCalculated)
			{
				return IsRowNumber;
			}
			return true;
		}
	}

	public bool IsCalculated => isCalculated;

	public string Expression
	{
		get
		{
			return GetExpression();
		}
		set
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			if (!IsCalculated)
			{
				throw new NotSupportedException();
			}
			SetExpressionInMetadata(value);
			isNewCalculated = false;
			Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", Name, "Formula" }));
		}
	}

	public abstract ProcessingState ProcessingState { get; }

	public abstract string Description { get; set; }

	public abstract DefaultAggregateFunction DefaultAggregation { get; set; }

	protected abstract bool IsDefaultLabel { get; set; }

	public bool RepresentativeColumn
	{
		get
		{
			return IsDefaultLabel;
		}
		set
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected O, but got Unknown
			if (value == RepresentativeColumn)
			{
				return;
			}
			if (value)
			{
				foreach (DataModelingColumn column in Table.Columns)
				{
					if (column.IsDefaultLabel)
					{
						column.IsDefaultLabel = false;
					}
				}
			}
			IsDefaultLabel = value;
			Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", Name, "DisplayKey" }));
		}
	}

	public abstract bool TableDetails { get; }

	public abstract int? TableDetailPosition { get; set; }

	public abstract int CharacterWidth { get; }

	public abstract bool IsImageUrl { get; set; }

	public abstract bool RepresentativeImage { get; set; }

	public abstract bool TableIdentifier { get; set; }

	public bool GroupOnTableIdentifier
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			if (Table.Type == DataModelingTableType.Date && IsPrimaryKey)
			{
				return true;
			}
			return (int)GetGroupingBehavior() == 1;
		}
		set
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected O, but got Unknown
			SetGroupingBehavior((GroupingBehavior)(value ? 1 : 0));
			Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", Name, "Grouping" }));
		}
	}

	public bool IsDataCategorySet => IsColumnDataCategorySet(DataCategory);

	public bool IsCustomDataCategory => IsColumnDataCategoryCustom(DataCategory);

	public AttributeType DataCategory
	{
		get
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			GetDataCategory(out var category, out var _);
			return category;
		}
		set
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected O, but got Unknown
			GetDataCategory(out var category, out var extendedCategory);
			if (category != value)
			{
				SetDataCategoryInMetadata(value, ((int)value == 239) ? extendedCategory : null);
				Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", Name, "Category" }));
			}
		}
	}

	public string CustomDataCategory
	{
		get
		{
			GetDataCategory(out var _, out var extendedCategory);
			return extendedCategory;
		}
		set
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Expected O, but got Unknown
			GetDataCategory(out var category, out var _);
			SetDataCategoryInMetadata((AttributeType)((!string.IsNullOrEmpty(value)) ? 239 : ((int)category)), string.IsNullOrEmpty(value) ? null : value);
			Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", Name, "Category" }));
		}
	}

	public string SuggestedDataCategory
	{
		get
		{
			string annotation = GetAnnotation("SuggestedCategory");
			return annotation ?? string.Empty;
		}
		set
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected O, but got Unknown
			SetAnnotation("SuggestedCategory", value);
			table.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", table.Name, "Columns", Name, "Category" }));
		}
	}

	public DataCategorySource DataCategorySource
	{
		get
		{
			string annotation = GetAnnotation("CategorySetBy");
			if (annotation != null)
			{
				try
				{
					return (DataCategorySource)Enum.Parse(typeof(DataCategorySource), annotation);
				}
				catch (ArgumentException)
				{
					return DataCategorySource.None;
				}
				catch (InvalidCastException)
				{
					return DataCategorySource.None;
				}
			}
			return DataCategorySource.None;
		}
		set
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			SetAnnotation("CategorySetBy", value.ToString());
			table.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", table.Name, "Columns", Name, "Category" }));
		}
	}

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

	public bool IsColumnSupported
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public int MaxLength
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public int CompatibilityLevel => 1103;

	public string ObjectType => StorageSR.ColumnObjectType;

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	protected DataModelingColumn(bool isCalculated, bool isNewCalculated)
	{
		Util.DebugVerify(!isNewCalculated || isCalculated);
		this.isCalculated = isCalculated;
		this.isNewCalculated = isNewCalculated;
	}

	public bool ContainsUniqueValues()
	{
		throw new NotSupportedException();
	}

	public bool ContainsNullValues()
	{
		return false;
	}

	public override string ToString()
	{
		if (table == null)
		{
			return Name;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", table.Name, Name);
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	internal void OnMetadataChanged(MetadataChangeEventArgs args)
	{
		if (IsCalculated || IsCalculatedTableNormalColumn)
		{
			calcColDataType = OleDbType.Empty;
		}
		ResetCachedValues();
	}

	internal virtual void Refresh()
	{
		ResetCachedValues();
	}

	internal void ResetCachedValues()
	{
		_isUniqueCacheSet = false;
	}

	protected abstract FormatInformation LoadFormatInformation();

	private FormatInformation GetFormatInformation()
	{
		if (formatInformation == null)
		{
			formatInformation = LoadFormatInformation();
		}
		return formatInformation;
	}

	private void SetFormatInformation(FormatInformation formatInformation)
	{
		ApplyFormatting(formatInformation, requireUpdate: true);
	}

	protected abstract string GetName();

	protected abstract void SetNameInMetadataWithFixup(string newName);

	protected abstract void SetNameInMetadataNoFixup(string newName);

	private void RenameWithFixup(string newName)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		string name = GetName();
		ColumnRef oldReference = new ColumnRef(Table.Name, name);
		foreach (DataModelingImplicitMeasure item in table.Sandbox.Measures.Implicit())
		{
			if (item.AggregatedColumn == oldReference)
			{
				string newName2 = DataModelingImplicitMeasureExtensions.GenerateDefaultImplicitMeasureName(newName, item.Aggregation);
				Sandbox.RenameMeasure(item, newName2);
			}
		}
		SetNameInMetadataWithFixup(newName);
		if (Table.Hierarchies.Count <= 0)
		{
			return;
		}
		foreach (DataModelingHierarchy hierarchy in Table.Hierarchies)
		{
			if (hierarchy.Levels.Any((DataModelingHierarchyLevel level) => level.ColumnRef == oldReference))
			{
				Sandbox.RegisterImpactUpdate(new ObjectPath(new string[4] { "Tables", Table.Name, "Hierarchies", hierarchy.Name }), isExtra: true);
			}
		}
	}

	private void RenameWithoutFixup(string newName)
	{
		string name = GetName();
		SetNameInMetadataNoFixup(newName);
		Table.Columns.ColumnRenamed(name, newName);
		RemoveImplicitMeasuresForColumn(Table, name);
		ColumnRef columnRef = new ColumnRef(Table.Name, name);
		ColumnRef columnRef2 = new ColumnRef(Table.Name, newName);
		if (Sandbox.Perspectives.Count > 0)
		{
			Sandbox.Perspectives.SuspendUpdate();
			foreach (DataModelingPerspective perspective in Sandbox.Perspectives)
			{
				if (perspective.Contains(columnRef))
				{
					try
					{
						Sandbox.SuspendImpact();
						perspective.Remove(columnRef);
						perspective.Add(columnRef2);
					}
					finally
					{
						Sandbox.ResumeImpact();
					}
				}
			}
			Sandbox.Perspectives.ResumeUpdate();
		}
		if (Table.Hierarchies.Count <= 0)
		{
			return;
		}
		Table.Hierarchies.SuspendUpdate();
		foreach (DataModelingHierarchy hierarchy in Table.Hierarchies)
		{
			foreach (DataModelingHierarchyLevel level in hierarchy.Levels)
			{
				if (level.ColumnRef == columnRef)
				{
					level.ColumnRef = columnRef2;
				}
			}
		}
		Table.Hierarchies.ResumeUpdate();
	}

	protected static void RemoveImplicitMeasuresForColumn(DataModelingTable table, string columnName)
	{
		ColumnRef columnRef = new ColumnRef(table.Name, columnName);
		List<DataModelingImplicitMeasure> list = new List<DataModelingImplicitMeasure>();
		foreach (DataModelingImplicitMeasure item in table.Sandbox.Measures.Implicit())
		{
			if (item.AggregatedColumn == columnRef)
			{
				list.Add(item);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		table.Sandbox.Measures.Implicit().SuspendUpdate();
		foreach (DataModelingImplicitMeasure item2 in list)
		{
			table.Sandbox.Measures.Implicit().Remove(item2);
		}
		table.Sandbox.Measures.Implicit().ResumeUpdate();
	}

	protected abstract OleDbType GetDataType();

	protected abstract void SetDataTypeInMetadata(OleDbType value);

	protected abstract void ApplyFormattingToMetadataObject(FormatInformation formatInformation, bool scheduleUpdate);

	internal void ApplyFormatting(FormatInformation formatInformation, bool requireUpdate)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		this.formatInformation = formatInformation;
		ApplyFormattingToMetadataObject(formatInformation, requireUpdate);
		Table.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", table.Name, "Columns", Name, "Format" }));
		if (!requireUpdate)
		{
			return;
		}
		Table.Measures.SuspendUpdate();
		ColumnRef reference = new ColumnRef(this);
		foreach (DataModelingImplicitMeasure item in Table.Measures.OfType<DataModelingImplicitMeasure>())
		{
			item.RefreshReferencedObject(reference);
		}
		Table.Measures.ResumeUpdate();
	}

	protected abstract bool IsPrivateInMetadata();

	protected abstract void SetIsPrivateInMetadata(bool value);

	protected virtual bool IsUniqueEnforced()
	{
		return false;
	}

	public abstract void SetOrderByColumn(DataModelingColumn sourceColumn);

	protected abstract bool IsSortByColumnOf(DataModelingColumn targetColumn);

	public void ClearAllSortsByColumn()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		bool flag = false;
		foreach (DataModelingColumn column in Table.Columns)
		{
			if (IsSortByColumnOf(column))
			{
				column.ClearSortOrderByColumn();
				flag = true;
				Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", column.Name, "SortOrder" }));
			}
		}
		if (flag)
		{
			table.ScheduleUpdate();
			Sandbox.RequireProcessRecalc();
			Sandbox.RequireMetadataDirty();
		}
	}

	internal abstract void ClearSortOrderByColumn();

	public abstract void SetOrderByColumn(DataModelingColumn sourceColumn, SandboxUpdateOptions updateOptions);

	protected abstract string GetExpression();

	protected abstract void SetExpressionInMetadata(string value);

	protected abstract GroupingBehavior GetGroupingBehavior();

	protected abstract void SetGroupingBehavior(GroupingBehavior value);

	public static bool IsColumnDataCategorySet(AttributeType columnAttributeType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)columnAttributeType != 180;
	}

	public static bool IsColumnDataCategoryCustom(AttributeType columnAttributeType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)columnAttributeType == 239;
	}

	protected abstract void GetDataCategory(out AttributeType category, out string extendedCategory);

	protected abstract void SetDataCategoryInMetadata(AttributeType category, string customCategory);

	protected abstract DataModelingTranslationCollection LoadTranslations();

	public static FormatInformation GetFormatInformationOrDefault(IDataModelingColumn column)
	{
		if (column == null)
		{
			return FormatInformation.DefaultFormating;
		}
		if (column.FormatInformation == null)
		{
			return FormattingUtils.GetDefaultFormatInformationByType(column.DataType);
		}
		return column.FormatInformation;
	}

	public static OleDbType BasicDataTypeToOleDbType(BasicDataType dataType)
	{
		return dataType switch
		{
			BasicDataType.Auto => OleDbType.Empty, 
			BasicDataType.NumberNatural => OleDbType.BigInt, 
			BasicDataType.NumberDecimal => OleDbType.Double, 
			BasicDataType.Currency => OleDbType.Currency, 
			BasicDataType.DateTime => OleDbType.Date, 
			BasicDataType.Text => OleDbType.WChar, 
			BasicDataType.Boolean => OleDbType.Boolean, 
			BasicDataType.Binary => OleDbType.Binary, 
			_ => throw new NotSupportedException(), 
		};
	}

	public static BasicDataType OleDbTypeToBasicDataType(OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.SmallInt:
		case OleDbType.Integer:
		case OleDbType.Error:
		case OleDbType.TinyInt:
		case OleDbType.UnsignedTinyInt:
		case OleDbType.UnsignedSmallInt:
		case OleDbType.UnsignedInt:
		case OleDbType.BigInt:
		case OleDbType.UnsignedBigInt:
			return BasicDataType.NumberNatural;
		case OleDbType.Single:
		case OleDbType.Double:
		case OleDbType.Decimal:
		case OleDbType.Numeric:
		case OleDbType.VarNumeric:
			return BasicDataType.NumberDecimal;
		case OleDbType.Currency:
			return BasicDataType.Currency;
		case OleDbType.Boolean:
			return BasicDataType.Boolean;
		case OleDbType.Empty:
		case OleDbType.BSTR:
		case OleDbType.Guid:
		case OleDbType.Char:
		case OleDbType.WChar:
		case OleDbType.VarChar:
		case OleDbType.LongVarChar:
		case OleDbType.VarWChar:
		case OleDbType.LongVarWChar:
			return BasicDataType.Text;
		case OleDbType.Date:
		case OleDbType.Filetime:
		case OleDbType.DBDate:
		case OleDbType.DBTime:
		case OleDbType.DBTimeStamp:
			return BasicDataType.DateTime;
		case OleDbType.Binary:
		case OleDbType.VarBinary:
		case OleDbType.LongVarBinary:
			return BasicDataType.Binary;
		case OleDbType.IDispatch:
		case OleDbType.Variant:
		case OleDbType.IUnknown:
		case OleDbType.PropVariant:
			return BasicDataType.Other;
		default:
			return BasicDataType.Other;
		}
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
			if (disposing)
			{
				table = null;
			}
			disposed = true;
		}
	}

	protected OleDbType GetCalculatedColumnDataType()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		DataSet dataTypeDataSet = null;
		string text = string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}].[{1}]", Table.Name, SandboxNameValidators.EscapeSpecialCharacters(Name));
		AdomdRestrictionCollection restrictions = new AdomdRestrictionCollection();
		restrictions.Add("LEVEL_UNIQUE_NAME", (object)text);
		restrictions.Add("PROPERTY_NAME", (object)"MEMBER_VALUE");
		restrictions.Add("PROPERTY_VISIBILITY", (object)"3");
		try
		{
			using (new GeminiAdomdCommand())
			{
				DataModelingConnectionRetry.ExecuteOperation<AdomdException>(Sandbox.SandboxConnection, retryable: true, (ExecuteRetryCode)delegate
				{
					dataTypeDataSet = Sandbox.AdomdConnection.GetSchemaDataSet("MDSCHEMA_PROPERTIES", restrictions);
				});
			}
			if (dataTypeDataSet.Tables.Count != 1)
			{
				return OleDbType.Empty;
			}
			DataTable dataTable = dataTypeDataSet.Tables[0];
			if (dataTable.Rows.Count < 1)
			{
				return OleDbType.Empty;
			}
			DataRow dataRow = dataTable.Rows[0];
			return (OleDbType)(ushort)dataRow["DATA_TYPE"];
		}
		finally
		{
			if (dataTypeDataSet != null)
			{
				dataTypeDataSet.Dispose();
				dataTypeDataSet = null;
			}
		}
	}

	internal abstract string GetAnnotation(string name);

	internal abstract void SetAnnotation(string name, string value);

	internal abstract void RemoveAnnotation(string name);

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
		collector.ParseDataModelingColumn(this);
	}

	public void WriteTranslationsToModel(ITranslationHolder holder)
	{
		holder.WriteDataModelingColumn(this);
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

	public void UpdateNowOrLater()
	{
		table.ScheduleUpdate();
	}
}
