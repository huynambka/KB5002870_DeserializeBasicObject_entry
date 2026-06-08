using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class Column : MetadataObject, INamedObject, IRenameObject
{
	private class Data
	{
		internal string ExplicitName;

		internal string InferredName;

		internal DataType ExplicitDataType;

		internal DataType InferredDataType;

		internal string DataCategory;

		internal string Description;

		internal bool IsHidden;

		internal ObjectState State;

		internal bool IsUnique;

		internal bool IsKey;

		internal bool IsNullable;

		internal Alignment Alignment;

		internal int TableDetailPosition;

		internal bool IsDefaultLabel;

		internal bool IsDefaultImage;

		internal AggregateFunction SummarizeBy;

		internal ColumnType Type;

		internal string SourceColumn;

		internal string Expression;

		internal string FormatString;

		internal bool IsAvailableInMDX;

		internal DateTime ModifiedTime;

		internal DateTime StructureModifiedTime;

		internal DateTime RefreshedTime;

		internal SystemFlags SystemFlags;

		internal bool KeepUniqueRows;

		internal int DisplayOrdinal;

		internal string ErrorMessage;

		internal string SourceProviderType;

		internal string DisplayFolder;

		internal ParentLink<Column, Table> TableID;

		internal ChildLink<Column, ColumnStorage> ColumnStorageID;

		internal GenericObjectLink<Column, Column> ColumnOriginID;

		internal GenericObjectLink<Column, Column> SortByColumnID;

		internal ChildLink<Column, AttributeHierarchy> AttributeHierarchyID;

		internal bool ExplicitName_Changed;

		internal bool InferredName_Changed;

		internal bool ExplicitDataType_Changed;

		internal bool DataCategory_Changed;

		internal bool Description_Changed;

		internal bool IsHidden_Changed;

		internal bool IsUnique_Changed;

		internal bool IsKey_Changed;

		internal bool IsNullable_Changed;

		internal bool Alignment_Changed;

		internal bool TableDetailPosition_Changed;

		internal bool IsDefaultLabel_Changed;

		internal bool IsDefaultImage_Changed;

		internal bool SummarizeBy_Changed;

		internal bool Type_Changed;

		internal bool SourceColumn_Changed;

		internal bool Expression_Changed;

		internal bool FormatString_Changed;

		internal bool IsAvailableInMDX_Changed;

		internal bool SortByColumnID_Changed;

		internal bool KeepUniqueRows_Changed;

		internal bool DisplayOrdinal_Changed;

		internal bool SourceProviderType_Changed;

		internal bool DisplayFolder_Changed;

		internal bool ExplicitName_ChangedThroughRenameAPI;

		internal Data(Column owner)
		{
			TableID = new ParentLink<Column, Table>(owner, "TableID", 1);
			ColumnStorageID = new ChildLink<Column, ColumnStorage>(owner, "ColumnStorageID", 18);
			ColumnOriginID = new GenericObjectLink<Column, Column>(owner, "ColumnOriginID", 21);
			SortByColumnID = new GenericObjectLink<Column, Column>(owner, "SortByColumnID", 25);
			AttributeHierarchyID = new ChildLink<Column, AttributeHierarchy>(owner, "AttributeHierarchyID", 26);
		}

		internal void ClearChangedFlags()
		{
			ExplicitName_Changed = false;
			InferredName_Changed = false;
			ExplicitDataType_Changed = false;
			DataCategory_Changed = false;
			Description_Changed = false;
			IsHidden_Changed = false;
			IsUnique_Changed = false;
			IsKey_Changed = false;
			IsNullable_Changed = false;
			Alignment_Changed = false;
			TableDetailPosition_Changed = false;
			IsDefaultLabel_Changed = false;
			IsDefaultImage_Changed = false;
			SummarizeBy_Changed = false;
			Type_Changed = false;
			SourceColumn_Changed = false;
			Expression_Changed = false;
			FormatString_Changed = false;
			IsAvailableInMDX_Changed = false;
			SortByColumnID_Changed = false;
			KeepUniqueRows_Changed = false;
			DisplayOrdinal_Changed = false;
			SourceProviderType_Changed = false;
			DisplayFolder_Changed = false;
			ExplicitName_ChangedThroughRenameAPI = false;
		}

		internal void CompareData(Data other, CompareSchemaOpts opts, MetadataObject thisObj, MetadataObject otherObj)
		{
			if (!PropertyHelper.AreValuesIdentical_2262436(ExplicitName, other.ExplicitName))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ExplicitName: expected {0}, got {1}", ExplicitName, other.ExplicitName);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(InferredName, other.InferredName))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong InferredName: expected {0}, got {1}", InferredName, other.InferredName);
			}
			if (!PropertyHelper.AreValuesIdentical(ExplicitDataType, other.ExplicitDataType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ExplicitDataType: expected {0}, got {1}", ExplicitDataType, other.ExplicitDataType);
			}
			if (!PropertyHelper.AreValuesIdentical(InferredDataType, other.InferredDataType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong InferredDataType: expected {0}, got {1}", InferredDataType, other.InferredDataType);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(DataCategory, other.DataCategory))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DataCategory: expected {0}, got {1}", DataCategory, other.DataCategory);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(Description, other.Description))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Description: expected {0}, got {1}", Description, other.Description);
			}
			if (!PropertyHelper.AreValuesIdentical(IsHidden, other.IsHidden))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsHidden: expected {0}, got {1}", IsHidden, other.IsHidden);
			}
			if (!PropertyHelper.AreValuesIdentical(State, other.State))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong State: expected {0}, got {1}", State, other.State);
			}
			if (!PropertyHelper.AreValuesIdentical(IsUnique, other.IsUnique))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsUnique: expected {0}, got {1}", IsUnique, other.IsUnique);
			}
			if (!PropertyHelper.AreValuesIdentical(IsKey, other.IsKey))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsKey: expected {0}, got {1}", IsKey, other.IsKey);
			}
			if (!PropertyHelper.AreValuesIdentical(IsNullable, other.IsNullable))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsNullable: expected {0}, got {1}", IsNullable, other.IsNullable);
			}
			if (!PropertyHelper.AreValuesIdentical(Alignment, other.Alignment))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Alignment: expected {0}, got {1}", Alignment, other.Alignment);
			}
			if (!PropertyHelper.AreValuesIdentical(TableDetailPosition, other.TableDetailPosition))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong TableDetailPosition: expected {0}, got {1}", TableDetailPosition, other.TableDetailPosition);
			}
			if (!PropertyHelper.AreValuesIdentical(IsDefaultLabel, other.IsDefaultLabel))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsDefaultLabel: expected {0}, got {1}", IsDefaultLabel, other.IsDefaultLabel);
			}
			if (!PropertyHelper.AreValuesIdentical(IsDefaultImage, other.IsDefaultImage))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsDefaultImage: expected {0}, got {1}", IsDefaultImage, other.IsDefaultImage);
			}
			if (!PropertyHelper.AreValuesIdentical(SummarizeBy, other.SummarizeBy))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SummarizeBy: expected {0}, got {1}", SummarizeBy, other.SummarizeBy);
			}
			ColumnStorageID.Compare(other.ColumnStorageID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(Type, other.Type))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Type: expected {0}, got {1}", Type, other.Type);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(SourceColumn, other.SourceColumn))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SourceColumn: expected {0}, got {1}", SourceColumn, other.SourceColumn);
			}
			ColumnOriginID.Compare(other.ColumnOriginID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical_2262436(Expression, other.Expression))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong Expression: expected {0}, got {1}", Expression, other.Expression);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(FormatString, other.FormatString))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong FormatString: expected {0}, got {1}", FormatString, other.FormatString);
			}
			if (!PropertyHelper.AreValuesIdentical(IsAvailableInMDX, other.IsAvailableInMDX))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong IsAvailableInMDX: expected {0}, got {1}", IsAvailableInMDX, other.IsAvailableInMDX);
			}
			SortByColumnID.Compare(other.SortByColumnID, opts, thisObj, otherObj);
			AttributeHierarchyID.Compare(other.AttributeHierarchyID, opts, thisObj, otherObj);
			if (!PropertyHelper.AreValuesIdentical(SystemFlags, other.SystemFlags))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SystemFlags: expected {0}, got {1}", SystemFlags, other.SystemFlags);
			}
			if (!PropertyHelper.AreValuesIdentical(KeepUniqueRows, other.KeepUniqueRows))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong KeepUniqueRows: expected {0}, got {1}", KeepUniqueRows, other.KeepUniqueRows);
			}
			if (!PropertyHelper.AreValuesIdentical(DisplayOrdinal, other.DisplayOrdinal))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DisplayOrdinal: expected {0}, got {1}", DisplayOrdinal, other.DisplayOrdinal);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(ErrorMessage, other.ErrorMessage))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong ErrorMessage: expected {0}, got {1}", ErrorMessage, other.ErrorMessage);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(SourceProviderType, other.SourceProviderType))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong SourceProviderType: expected {0}, got {1}", SourceProviderType, other.SourceProviderType);
			}
			if (!PropertyHelper.AreValuesIdentical_2262436(DisplayFolder, other.DisplayFolder))
			{
				throw new CompareSchemaException(thisObj, otherObj, "Wrong DisplayFolder: expected {0}, got {1}", DisplayFolder, other.DisplayFolder);
			}
		}

		internal void CopyData(Data other, bool copyIds)
		{
			ExplicitName = other.ExplicitName;
			InferredName = other.InferredName;
			ExplicitDataType = other.ExplicitDataType;
			InferredDataType = other.InferredDataType;
			DataCategory = other.DataCategory;
			Description = other.Description;
			IsHidden = other.IsHidden;
			State = other.State;
			IsUnique = other.IsUnique;
			IsKey = other.IsKey;
			IsNullable = other.IsNullable;
			Alignment = other.Alignment;
			TableDetailPosition = other.TableDetailPosition;
			IsDefaultLabel = other.IsDefaultLabel;
			IsDefaultImage = other.IsDefaultImage;
			SummarizeBy = other.SummarizeBy;
			Type = other.Type;
			SourceColumn = other.SourceColumn;
			Expression = other.Expression;
			FormatString = other.FormatString;
			IsAvailableInMDX = other.IsAvailableInMDX;
			ModifiedTime = other.ModifiedTime;
			StructureModifiedTime = other.StructureModifiedTime;
			RefreshedTime = other.RefreshedTime;
			SystemFlags = other.SystemFlags;
			KeepUniqueRows = other.KeepUniqueRows;
			DisplayOrdinal = other.DisplayOrdinal;
			ErrorMessage = other.ErrorMessage;
			SourceProviderType = other.SourceProviderType;
			DisplayFolder = other.DisplayFolder;
			if (copyIds)
			{
				TableID.CopyID(other.TableID);
				ColumnStorageID.CopyID(other.ColumnStorageID);
				ColumnOriginID.CopyID(other.ColumnOriginID);
				SortByColumnID.CopyID(other.SortByColumnID);
				AttributeHierarchyID.CopyID(other.AttributeHierarchyID);
			}
			ExplicitName_Changed = other.ExplicitName_Changed;
			InferredName_Changed = other.InferredName_Changed;
			ExplicitDataType_Changed = other.ExplicitDataType_Changed;
			DataCategory_Changed = other.DataCategory_Changed;
			Description_Changed = other.Description_Changed;
			IsHidden_Changed = other.IsHidden_Changed;
			IsUnique_Changed = other.IsUnique_Changed;
			IsKey_Changed = other.IsKey_Changed;
			IsNullable_Changed = other.IsNullable_Changed;
			Alignment_Changed = other.Alignment_Changed;
			TableDetailPosition_Changed = other.TableDetailPosition_Changed;
			IsDefaultLabel_Changed = other.IsDefaultLabel_Changed;
			IsDefaultImage_Changed = other.IsDefaultImage_Changed;
			SummarizeBy_Changed = other.SummarizeBy_Changed;
			Type_Changed = other.Type_Changed;
			SourceColumn_Changed = other.SourceColumn_Changed;
			Expression_Changed = other.Expression_Changed;
			FormatString_Changed = other.FormatString_Changed;
			IsAvailableInMDX_Changed = other.IsAvailableInMDX_Changed;
			SortByColumnID_Changed = other.SortByColumnID_Changed;
			KeepUniqueRows_Changed = other.KeepUniqueRows_Changed;
			DisplayOrdinal_Changed = other.DisplayOrdinal_Changed;
			SourceProviderType_Changed = other.SourceProviderType_Changed;
			DisplayFolder_Changed = other.DisplayFolder_Changed;
			ExplicitName_ChangedThroughRenameAPI = other.ExplicitName_ChangedThroughRenameAPI;
		}

		internal void MarkAllChanged()
		{
			ExplicitName_Changed = true;
			InferredName_Changed = true;
			ExplicitDataType_Changed = true;
			DataCategory_Changed = true;
			Description_Changed = true;
			IsHidden_Changed = true;
			IsUnique_Changed = true;
			IsKey_Changed = true;
			IsNullable_Changed = true;
			Alignment_Changed = true;
			TableDetailPosition_Changed = true;
			IsDefaultLabel_Changed = true;
			IsDefaultImage_Changed = true;
			SummarizeBy_Changed = true;
			Type_Changed = true;
			SourceColumn_Changed = true;
			Expression_Changed = true;
			FormatString_Changed = true;
			IsAvailableInMDX_Changed = true;
			SortByColumnID_Changed = true;
			KeepUniqueRows_Changed = true;
			DisplayOrdinal_Changed = true;
			SourceProviderType_Changed = true;
			DisplayFolder_Changed = true;
		}
	}

	internal enum Attribute
	{
		ID,
		TableID,
		ExplicitName,
		InferredName,
		ExplicitDataType,
		InferredDataType,
		DataCategory,
		Description,
		IsHidden,
		State,
		IsUnique,
		IsKey,
		IsNullable,
		Alignment,
		TableDetailPosition,
		IsDefaultLabel,
		IsDefaultImage,
		SummarizeBy,
		ColumnStorageID,
		Type,
		SourceColumn,
		ColumnOriginID,
		Expression,
		FormatString,
		IsAvailableInMDX,
		SortByColumnID,
		AttributeHierarchyID,
		ModifiedTime,
		StructureModifiedTime,
		RefreshedTime,
		SystemFlags,
		KeepUniqueRows,
		DisplayOrdinal,
		ErrorMessage,
		SourceProviderType,
		DisplayFolder
	}

	[Flags]
	public enum AttributeMask
	{
		None = 0,
		ID = 1,
		TableID = 2,
		ExplicitName = 4,
		InferredName = 8,
		ExplicitDataType = 0x10,
		InferredDataType = 0x20,
		DataCategory = 0x40,
		Description = 0x80,
		IsHidden = 0x100,
		State = 0x200,
		IsUnique = 0x400,
		IsKey = 0x800,
		IsNullable = 0x1000,
		Alignment = 0x2000,
		TableDetailPosition = 0x4000,
		IsDefaultLabel = 0x8000,
		IsDefaultImage = 0x10000,
		SummarizeBy = 0x20000,
		ColumnStorageID = 0x40000,
		Type = 0x80000,
		SourceColumn = 0x100000,
		ColumnOriginID = 0x200000,
		Expression = 0x400000,
		FormatString = 0x800000,
		IsAvailableInMDX = 0x1000000,
		SortByColumnID = 0x2000000,
		AttributeHierarchyID = 0x4000000,
		ModifiedTime = 0x8000000,
		StructureModifiedTime = 0x10000000,
		RefreshedTime = 0x20000000,
		SystemFlags = 0x40000000,
		KeepUniqueRows = int.MinValue,
		DisplayOrdinal = 1,
		ErrorMessage = 2,
		SourceProviderType = 4,
		DisplayFolder = 8
	}

	internal sealed class SchemaColumnMapper : ISchemaColumnMapper
	{
		private int[] mapping;

		private int impactTypeColumn;

		private int idColumn;

		private int parentIdColumn;

		public int[] ColumnMapping => mapping;

		public int ColumnID => idColumn;

		public int ColumnParentID => parentIdColumn;

		public int ColumnImpactType => impactTypeColumn;

		public SchemaColumnMapper(DataTable tbl)
		{
			mapping = new int[36];
			mapping[0] = tbl.Columns.IndexOf("ID");
			mapping[1] = tbl.Columns.IndexOf("TableID");
			mapping[2] = tbl.Columns.IndexOf("ExplicitName");
			mapping[3] = tbl.Columns.IndexOf("InferredName");
			mapping[4] = tbl.Columns.IndexOf("ExplicitDataType");
			mapping[5] = tbl.Columns.IndexOf("InferredDataType");
			mapping[6] = tbl.Columns.IndexOf("DataCategory");
			mapping[7] = tbl.Columns.IndexOf("Description");
			mapping[8] = tbl.Columns.IndexOf("IsHidden");
			mapping[9] = tbl.Columns.IndexOf("State");
			mapping[10] = tbl.Columns.IndexOf("IsUnique");
			mapping[11] = tbl.Columns.IndexOf("IsKey");
			mapping[12] = tbl.Columns.IndexOf("IsNullable");
			mapping[13] = tbl.Columns.IndexOf("Alignment");
			mapping[14] = tbl.Columns.IndexOf("TableDetailPosition");
			mapping[15] = tbl.Columns.IndexOf("IsDefaultLabel");
			mapping[16] = tbl.Columns.IndexOf("IsDefaultImage");
			mapping[17] = tbl.Columns.IndexOf("SummarizeBy");
			mapping[18] = tbl.Columns.IndexOf("ColumnStorageID");
			mapping[19] = tbl.Columns.IndexOf("Type");
			mapping[20] = tbl.Columns.IndexOf("SourceColumn");
			mapping[21] = tbl.Columns.IndexOf("ColumnOriginID");
			mapping[22] = tbl.Columns.IndexOf("Expression");
			mapping[23] = tbl.Columns.IndexOf("FormatString");
			mapping[24] = tbl.Columns.IndexOf("IsAvailableInMDX");
			mapping[25] = tbl.Columns.IndexOf("SortByColumnID");
			mapping[26] = tbl.Columns.IndexOf("AttributeHierarchyID");
			mapping[27] = tbl.Columns.IndexOf("ModifiedTime");
			mapping[28] = tbl.Columns.IndexOf("StructureModifiedTime");
			mapping[29] = tbl.Columns.IndexOf("RefreshedTime");
			mapping[30] = tbl.Columns.IndexOf("SystemFlags");
			mapping[31] = tbl.Columns.IndexOf("KeepUniqueRows");
			mapping[32] = tbl.Columns.IndexOf("DisplayOrdinal");
			mapping[33] = tbl.Columns.IndexOf("ErrorMessage");
			mapping[34] = tbl.Columns.IndexOf("SourceProviderType");
			mapping[35] = tbl.Columns.IndexOf("DisplayFolder");
			impactTypeColumn = tbl.Columns.IndexOf("ImpactType");
			idColumn = tbl.Columns.IndexOf("ID");
			parentIdColumn = tbl.Columns.IndexOf("TableID");
		}
	}

	private Data _data;

	public override MetadataObject Parent
	{
		get
		{
			return _data.TableID.Object;
		}
		internal set
		{
			Util.Verify(value == null || value is Table);
			_data.TableID.Object = (Table)value;
		}
	}

	public Table Table => (Table)Parent;

	public ColumnVariationCollection Variations { get; private set; }

	public ColumnAnnotationCollection Annotations { get; private set; }

	public ColumnExtendedMetadataCollection ExtendedMetadatas { get; private set; }

	public AttributeHierarchy AttributeHierarchy
	{
		get
		{
			return _data.AttributeHierarchyID.Object;
		}
		internal set
		{
			EnsureDatabaseModelOperation();
			_data.AttributeHierarchyID.Object = value;
		}
	}

	public bool IsNameInferred
	{
		get
		{
			return string.IsNullOrEmpty(ExplicitName);
		}
		set
		{
			if (IsNameInferred != value)
			{
				if (Table != null && (Table.Partitions.Count <= 0 || Table.Partitions[0].Type != PartitionSourceType.Calculated || Type == ColumnType.RowNumber || Type == ColumnType.Calculated))
				{
					throw new Exception($"Can't change type inference for Name property for column '{Table}'[{Name}]");
				}
				ExplicitName = (value ? string.Empty : InferredName);
			}
		}
	}

	public bool IsDataTypeInferred
	{
		get
		{
			return ExplicitDataType == DataType.Automatic;
		}
		set
		{
			if (IsDataTypeInferred == value)
			{
				return;
			}
			if (Table != null)
			{
				bool flag = Table.Partitions.Count > 0 && Table.Partitions[0].Type == PartitionSourceType.Calculated;
				if ((Type != ColumnType.Calculated && !flag) || Type == ColumnType.RowNumber)
				{
					throw new Exception($"Can't change type inference for DataType property for column '{Table}'[{Name}]");
				}
			}
			ExplicitDataType = (value ? DataType.Automatic : InferredDataType);
		}
	}

	public string Name
	{
		get
		{
			if (IsNameInferred)
			{
				return InferredName;
			}
			return ExplicitName;
		}
		set
		{
			ExplicitName = value;
		}
	}

	private string ExplicitName
	{
		get
		{
			return _data.ExplicitName;
		}
		set
		{
			if (Parent != null)
			{
				((Table)Parent).Columns.OnRename(this, string.IsNullOrEmpty(value) ? InferredName : value);
			}
			if (!PropertyHelper.AreValuesIdentical(_data.ExplicitName, value))
			{
				EnsureDatabaseModelOperation();
				_data.ExplicitName = value;
				_data.ExplicitName_Changed = true;
			}
		}
	}

	public string InferredName
	{
		get
		{
			return _data.InferredName;
		}
		set
		{
			if (Parent != null)
			{
				((Table)Parent).Columns.OnRename(this, value);
			}
			if (!PropertyHelper.AreValuesIdentical(_data.InferredName, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'InferredName' of object Column");
				}
				EnsureDatabaseModelOperation();
				_data.InferredName = value;
				_data.InferredName_Changed = true;
			}
		}
	}

	public DataType DataType
	{
		get
		{
			if (IsDataTypeInferred)
			{
				return InferredDataType;
			}
			return ExplicitDataType;
		}
		set
		{
			ExplicitDataType = value;
		}
	}

	private DataType ExplicitDataType
	{
		get
		{
			return _data.ExplicitDataType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.ExplicitDataType, value))
			{
				EnsureDatabaseModelOperation();
				_data.ExplicitDataType = value;
				_data.ExplicitDataType_Changed = true;
			}
		}
	}

	public DataType InferredDataType => _data.InferredDataType;

	public string DataCategory
	{
		get
		{
			return _data.DataCategory;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DataCategory, value))
			{
				EnsureDatabaseModelOperation();
				_data.DataCategory = value;
				_data.DataCategory_Changed = true;
			}
		}
	}

	public string Description
	{
		get
		{
			return _data.Description;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Description, value))
			{
				EnsureDatabaseModelOperation();
				_data.Description = value;
				_data.Description_Changed = true;
			}
		}
	}

	public bool IsHidden
	{
		get
		{
			return _data.IsHidden;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsHidden, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsHidden = value;
				_data.IsHidden_Changed = true;
			}
		}
	}

	public ObjectState State => _data.State;

	public bool IsUnique
	{
		get
		{
			return _data.IsUnique;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsUnique, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsUnique = value;
				_data.IsUnique_Changed = true;
			}
		}
	}

	public bool IsKey
	{
		get
		{
			return _data.IsKey;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsKey, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsKey = value;
				_data.IsKey_Changed = true;
			}
		}
	}

	public bool IsNullable
	{
		get
		{
			return _data.IsNullable;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsNullable, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsNullable = value;
				_data.IsNullable_Changed = true;
			}
		}
	}

	public Alignment Alignment
	{
		get
		{
			return _data.Alignment;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Alignment, value))
			{
				EnsureDatabaseModelOperation();
				_data.Alignment = value;
				_data.Alignment_Changed = true;
			}
		}
	}

	public int TableDetailPosition
	{
		get
		{
			return _data.TableDetailPosition;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.TableDetailPosition, value))
			{
				EnsureDatabaseModelOperation();
				_data.TableDetailPosition = value;
				_data.TableDetailPosition_Changed = true;
			}
		}
	}

	public bool IsDefaultLabel
	{
		get
		{
			return _data.IsDefaultLabel;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsDefaultLabel, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsDefaultLabel = value;
				_data.IsDefaultLabel_Changed = true;
			}
		}
	}

	public bool IsDefaultImage
	{
		get
		{
			return _data.IsDefaultImage;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsDefaultImage, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsDefaultImage = value;
				_data.IsDefaultImage_Changed = true;
			}
		}
	}

	public AggregateFunction SummarizeBy
	{
		get
		{
			return _data.SummarizeBy;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.SummarizeBy, value))
			{
				EnsureDatabaseModelOperation();
				_data.SummarizeBy = value;
				_data.SummarizeBy_Changed = true;
			}
		}
	}

	public ColumnStorage ColumnStorage => _data.ColumnStorageID.Object;

	public ColumnType Type
	{
		get
		{
			return _data.Type;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Type, value))
			{
				if (!base.IsNew)
				{
					throw new InvalidOperationException("Cannot modify read-only property 'Type' of object Column");
				}
				EnsureDatabaseModelOperation();
				_data.Type = value;
				_data.Type_Changed = true;
			}
		}
	}

	public string SourceColumn
	{
		get
		{
			return _data.SourceColumn;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.SourceColumn, value))
			{
				EnsureDatabaseModelOperation();
				_data.SourceColumn = value;
				_data.SourceColumn_Changed = true;
			}
		}
	}

	public Column ColumnOrigin => _data.ColumnOriginID.Object;

	public string Expression
	{
		get
		{
			return _data.Expression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.Expression, value))
			{
				EnsureDatabaseModelOperation();
				_data.Expression = value;
				_data.Expression_Changed = true;
			}
		}
	}

	public string FormatString
	{
		get
		{
			return _data.FormatString;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.FormatString, value))
			{
				EnsureDatabaseModelOperation();
				_data.FormatString = value;
				_data.FormatString_Changed = true;
			}
		}
	}

	public bool IsAvailableInMDX
	{
		get
		{
			return _data.IsAvailableInMDX;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.IsAvailableInMDX, value))
			{
				EnsureDatabaseModelOperation();
				_data.IsAvailableInMDX = value;
				_data.IsAvailableInMDX_Changed = true;
			}
		}
	}

	public Column SortByColumn
	{
		get
		{
			return _data.SortByColumnID.Object;
		}
		set
		{
			if (!_data.SortByColumnID.IsEqual(value))
			{
				EnsureDatabaseModelOperation();
				_data.SortByColumnID.Object = value;
				_data.SortByColumnID_Changed = true;
			}
		}
	}

	public DateTime ModifiedTime => _data.ModifiedTime;

	public DateTime StructureModifiedTime => _data.StructureModifiedTime;

	public DateTime RefreshedTime => _data.RefreshedTime;

	public SystemFlags SystemFlags => _data.SystemFlags;

	public bool KeepUniqueRows
	{
		get
		{
			return _data.KeepUniqueRows;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.KeepUniqueRows, value))
			{
				EnsureDatabaseModelOperation();
				_data.KeepUniqueRows = value;
				_data.KeepUniqueRows_Changed = true;
			}
		}
	}

	public int DisplayOrdinal
	{
		get
		{
			return _data.DisplayOrdinal;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayOrdinal, value))
			{
				EnsureDatabaseModelOperation();
				_data.DisplayOrdinal = value;
				_data.DisplayOrdinal_Changed = true;
			}
		}
	}

	public string ErrorMessage => _data.ErrorMessage;

	public string SourceProviderType
	{
		get
		{
			return _data.SourceProviderType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.SourceProviderType, value))
			{
				EnsureDatabaseModelOperation();
				_data.SourceProviderType = value;
				_data.SourceProviderType_Changed = true;
			}
		}
	}

	public string DisplayFolder
	{
		get
		{
			return _data.DisplayFolder;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayFolder, value))
			{
				EnsureDatabaseModelOperation();
				_data.DisplayFolder = value;
				_data.DisplayFolder_Changed = true;
			}
		}
	}

	bool INamedObject.HasNameChanged => _data.ExplicitName_Changed;

	public static string InvalidNameCharacters => "";

	public static int MaximumNameLength => 512;

	public override ObjectType ObjectType => ObjectType.Column;

	internal override string ClassName => "Column";

	internal override bool IsModified
	{
		get
		{
			if (!_data.ExplicitName_Changed && !_data.InferredName_Changed && !_data.ExplicitDataType_Changed && !_data.DataCategory_Changed && !_data.Description_Changed && !_data.IsHidden_Changed && !_data.IsUnique_Changed && !_data.IsKey_Changed && !_data.IsNullable_Changed && !_data.Alignment_Changed && !_data.TableDetailPosition_Changed && !_data.IsDefaultLabel_Changed && !_data.IsDefaultImage_Changed && !_data.SummarizeBy_Changed && !_data.Type_Changed && !_data.SourceColumn_Changed && !_data.Expression_Changed && !_data.FormatString_Changed && !_data.IsAvailableInMDX_Changed && !_data.SortByColumnID_Changed && !_data.KeepUniqueRows_Changed && !_data.DisplayOrdinal_Changed && !_data.SourceProviderType_Changed)
			{
				return _data.DisplayFolder_Changed;
			}
			return true;
		}
	}

	private bool IsOnlyRenamed
	{
		get
		{
			if (_data.ExplicitName_Changed && _data.ExplicitName_ChangedThroughRenameAPI && !_data.InferredName_Changed && !_data.ExplicitDataType_Changed && !_data.DataCategory_Changed && !_data.Description_Changed && !_data.IsHidden_Changed && !_data.IsUnique_Changed && !_data.IsKey_Changed && !_data.IsNullable_Changed && !_data.Alignment_Changed && !_data.TableDetailPosition_Changed && !_data.IsDefaultLabel_Changed && !_data.IsDefaultImage_Changed && !_data.SummarizeBy_Changed && !_data.Type_Changed && !_data.SourceColumn_Changed && !_data.Expression_Changed && !_data.FormatString_Changed && !_data.IsAvailableInMDX_Changed && !_data.SortByColumnID_Changed && !_data.KeepUniqueRows_Changed && !_data.DisplayOrdinal_Changed && !_data.SourceProviderType_Changed)
			{
				return !_data.DisplayFolder_Changed;
			}
			return false;
		}
	}

	public override bool IsSystemObject => (SystemFlags & SystemFlags.SystemObject) != 0;

	public override bool IsStorageObject => false;

	public Column()
	{
		_data = new Data(this);
		_data.ExplicitName = "";
		_data.InferredName = "";
		_data.ExplicitDataType = PropertyHelper.DataTypeDefaultFromXsd(1);
		_data.InferredDataType = PropertyHelper.DataTypeDefaultFromXsd(19);
		_data.DataCategory = "";
		_data.Description = "";
		_data.State = PropertyHelper.ObjectStateDefaultFromXsd(1);
		_data.IsNullable = PropertyHelper.BooleanDefaultFromXsd(value: true);
		_data.Alignment = PropertyHelper.AlignmentDefaultFromXsd(1);
		_data.TableDetailPosition = PropertyHelper.Int32DefaultFromXsd(-1);
		_data.SummarizeBy = PropertyHelper.AggregateFunctionDefaultFromXsd(1);
		_data.Type = PropertyHelper.ColumnTypeDefaultFromXsd(1);
		_data.SourceColumn = "";
		_data.Expression = "";
		_data.FormatString = "";
		_data.IsAvailableInMDX = PropertyHelper.BooleanDefaultFromXsd(value: true);
		_data.SystemFlags = PropertyHelper.SystemFlagsDefaultFromXsd(0);
		_data.KeepUniqueRows = PropertyHelper.BooleanDefaultFromXsd(value: false);
		_data.ErrorMessage = "";
		_data.SourceProviderType = "";
		_data.DisplayFolder = "";
		Variations = new ColumnVariationCollection(this);
		Annotations = new ColumnAnnotationCollection(this);
		ExtendedMetadatas = new ColumnExtendedMetadataCollection(this);
	}

	public Column CloneSubTreeNoReferences()
	{
		Column column = new Column();
		column.CopyFrom(this);
		foreach (Variation variation in Variations)
		{
			column.Variations.Add(variation.CloneSubTreeNoReferences());
		}
		foreach (Annotation annotation in Annotations)
		{
			column.Annotations.Add(annotation.CloneSubTreeNoReferences());
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			column.ExtendedMetadatas.Add(extendedMetadata.CloneSubTreeNoReferences());
		}
		column.AttributeHierarchy = ((AttributeHierarchy != null) ? AttributeHierarchy.CloneSubTreeNoReferences() : null);
		return column;
	}

	internal override void WalkTree(Action<MetadataObject> action)
	{
		action(this);
		foreach (Variation variation in Variations)
		{
			variation.WalkTree(action);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.WalkTree(action);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.WalkTree(action);
		}
		if (AttributeHierarchy != null)
		{
			AttributeHierarchy.WalkTree(action);
		}
		if (ColumnStorage != null)
		{
			ColumnStorage.WalkTree(action);
		}
	}

	internal override MetadataObject CloneData()
	{
		Column column = new Column();
		column.ID = base.ID;
		column._data.CopyData(_data, copyIds: true);
		return column;
	}

	internal void CollectObjects(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Util.DebugVerify(!base.ID.IsNull);
		objectMap[base.ID] = this;
		foreach (Variation variation in Variations)
		{
			variation.CollectObjects(objectMap);
		}
		foreach (Annotation annotation in Annotations)
		{
			annotation.CollectObjects(objectMap);
		}
		foreach (ExtendedMetadata extendedMetadata in ExtendedMetadatas)
		{
			extendedMetadata.CollectObjects(objectMap);
		}
		if (AttributeHierarchy != null)
		{
			AttributeHierarchy.CollectObjects(objectMap);
		}
		if (ColumnStorage != null)
		{
			ColumnStorage.CollectObjects(objectMap);
		}
	}

	internal void CopyFrom(Column other)
	{
		_data.CopyData(other._data, copyIds: false);
		_data.MarkAllChanged();
	}

	internal override void ClearChangedFlags()
	{
		_data.ClearChangedFlags();
		ClearRefreshRequests();
	}

	internal override void ShallowClearCollections()
	{
		Variations.ShallowClear();
		Annotations.ShallowClear();
		ExtendedMetadatas.ShallowClear();
	}

	internal override void Update(MetadataObject otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		Column column = (Column)otherBase;
		base.ID = column.ID;
		base.IsNew = false;
		_data.CopyData(column._data, copyIds: true);
		ClearRefreshRequests();
		objectMap[base.ID] = this;
		Variations.Update(column.Variations, objectMap);
		Annotations.Update(column.Annotations, objectMap);
		ExtendedMetadatas.Update(column.ExtendedMetadatas, objectMap);
		_data.AttributeHierarchyID.Update(column._data.AttributeHierarchyID, objectMap);
		_data.ColumnStorageID.Update(column._data.ColumnStorageID, objectMap);
	}

	internal override void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		base.IsNew = false;
		objectMap[base.ID] = this;
		Variations.UpdateNew(objectMap);
		Annotations.UpdateNew(objectMap);
		ExtendedMetadatas.UpdateNew(objectMap);
		_data.AttributeHierarchyID.UpdateNew(objectMap);
		_data.ColumnStorageID.UpdateNew(objectMap);
	}

	internal override void Load(DataRow row, int[] columnMapping)
	{
		int num = columnMapping[0];
		if (num < 0)
		{
			Util.Oops("ID column is missing in the discover result");
		}
		base.ID = (ulong)row[num];
		base.IsNew = false;
		_data.TableID.Load(row, columnMapping);
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			if (!(obj is DBNull))
			{
				_data.ExplicitName = PropertyHelper.ConvertDataToString(obj);
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			if (!(obj2 is DBNull))
			{
				_data.InferredName = PropertyHelper.ConvertDataToString(obj2);
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			if (!(obj3 is DBNull))
			{
				_data.ExplicitDataType = PropertyHelper.ConvertDataToDataType(obj3);
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			if (!(obj4 is DBNull))
			{
				_data.InferredDataType = PropertyHelper.ConvertDataToDataType(obj4);
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			if (!(obj5 is DBNull))
			{
				_data.DataCategory = PropertyHelper.ConvertDataToString(obj5);
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			if (!(obj6 is DBNull))
			{
				_data.Description = PropertyHelper.ConvertDataToString(obj6);
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			if (!(obj7 is DBNull))
			{
				_data.IsHidden = PropertyHelper.ConvertDataToBoolean(obj7);
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			if (!(obj8 is DBNull))
			{
				_data.State = PropertyHelper.ConvertDataToObjectState(obj8);
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			if (!(obj9 is DBNull))
			{
				_data.IsUnique = PropertyHelper.ConvertDataToBoolean(obj9);
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			if (!(obj10 is DBNull))
			{
				_data.IsKey = PropertyHelper.ConvertDataToBoolean(obj10);
			}
		}
		int num12 = columnMapping[12];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			if (!(obj11 is DBNull))
			{
				_data.IsNullable = PropertyHelper.ConvertDataToBoolean(obj11);
			}
		}
		int num13 = columnMapping[13];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			if (!(obj12 is DBNull))
			{
				_data.Alignment = PropertyHelper.ConvertDataToAlignment(obj12);
			}
		}
		int num14 = columnMapping[14];
		if (num14 != -1)
		{
			object obj13 = row[num14];
			if (!(obj13 is DBNull))
			{
				_data.TableDetailPosition = PropertyHelper.ConvertDataToInt32(obj13);
			}
		}
		int num15 = columnMapping[15];
		if (num15 != -1)
		{
			object obj14 = row[num15];
			if (!(obj14 is DBNull))
			{
				_data.IsDefaultLabel = PropertyHelper.ConvertDataToBoolean(obj14);
			}
		}
		int num16 = columnMapping[16];
		if (num16 != -1)
		{
			object obj15 = row[num16];
			if (!(obj15 is DBNull))
			{
				_data.IsDefaultImage = PropertyHelper.ConvertDataToBoolean(obj15);
			}
		}
		int num17 = columnMapping[17];
		if (num17 != -1)
		{
			object obj16 = row[num17];
			if (!(obj16 is DBNull))
			{
				_data.SummarizeBy = PropertyHelper.ConvertDataToAggregateFunction(obj16);
			}
		}
		_data.ColumnStorageID.Load(row, columnMapping);
		int num18 = columnMapping[19];
		if (num18 != -1)
		{
			object obj17 = row[num18];
			if (!(obj17 is DBNull))
			{
				_data.Type = PropertyHelper.ConvertDataToColumnType(obj17);
			}
		}
		int num19 = columnMapping[20];
		if (num19 != -1)
		{
			object obj18 = row[num19];
			if (!(obj18 is DBNull))
			{
				_data.SourceColumn = PropertyHelper.ConvertDataToString(obj18);
			}
		}
		_data.ColumnOriginID.Load(row, columnMapping);
		int num20 = columnMapping[22];
		if (num20 != -1)
		{
			object obj19 = row[num20];
			if (!(obj19 is DBNull))
			{
				_data.Expression = PropertyHelper.ConvertDataToString(obj19);
			}
		}
		int num21 = columnMapping[23];
		if (num21 != -1)
		{
			object obj20 = row[num21];
			if (!(obj20 is DBNull))
			{
				_data.FormatString = PropertyHelper.ConvertDataToString(obj20);
			}
		}
		int num22 = columnMapping[24];
		if (num22 != -1)
		{
			object obj21 = row[num22];
			if (!(obj21 is DBNull))
			{
				_data.IsAvailableInMDX = PropertyHelper.ConvertDataToBoolean(obj21);
			}
		}
		_data.SortByColumnID.Load(row, columnMapping);
		_data.AttributeHierarchyID.Load(row, columnMapping);
		int num23 = columnMapping[27];
		if (num23 != -1)
		{
			object obj22 = row[num23];
			if (!(obj22 is DBNull))
			{
				_data.ModifiedTime = PropertyHelper.ConvertDataToDateTime(obj22);
			}
		}
		int num24 = columnMapping[28];
		if (num24 != -1)
		{
			object obj23 = row[num24];
			if (!(obj23 is DBNull))
			{
				_data.StructureModifiedTime = PropertyHelper.ConvertDataToDateTime(obj23);
			}
		}
		int num25 = columnMapping[29];
		if (num25 != -1)
		{
			object obj24 = row[num25];
			if (!(obj24 is DBNull))
			{
				_data.RefreshedTime = PropertyHelper.ConvertDataToDateTime(obj24);
			}
		}
		int num26 = columnMapping[30];
		if (num26 != -1)
		{
			object obj25 = row[num26];
			if (!(obj25 is DBNull))
			{
				_data.SystemFlags = PropertyHelper.ConvertDataToSystemFlags(obj25);
			}
		}
		int num27 = columnMapping[31];
		if (num27 != -1)
		{
			object obj26 = row[num27];
			if (!(obj26 is DBNull))
			{
				_data.KeepUniqueRows = PropertyHelper.ConvertDataToBoolean(obj26);
			}
		}
		int num28 = columnMapping[32];
		if (num28 != -1)
		{
			object obj27 = row[num28];
			if (!(obj27 is DBNull))
			{
				_data.DisplayOrdinal = PropertyHelper.ConvertDataToInt32(obj27);
			}
		}
		int num29 = columnMapping[33];
		if (num29 != -1)
		{
			object obj28 = row[num29];
			if (!(obj28 is DBNull))
			{
				_data.ErrorMessage = PropertyHelper.ConvertDataToString(obj28);
			}
		}
		int num30 = columnMapping[34];
		if (num30 != -1)
		{
			object obj29 = row[num30];
			if (!(obj29 is DBNull))
			{
				_data.SourceProviderType = PropertyHelper.ConvertDataToString(obj29);
			}
		}
		int num31 = columnMapping[35];
		if (num31 != -1)
		{
			object obj30 = row[num31];
			if (!(obj30 is DBNull))
			{
				_data.DisplayFolder = PropertyHelper.ConvertDataToString(obj30);
			}
		}
	}

	internal override void ApplyImpact(DataRow row, int[] columnMapping, out ulong uAttributeMask)
	{
		int num = columnMapping[0];
		if (num < 0)
		{
			Util.Oops("ID column is missing in the discover result");
		}
		Util.DebugVerify((ulong)row[0] == base.ID);
		AttributeMask attributeMask = AttributeMask.None;
		int num2 = columnMapping[2];
		if (num2 != -1)
		{
			object obj = row[num2];
			string text = ((obj is DBNull) ? null : PropertyHelper.ConvertDataToString(obj));
			if (!PropertyHelper.AreValuesIdentical(_data.ExplicitName, text))
			{
				_data.ExplicitName = text;
				attributeMask |= AttributeMask.ExplicitName;
			}
		}
		int num3 = columnMapping[3];
		if (num3 != -1)
		{
			object obj2 = row[num3];
			string text2 = ((obj2 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj2));
			if (!PropertyHelper.AreValuesIdentical(_data.InferredName, text2))
			{
				_data.InferredName = text2;
				attributeMask |= AttributeMask.InferredName;
			}
		}
		int num4 = columnMapping[4];
		if (num4 != -1)
		{
			object obj3 = row[num4];
			DataType dataType = ((!(obj3 is DBNull)) ? PropertyHelper.ConvertDataToDataType(obj3) : ((DataType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.ExplicitDataType, dataType))
			{
				_data.ExplicitDataType = dataType;
				attributeMask |= AttributeMask.ExplicitDataType;
			}
		}
		int num5 = columnMapping[5];
		if (num5 != -1)
		{
			object obj4 = row[num5];
			DataType dataType2 = ((!(obj4 is DBNull)) ? PropertyHelper.ConvertDataToDataType(obj4) : ((DataType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.InferredDataType, dataType2))
			{
				_data.InferredDataType = dataType2;
				attributeMask |= AttributeMask.InferredDataType;
			}
		}
		int num6 = columnMapping[6];
		if (num6 != -1)
		{
			object obj5 = row[num6];
			string text3 = ((obj5 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj5));
			if (!PropertyHelper.AreValuesIdentical(_data.DataCategory, text3))
			{
				_data.DataCategory = text3;
				attributeMask |= AttributeMask.DataCategory;
			}
		}
		int num7 = columnMapping[7];
		if (num7 != -1)
		{
			object obj6 = row[num7];
			string text4 = ((obj6 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj6));
			if (!PropertyHelper.AreValuesIdentical(_data.Description, text4))
			{
				_data.Description = text4;
				attributeMask |= AttributeMask.Description;
			}
		}
		int num8 = columnMapping[8];
		if (num8 != -1)
		{
			object obj7 = row[num8];
			bool flag = !(obj7 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj7);
			if (!PropertyHelper.AreValuesIdentical(_data.IsHidden, flag))
			{
				_data.IsHidden = flag;
				attributeMask |= AttributeMask.IsHidden;
			}
		}
		int num9 = columnMapping[9];
		if (num9 != -1)
		{
			object obj8 = row[num9];
			ObjectState objectState = ((!(obj8 is DBNull)) ? PropertyHelper.ConvertDataToObjectState(obj8) : ((ObjectState)0));
			if (!PropertyHelper.AreValuesIdentical(_data.State, objectState))
			{
				_data.State = objectState;
				attributeMask |= AttributeMask.State;
			}
		}
		int num10 = columnMapping[10];
		if (num10 != -1)
		{
			object obj9 = row[num10];
			bool flag2 = !(obj9 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj9);
			if (!PropertyHelper.AreValuesIdentical(_data.IsUnique, flag2))
			{
				_data.IsUnique = flag2;
				attributeMask |= AttributeMask.IsUnique;
			}
		}
		int num11 = columnMapping[11];
		if (num11 != -1)
		{
			object obj10 = row[num11];
			bool flag3 = !(obj10 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj10);
			if (!PropertyHelper.AreValuesIdentical(_data.IsKey, flag3))
			{
				_data.IsKey = flag3;
				attributeMask |= AttributeMask.IsKey;
			}
		}
		int num12 = columnMapping[12];
		if (num12 != -1)
		{
			object obj11 = row[num12];
			bool flag4 = !(obj11 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj11);
			if (!PropertyHelper.AreValuesIdentical(_data.IsNullable, flag4))
			{
				_data.IsNullable = flag4;
				attributeMask |= AttributeMask.IsNullable;
			}
		}
		int num13 = columnMapping[13];
		if (num13 != -1)
		{
			object obj12 = row[num13];
			Alignment alignment = ((!(obj12 is DBNull)) ? PropertyHelper.ConvertDataToAlignment(obj12) : ((Alignment)0));
			if (!PropertyHelper.AreValuesIdentical(_data.Alignment, alignment))
			{
				_data.Alignment = alignment;
				attributeMask |= AttributeMask.Alignment;
			}
		}
		int num14 = columnMapping[14];
		if (num14 != -1)
		{
			object obj13 = row[num14];
			int num15 = ((!(obj13 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj13) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.TableDetailPosition, num15))
			{
				_data.TableDetailPosition = num15;
				attributeMask |= AttributeMask.TableDetailPosition;
			}
		}
		int num16 = columnMapping[15];
		if (num16 != -1)
		{
			object obj14 = row[num16];
			bool flag5 = !(obj14 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj14);
			if (!PropertyHelper.AreValuesIdentical(_data.IsDefaultLabel, flag5))
			{
				_data.IsDefaultLabel = flag5;
				attributeMask |= AttributeMask.IsDefaultLabel;
			}
		}
		int num17 = columnMapping[16];
		if (num17 != -1)
		{
			object obj15 = row[num17];
			bool flag6 = !(obj15 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj15);
			if (!PropertyHelper.AreValuesIdentical(_data.IsDefaultImage, flag6))
			{
				_data.IsDefaultImage = flag6;
				attributeMask |= AttributeMask.IsDefaultImage;
			}
		}
		int num18 = columnMapping[17];
		if (num18 != -1)
		{
			object obj16 = row[num18];
			AggregateFunction aggregateFunction = ((!(obj16 is DBNull)) ? PropertyHelper.ConvertDataToAggregateFunction(obj16) : ((AggregateFunction)0));
			if (!PropertyHelper.AreValuesIdentical(_data.SummarizeBy, aggregateFunction))
			{
				_data.SummarizeBy = aggregateFunction;
				attributeMask |= AttributeMask.SummarizeBy;
			}
		}
		if (_data.ColumnStorageID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ColumnStorageID;
		}
		int num19 = columnMapping[19];
		if (num19 != -1)
		{
			object obj17 = row[num19];
			ColumnType columnType = ((!(obj17 is DBNull)) ? PropertyHelper.ConvertDataToColumnType(obj17) : ((ColumnType)0));
			if (!PropertyHelper.AreValuesIdentical(_data.Type, columnType))
			{
				_data.Type = columnType;
				attributeMask |= AttributeMask.Type;
			}
		}
		int num20 = columnMapping[20];
		if (num20 != -1)
		{
			object obj18 = row[num20];
			string text5 = ((obj18 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj18));
			if (!PropertyHelper.AreValuesIdentical(_data.SourceColumn, text5))
			{
				_data.SourceColumn = text5;
				attributeMask |= AttributeMask.SourceColumn;
			}
		}
		if (_data.ColumnOriginID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.ColumnOriginID;
		}
		int num21 = columnMapping[22];
		if (num21 != -1)
		{
			object obj19 = row[num21];
			string text6 = ((obj19 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj19));
			if (!PropertyHelper.AreValuesIdentical(_data.Expression, text6))
			{
				_data.Expression = text6;
				attributeMask |= AttributeMask.Expression;
			}
		}
		int num22 = columnMapping[23];
		if (num22 != -1)
		{
			object obj20 = row[num22];
			string text7 = ((obj20 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj20));
			if (!PropertyHelper.AreValuesIdentical(_data.FormatString, text7))
			{
				_data.FormatString = text7;
				attributeMask |= AttributeMask.FormatString;
			}
		}
		int num23 = columnMapping[24];
		if (num23 != -1)
		{
			object obj21 = row[num23];
			bool flag7 = !(obj21 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj21);
			if (!PropertyHelper.AreValuesIdentical(_data.IsAvailableInMDX, flag7))
			{
				_data.IsAvailableInMDX = flag7;
				attributeMask |= AttributeMask.IsAvailableInMDX;
			}
		}
		if (_data.SortByColumnID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.SortByColumnID;
		}
		if (_data.AttributeHierarchyID.ApplyImpact(row, columnMapping))
		{
			attributeMask |= AttributeMask.AttributeHierarchyID;
		}
		int num24 = columnMapping[27];
		if (num24 != -1)
		{
			object obj22 = row[num24];
			DateTime dateTime = ((obj22 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj22));
			if (!PropertyHelper.AreValuesIdentical(_data.ModifiedTime, dateTime))
			{
				_data.ModifiedTime = dateTime;
				attributeMask |= AttributeMask.ModifiedTime;
			}
		}
		int num25 = columnMapping[28];
		if (num25 != -1)
		{
			object obj23 = row[num25];
			DateTime dateTime2 = ((obj23 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj23));
			if (!PropertyHelper.AreValuesIdentical(_data.StructureModifiedTime, dateTime2))
			{
				_data.StructureModifiedTime = dateTime2;
				attributeMask |= AttributeMask.StructureModifiedTime;
			}
		}
		int num26 = columnMapping[29];
		if (num26 != -1)
		{
			object obj24 = row[num26];
			DateTime dateTime3 = ((obj24 is DBNull) ? default(DateTime) : PropertyHelper.ConvertDataToDateTime(obj24));
			if (!PropertyHelper.AreValuesIdentical(_data.RefreshedTime, dateTime3))
			{
				_data.RefreshedTime = dateTime3;
				attributeMask |= AttributeMask.RefreshedTime;
			}
		}
		int num27 = columnMapping[30];
		if (num27 != -1)
		{
			object obj25 = row[num27];
			SystemFlags systemFlags = ((!(obj25 is DBNull)) ? PropertyHelper.ConvertDataToSystemFlags(obj25) : SystemFlags.None);
			if (!PropertyHelper.AreValuesIdentical(_data.SystemFlags, systemFlags))
			{
				_data.SystemFlags = systemFlags;
				attributeMask |= AttributeMask.SystemFlags;
			}
		}
		int num28 = columnMapping[31];
		if (num28 != -1)
		{
			object obj26 = row[num28];
			bool flag8 = !(obj26 is DBNull) && PropertyHelper.ConvertDataToBoolean(obj26);
			if (!PropertyHelper.AreValuesIdentical(_data.KeepUniqueRows, flag8))
			{
				_data.KeepUniqueRows = flag8;
				attributeMask |= AttributeMask.KeepUniqueRows;
			}
		}
		int num29 = columnMapping[32];
		if (num29 != -1)
		{
			object obj27 = row[num29];
			int num30 = ((!(obj27 is DBNull)) ? PropertyHelper.ConvertDataToInt32(obj27) : 0);
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayOrdinal, num30))
			{
				_data.DisplayOrdinal = num30;
				attributeMask |= AttributeMask.ID;
			}
		}
		int num31 = columnMapping[33];
		if (num31 != -1)
		{
			object obj28 = row[num31];
			string text8 = ((obj28 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj28));
			if (!PropertyHelper.AreValuesIdentical(_data.ErrorMessage, text8))
			{
				_data.ErrorMessage = text8;
				attributeMask |= AttributeMask.TableID;
			}
		}
		int num32 = columnMapping[34];
		if (num32 != -1)
		{
			object obj29 = row[num32];
			string text9 = ((obj29 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj29));
			if (!PropertyHelper.AreValuesIdentical(_data.SourceProviderType, text9))
			{
				_data.SourceProviderType = text9;
				attributeMask |= AttributeMask.ExplicitName;
			}
		}
		int num33 = columnMapping[35];
		if (num33 != -1)
		{
			object obj30 = row[num33];
			string text10 = ((obj30 is DBNull) ? null : PropertyHelper.ConvertDataToString(obj30));
			if (!PropertyHelper.AreValuesIdentical(_data.DisplayFolder, text10))
			{
				_data.DisplayFolder = text10;
				attributeMask |= AttributeMask.InferredName;
			}
		}
		uAttributeMask = (ulong)attributeMask;
	}

	internal override void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects)
	{
		if (postLoad)
		{
			_data.TableID.FixReferences(objectMap);
			Parent = _data.TableID.Object;
			if (Parent != null)
			{
				((Table)Parent).Columns.Add(this);
			}
			if (Parent == null)
			{
				rootObjects.Add(this);
			}
		}
		_data.ColumnStorageID.FixReferences(objectMap);
		_data.ColumnOriginID.FixReferences(objectMap);
		_data.SortByColumnID.FixReferences(objectMap);
		_data.AttributeHierarchyID.FixReferences(objectMap);
	}

	private XElement FormatCreateRequest(ScriptGenerationMode mode)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Create, mode);
		if ((_data.ExplicitName_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 2, mode))
		{
			DDLUtil.AddProperty(xElement, "ExplicitName", PropertyHelper.ConvertStringToXml(_data.ExplicitName));
		}
		if ((_data.InferredName_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 3, mode))
		{
			DDLUtil.AddProperty(xElement, "InferredName", PropertyHelper.ConvertStringToXml(_data.InferredName));
		}
		if ((_data.ExplicitDataType_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 4, mode))
		{
			DDLUtil.AddProperty(xElement, "ExplicitDataType", PropertyHelper.ConvertDataTypeToXml(_data.ExplicitDataType));
		}
		if ((_data.DataCategory_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 6, mode))
		{
			DDLUtil.AddProperty(xElement, "DataCategory", PropertyHelper.ConvertStringToXml(_data.DataCategory));
		}
		if ((_data.Description_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 7, mode))
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if ((_data.IsHidden_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 8, mode))
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if ((_data.IsUnique_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 10, mode))
		{
			DDLUtil.AddProperty(xElement, "IsUnique", PropertyHelper.ConvertBooleanToXml(_data.IsUnique));
		}
		if ((_data.IsKey_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 11, mode))
		{
			DDLUtil.AddProperty(xElement, "IsKey", PropertyHelper.ConvertBooleanToXml(_data.IsKey));
		}
		if ((_data.IsNullable_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 12, mode))
		{
			DDLUtil.AddProperty(xElement, "IsNullable", PropertyHelper.ConvertBooleanToXml(_data.IsNullable));
		}
		if ((_data.Alignment_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 13, mode))
		{
			DDLUtil.AddProperty(xElement, "Alignment", PropertyHelper.ConvertAlignmentToXml(_data.Alignment));
		}
		if ((_data.TableDetailPosition_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 14, mode))
		{
			DDLUtil.AddProperty(xElement, "TableDetailPosition", PropertyHelper.ConvertInt32ToXml(_data.TableDetailPosition));
		}
		if ((_data.IsDefaultLabel_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 15, mode))
		{
			DDLUtil.AddProperty(xElement, "IsDefaultLabel", PropertyHelper.ConvertBooleanToXml(_data.IsDefaultLabel));
		}
		if ((_data.IsDefaultImage_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 16, mode))
		{
			DDLUtil.AddProperty(xElement, "IsDefaultImage", PropertyHelper.ConvertBooleanToXml(_data.IsDefaultImage));
		}
		if ((_data.SummarizeBy_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 17, mode))
		{
			DDLUtil.AddProperty(xElement, "SummarizeBy", PropertyHelper.ConvertAggregateFunctionToXml(_data.SummarizeBy));
		}
		if ((_data.Type_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 19, mode))
		{
			DDLUtil.AddProperty(xElement, "Type", PropertyHelper.ConvertColumnTypeToXml(_data.Type));
		}
		if ((_data.SourceColumn_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 20, mode))
		{
			DDLUtil.AddProperty(xElement, "SourceColumn", PropertyHelper.ConvertStringToXml(_data.SourceColumn));
		}
		if ((_data.Expression_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 22, mode))
		{
			DDLUtil.AddProperty(xElement, "Expression", PropertyHelper.ConvertStringToXml(_data.Expression));
		}
		if ((_data.FormatString_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 23, mode))
		{
			DDLUtil.AddProperty(xElement, "FormatString", PropertyHelper.ConvertStringToXml(_data.FormatString));
		}
		if ((_data.IsAvailableInMDX_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 24, mode))
		{
			DDLUtil.AddProperty(xElement, "IsAvailableInMDX", PropertyHelper.ConvertBooleanToXml(_data.IsAvailableInMDX));
		}
		if (_data.SortByColumnID_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			_data.SortByColumnID.AddToXml(xElement, mode);
		}
		if ((_data.KeepUniqueRows_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 31, mode))
		{
			DDLUtil.AddProperty(xElement, "KeepUniqueRows", PropertyHelper.ConvertBooleanToXml(_data.KeepUniqueRows));
		}
		if ((_data.DisplayOrdinal_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 32, mode))
		{
			DDLUtil.AddProperty(xElement, "DisplayOrdinal", PropertyHelper.ConvertInt32ToXml(_data.DisplayOrdinal));
		}
		if ((_data.SourceProviderType_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 34, mode))
		{
			DDLUtil.AddProperty(xElement, "SourceProviderType", PropertyHelper.ConvertStringToXml(_data.SourceProviderType));
		}
		if ((_data.DisplayFolder_Changed || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade) && !DDLUtil.SkipProperty(this, 35, mode))
		{
			DDLUtil.AddProperty(xElement, "DisplayFolder", PropertyHelper.ConvertStringToXml(_data.DisplayFolder));
		}
		return xElement;
	}

	private XElement FormatRenameRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Rename);
		DDLUtil.AddProperty(xElement, "ExplicitName", PropertyHelper.ConvertStringToXml(_data.ExplicitName));
		return xElement;
	}

	private XElement FormatAlterRequest()
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Alter);
		if (_data.ExplicitName_Changed && !_data.ExplicitName_ChangedThroughRenameAPI)
		{
			DDLUtil.AddProperty(xElement, "ExplicitName", PropertyHelper.ConvertStringToXml(_data.ExplicitName));
		}
		if (_data.InferredName_Changed)
		{
			Util.Oops("read-only attribute was modified");
		}
		if (_data.ExplicitDataType_Changed)
		{
			DDLUtil.AddProperty(xElement, "ExplicitDataType", PropertyHelper.ConvertDataTypeToXml(_data.ExplicitDataType));
		}
		if (_data.DataCategory_Changed)
		{
			DDLUtil.AddProperty(xElement, "DataCategory", PropertyHelper.ConvertStringToXml(_data.DataCategory));
		}
		if (_data.Description_Changed)
		{
			DDLUtil.AddProperty(xElement, "Description", PropertyHelper.ConvertStringToXml(_data.Description));
		}
		if (_data.IsHidden_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsHidden", PropertyHelper.ConvertBooleanToXml(_data.IsHidden));
		}
		if (_data.IsUnique_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsUnique", PropertyHelper.ConvertBooleanToXml(_data.IsUnique));
		}
		if (_data.IsKey_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsKey", PropertyHelper.ConvertBooleanToXml(_data.IsKey));
		}
		if (_data.IsNullable_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsNullable", PropertyHelper.ConvertBooleanToXml(_data.IsNullable));
		}
		if (_data.Alignment_Changed)
		{
			DDLUtil.AddProperty(xElement, "Alignment", PropertyHelper.ConvertAlignmentToXml(_data.Alignment));
		}
		if (_data.TableDetailPosition_Changed)
		{
			DDLUtil.AddProperty(xElement, "TableDetailPosition", PropertyHelper.ConvertInt32ToXml(_data.TableDetailPosition));
		}
		if (_data.IsDefaultLabel_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsDefaultLabel", PropertyHelper.ConvertBooleanToXml(_data.IsDefaultLabel));
		}
		if (_data.IsDefaultImage_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsDefaultImage", PropertyHelper.ConvertBooleanToXml(_data.IsDefaultImage));
		}
		if (_data.SummarizeBy_Changed)
		{
			DDLUtil.AddProperty(xElement, "SummarizeBy", PropertyHelper.ConvertAggregateFunctionToXml(_data.SummarizeBy));
		}
		if (_data.Type_Changed)
		{
			Util.Oops("read-only attribute was modified");
		}
		if (_data.SourceColumn_Changed)
		{
			DDLUtil.AddProperty(xElement, "SourceColumn", PropertyHelper.ConvertStringToXml(_data.SourceColumn));
		}
		if (_data.Expression_Changed)
		{
			DDLUtil.AddProperty(xElement, "Expression", PropertyHelper.ConvertStringToXml(_data.Expression));
		}
		if (_data.FormatString_Changed)
		{
			DDLUtil.AddProperty(xElement, "FormatString", PropertyHelper.ConvertStringToXml(_data.FormatString));
		}
		if (_data.IsAvailableInMDX_Changed)
		{
			DDLUtil.AddProperty(xElement, "IsAvailableInMDX", PropertyHelper.ConvertBooleanToXml(_data.IsAvailableInMDX));
		}
		if (_data.SortByColumnID_Changed)
		{
			_data.SortByColumnID.AddToXml(xElement);
		}
		if (_data.KeepUniqueRows_Changed)
		{
			DDLUtil.AddProperty(xElement, "KeepUniqueRows", PropertyHelper.ConvertBooleanToXml(_data.KeepUniqueRows));
		}
		if (_data.DisplayOrdinal_Changed)
		{
			DDLUtil.AddProperty(xElement, "DisplayOrdinal", PropertyHelper.ConvertInt32ToXml(_data.DisplayOrdinal));
		}
		if (_data.SourceProviderType_Changed)
		{
			DDLUtil.AddProperty(xElement, "SourceProviderType", PropertyHelper.ConvertStringToXml(_data.SourceProviderType));
		}
		if (_data.DisplayFolder_Changed)
		{
			DDLUtil.AddProperty(xElement, "DisplayFolder", PropertyHelper.ConvertStringToXml(_data.DisplayFolder));
		}
		return xElement;
	}

	internal override void CollectRequests(ScriptGenerationMode mode, RequestCollection requests)
	{
		if (mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Regular && mode != ScriptGenerationMode.Upgrade)
		{
			Util.Oops("Unknown script generation mode {0}", mode);
		}
		if (base.IsNew || mode == ScriptGenerationMode.Create || mode == ScriptGenerationMode.Upgrade)
		{
			requests.Add(new DDLRequest(DDLType.Create, ObjectType.Column, FormatCreateRequest(mode)));
		}
		else if (IsModified)
		{
			if (_data.ExplicitName_ChangedThroughRenameAPI)
			{
				requests.Add(new DDLRequest(DDLType.Rename, ObjectType.Column, FormatRenameRequest()));
			}
			if (!IsOnlyRenamed)
			{
				if (!Server.DisableValidation && _data.ExplicitName_ChangedThroughRenameAPI)
				{
					throw new OopsException("Can't combine Rename request with other changes. Need to call Update before and after calling Rename.");
				}
				if (mode != ScriptGenerationMode.Upgrade)
				{
					requests.Add(new DDLRequest(DDLType.Alter, ObjectType.Column, FormatAlterRequest()));
				}
				else
				{
					requests.Add(new DDLRequest(DDLType.Create, ObjectType.Column, FormatAlterRequest()));
				}
			}
		}
		if (base.RefreshRequests != null && mode != ScriptGenerationMode.Create && mode != ScriptGenerationMode.Upgrade)
		{
			foreach (RefreshType refreshRequest in base.RefreshRequests)
			{
				requests.Add(new DDLRequest(DDLType.Refresh, ObjectType.Column, FormatRefreshRequest(refreshRequest, ScriptGenerationMode.Regular)));
			}
		}
		if (AttributeHierarchy != null && !DDLUtil.SkipObject(AttributeHierarchy, mode))
		{
			AttributeHierarchy.CollectRequests(mode, requests);
		}
		Variations.CollectRequests(mode, requests);
		Annotations.CollectRequests(mode, requests);
		ExtendedMetadatas.CollectRequests(mode, requests);
	}

	protected override void AddOOLBindingProperties(XElement row, Dictionary<string, object> propValues)
	{
		int num = 0;
		if (propValues.TryGetValue("SourceColumn", out var value))
		{
			DDLUtil.AddProperty(row, "SourceColumn", PropertyHelper.ConvertStringToXml((string)value));
			num++;
		}
		if (num != propValues.Count)
		{
			throw new Exception("Not all specified out-of-line properties were used, it means you tried to override a property which can't be overridden.");
		}
	}

	internal override void ComparePath(MetadataObject otherBase)
	{
		Column column = (Column)otherBase;
		if (Parent == null != (column.Parent == null))
		{
			throw new CompareSchemaException(this, column, "One has parent, another one doesn't");
		}
		if (Parent != null)
		{
			if (Parent.ObjectType != column.Parent.ObjectType)
			{
				throw new CompareSchemaException(this, column, "Different parent types: expected {0}, got {1}", Parent.ClassName, column.Parent.ClassName);
			}
			Parent.ComparePath(column.Parent);
		}
		if (((INamedObject)this).Name != ((INamedObject)column).Name)
		{
			throw new CompareSchemaException(this, column, "Different names: expected {0}, got {1}", ((INamedObject)this).Name, ((INamedObject)column).Name);
		}
	}

	public override void Compare(MetadataObject otherBase, CompareSchemaOpts opts)
	{
		Column column = (Column)otherBase;
		if ((!opts.IgnoreSystemIDs || !IsSystemObject) && base.ID != column.ID)
		{
			throw new CompareSchemaException(this, column, "Different object IDs: expected {0}, got {1}", base.ID, column.ID);
		}
		_data.CompareData(column._data, opts, this, column);
		Variations.Compare(column.Variations, opts);
		Annotations.Compare(column.Annotations, opts);
		ExtendedMetadatas.Compare(column.ExtendedMetadatas, opts);
	}

	public override string ToString()
	{
		return $"<Column ID={base.ID} \"{Name}\">";
	}

	public void Rename(string newName)
	{
		if (!Server.DisableValidation && base.Database.HasRequestsPending)
		{
			throw new OopsException("There should be no pending changes before calling Rename. Please call Server.Update to send any pending changes to server before calling Rename");
		}
		Name = newName;
		_data.ExplicitName_ChangedThroughRenameAPI = true;
	}
}
