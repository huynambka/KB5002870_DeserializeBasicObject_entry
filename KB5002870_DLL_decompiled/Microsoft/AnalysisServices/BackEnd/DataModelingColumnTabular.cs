using System;
using System.Data.OleDb;
using System.Globalization;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingColumnTabular : DataModelingColumn, ITabularDataModelingObject<Column>
{
	internal Column TabularColumn { get; private set; }

	public override string DBColumnName
	{
		get
		{
			Column tabularColumn = TabularColumn;
			DataColumn val = (DataColumn)(object)((tabularColumn is DataColumn) ? tabularColumn : null);
			if (val != null)
			{
				return val.SourceColumn;
			}
			return null;
		}
	}

	public override string Id => ((NamedMetadataObject)TabularColumn).Name;

	public override bool IsAutoDataType => TabularColumn.GetColumnIsInferredDataType();

	public override bool IsRowNumber => (int)TabularColumn.Type == 3;

	public override bool IsColumnQueriable => IsStateWithData(TabularColumn.State);

	public override bool IsAttributeHierarchyQueriable
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (TabularColumn.AttributeHierarchy != null)
			{
				return IsStateWithData(TabularColumn.AttributeHierarchy.State);
			}
			return false;
		}
	}

	public override bool IsInErrorState
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected I4, but got Unknown
			ObjectState state = TabularColumn.State;
			switch (state - 5)
			{
			case 0:
			case 1:
			case 2:
				return true;
			default:
				return false;
			}
		}
	}

	internal override string FormatString => TabularColumn.FormatString;

	internal new DataModelingTableTabular Table
	{
		get
		{
			return (DataModelingTableTabular)base.Table;
		}
		private set
		{
			base.Table = value;
			ResetCachedValues();
		}
	}

	private DataModelingSandboxTabular SandboxImpl => Table.SandboxImpl;

	public override bool IsPrimaryKey => TabularColumn.IsKey;

	public override string SortByColumnName
	{
		get
		{
			Column sortByColumn = TabularColumn.SortByColumn;
			if (sortByColumn == null)
			{
				return null;
			}
			return ((NamedMetadataObject)sortByColumn).Name;
		}
	}

	public override ProcessingState ProcessingState
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected I4, but got Unknown
			ObjectState state = TabularColumn.State;
			switch (state - 1)
			{
			case 3:
				return (ProcessingState)0;
			case 0:
			case 2:
				return (ProcessingState)1;
			case 6:
				return (ProcessingState)4;
			case 5:
				return (ProcessingState)3;
			case 4:
				return (ProcessingState)2;
			default:
				throw new VerificationFailedException();
			}
		}
	}

	public override string Description
	{
		get
		{
			return TabularColumn.Description;
		}
		set
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			TabularColumn.Description = value;
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "Description" }));
		}
	}

	public override DefaultAggregateFunction DefaultAggregation
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			return (DefaultAggregateFunction)Enum.Parse(typeof(DefaultAggregateFunction), ((object)TabularColumn.SummarizeBy).ToString());
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			TabularColumn.SummarizeBy = (AggregateFunction)Enum.Parse(typeof(AggregateFunction), ((object)value).ToString());
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "DefaultAggregation" }));
		}
	}

	protected override bool IsDefaultLabel
	{
		get
		{
			return TabularColumn.IsDefaultLabel;
		}
		set
		{
			TabularColumn.IsDefaultLabel = value;
		}
	}

	public override bool TableDetails => false;

	public override int? TableDetailPosition
	{
		get
		{
			return TabularColumn.TableDetailPosition;
		}
		set
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Expected O, but got Unknown
			int num = (value.HasValue ? value.Value : (-1));
			if (TabularColumn.TableDetailPosition != num)
			{
				TabularColumn.TableDetailPosition = num;
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "TableDetails" }));
			}
		}
	}

	public override int CharacterWidth => 0;

	public override bool IsImageUrl
	{
		get
		{
			return string.Equals(TabularColumn.DataCategory, ((object)(AttributeType)238).ToString(), StringComparison.OrdinalIgnoreCase);
		}
		set
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			if (value)
			{
				TabularColumn.DataCategory = ((object)(AttributeType)238).ToString();
			}
			else
			{
				TabularColumn.DataCategory = null;
				TabularColumn.IsDefaultImage = false;
			}
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "ImageUrl" }));
		}
	}

	public override bool RepresentativeImage
	{
		get
		{
			return TabularColumn.IsDefaultImage;
		}
		set
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Expected O, but got Unknown
			if (value)
			{
				foreach (Column item in (MetadataObjectCollection<Column, Table>)(object)Table.Table.Columns)
				{
					if (item != TabularColumn)
					{
						item.IsDefaultImage = false;
					}
				}
			}
			TabularColumn.IsDefaultImage = value;
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "DefaultImage" }));
		}
	}

	public override bool TableIdentifier
	{
		get
		{
			return IsPrimaryKey;
		}
		set
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Expected O, but got Unknown
			if (!base.IsUnique)
			{
				throw new StorageException(StorageSR.ColumnNotUnique);
			}
			if (value)
			{
				if (string.CompareOrdinal(Table.PrimaryKeyColumn.Id, Table.RowNumberColumn.Id) != 0)
				{
					bool resetUniqueness = !base.Sandbox.Relationships.IsToColumnInAnyRelationship(Table.PrimaryKeyColumn);
					Table.ResetPrimaryKeyFromColumnToRowNumber(Table.PrimaryKeyColumn, resetUniqueness);
				}
				Table.MarkColumnAsPrimaryKey(this);
			}
			else
			{
				bool resetUniqueness2 = !base.Sandbox.Relationships.IsToColumnInAnyRelationship(this);
				Table.ResetPrimaryKeyFromColumnToRowNumber(this, resetUniqueness2);
				Table.ScheduleUpdate();
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "TableId" }));
			}
		}
	}

	Column ITabularDataModelingObject<Column>.Object => TabularColumn;

	public bool IsNullable
	{
		get
		{
			return TabularColumn.IsNullable;
		}
		set
		{
			TabularColumn.IsNullable = value;
		}
	}

	public bool Unique
	{
		get
		{
			return TabularColumn.IsUnique;
		}
		set
		{
			TabularColumn.IsUnique = value;
			ResetCachedValues();
		}
	}

	public string DisplayFolder
	{
		get
		{
			return TabularColumn.DisplayFolder;
		}
		set
		{
			TabularColumn.DisplayFolder = value;
		}
	}

	public DataModelingColumnTabular(DataModelingTableTabular table, Column column)
		: base((int)column.Type == 2, isNewCalculated: false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		Table = table;
		TabularColumn = column;
	}

	protected override FormatInformation LoadFormatInformation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!FormatInformation.TryLoadFormatInfoFromDataTypeAndFormatString(TabularColumn.DataType, FormatString, CultureInfo.GetCultureInfo(((MetadataObject)TabularColumn).Model.Culture), out var result) && !FormatInformation.TryLoadFromAnnotations<Column>((NamedMetadataObjectCollection<Annotation, Column>)(object)TabularColumn.Annotations, out result))
		{
			if (string.IsNullOrEmpty(FormatString))
			{
				return null;
			}
			return new FormatInformation(FormatString);
		}
		return result;
	}

	protected override string GetName()
	{
		return ((NamedMetadataObject)TabularColumn).Name;
	}

	protected override void SetNameInMetadataWithFixup(string newName)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		base.Sandbox.UpdateDatabase();
		TabularColumn.Rename(newName);
		base.Sandbox.UpdateDatabase();
		base.Sandbox.RequireSandboxRefresh(measuresRefreshRequired: true);
		foreach (DataModelingMeasure measure in base.Sandbox.Measures)
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", measure.Table, "Measures", measure.Name, "Formula" }));
		}
	}

	protected override void SetNameInMetadataNoFixup(string newName)
	{
		throw new TabularNotSupportedException("Formula fixup is always enabled in TM, this method must never be called");
	}

	protected override OleDbType GetDataType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return DatabaseModelUtil.ConvertToOleDbType(TabularColumn.DataType);
	}

	protected override void SetDataTypeInMetadata(OleDbType value)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (value == OleDbType.Empty)
		{
			Util.DebugVerify(base.IsCalculated);
			TabularColumn.SetColumnIsInferredDataType(isInferredValue: true);
		}
		else
		{
			TabularColumn.DataType = DatabaseModelUtil.ConvertToDataType(value);
		}
	}

	internal static void ApplyFormatting(Column column, FormatInformation formatInformation)
	{
		column.FormatString = formatInformation?.FormatStringForCaptions;
		FormatInformation.WriteToAnnotation<Column>((NamedMetadataObjectCollection<Annotation, Column>)(object)column.Annotations, formatInformation);
	}

	protected override void ApplyFormattingToMetadataObject(FormatInformation formatInformation, bool scheduleUpdate)
	{
		ApplyFormatting(TabularColumn, formatInformation);
	}

	protected override bool IsPrivateInMetadata()
	{
		return TabularColumn.IsHidden;
	}

	protected override void SetIsPrivateInMetadata(bool value)
	{
		TabularColumn.IsHidden = value;
		if (!value)
		{
			TabularColumn.Table.IsHidden = false;
		}
		((MetadataObject)TabularColumn).Model.SaveChanges();
	}

	protected override bool IsUniqueEnforced()
	{
		return Unique;
	}

	private static bool IsStateWithData(ObjectState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		switch (state - 1)
		{
		case 0:
		case 2:
		case 7:
			return true;
		case 3:
		case 4:
		case 5:
		case 6:
			return false;
		default:
			throw new VerificationFailedException("Unknown state " + ((object)state).ToString());
		}
	}

	protected override bool IsSortByColumnOf(DataModelingColumn targetColumn)
	{
		Column tabularColumn = ((DataModelingColumnTabular)targetColumn).TabularColumn;
		return tabularColumn.SortByColumn == TabularColumn;
	}

	internal override void ClearSortOrderByColumn()
	{
		TabularColumn.SortByColumn = null;
	}

	public override void SetOrderByColumn(DataModelingColumn sourceColumn)
	{
		SetOrderByColumn(sourceColumn, SandboxUpdateOptions.Default);
	}

	public override void SetOrderByColumn(DataModelingColumn sourceColumn, SandboxUpdateOptions updateOptions)
	{
		try
		{
			if (sourceColumn == null)
			{
				TabularColumn.SortByColumn = null;
			}
			else
			{
				if (!base.Sandbox.IsSortByAllowed(this, sourceColumn))
				{
					throw new StorageException(StorageSR.SortNonUniqueByUnique(base.Name, sourceColumn.Name));
				}
				TabularColumn.SortByColumn = ((DataModelingColumnTabular)sourceColumn).TabularColumn;
			}
			base.Sandbox.RequireProcessRecalc();
			base.Sandbox.RequireMetadataDirty();
		}
		catch (Exception ex)
		{
			if (ex is StorageException)
			{
				throw;
			}
			throw new StorageException(ex.Message, ex);
		}
	}

	protected override string GetExpression()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if ((int)TabularColumn.Type == 2)
		{
			CalculatedColumn val = (CalculatedColumn)TabularColumn;
			return val.Expression ?? string.Empty;
		}
		return null;
	}

	protected override void SetExpressionInMetadata(string value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if ((int)TabularColumn.Type == 2)
		{
			CalculatedColumn val = (CalculatedColumn)TabularColumn;
			val.Expression = value;
			return;
		}
		throw new InvalidOperationException("Cannot set expression on a non-calculated column.");
	}

	protected override GroupingBehavior GetGroupingBehavior()
	{
		return (GroupingBehavior)1;
	}

	protected override void SetGroupingBehavior(GroupingBehavior value)
	{
		throw new TabularNotImplementedException("TODO: TMXLNOW: SetGroupingBehavior");
	}

	protected override void GetDataCategory(out AttributeType category, out string customCategory)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected I4, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		string dataCategory = TabularColumn.DataCategory;
		if (string.IsNullOrEmpty(dataCategory))
		{
			category = (AttributeType)(((int)TabularColumn.Type == 3) ? 237 : 180);
			customCategory = null;
			return;
		}
		try
		{
			category = (AttributeType)(int)(AttributeType)Enum.Parse(typeof(AttributeType), dataCategory, ignoreCase: true);
			customCategory = null;
		}
		catch (Exception)
		{
			category = (AttributeType)239;
			customCategory = dataCategory;
		}
	}

	protected override void SetDataCategoryInMetadata(AttributeType category, string extendedType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if ((int)category != 180)
		{
			if ((int)category == 239)
			{
				TabularColumn.DataCategory = extendedType;
			}
			else
			{
				TabularColumn.DataCategory = ((object)category).ToString();
			}
		}
		else
		{
			TabularColumn.DataCategory = null;
		}
	}

	protected override DataModelingTranslationCollection LoadTranslations()
	{
		return null;
	}

	internal override string GetAnnotation(string name)
	{
		return ((NamedMetadataObjectCollection<Annotation, Column>)(object)TabularColumn.Annotations).GetAnnotationValue<Column>(name);
	}

	internal override void SetAnnotation(string name, string value)
	{
		((NamedMetadataObjectCollection<Annotation, Column>)(object)TabularColumn.Annotations).SetAnnotationValue<Column>(name, value);
	}

	internal override void RemoveAnnotation(string name)
	{
		((NamedMetadataObjectCollection<Annotation, Column>)(object)TabularColumn.Annotations).Remove(name);
	}

	void ITabularDataModelingObject<Column>.RefreshFromMetadata()
	{
		Refresh();
	}
}
