using System;
using System.Data.OleDb;
using System.Globalization;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingColumnAmo : DataModelingColumn
{
	private string id;

	private bool isSetToUnique;

	public override string Id => id;

	internal new DataModelingTableAmo Table
	{
		get
		{
			return (DataModelingTableAmo)base.Table;
		}
		set
		{
			base.Table = value;
		}
	}

	private DataModelingSandboxAmo SandboxImpl => Table.SandboxImpl;

	internal bool IsSetToUnique
	{
		get
		{
			return isSetToUnique;
		}
		set
		{
			isSetToUnique = value;
		}
	}

	public override string DBColumnName
	{
		get
		{
			Binding source = Attribute.KeyColumns[0].Source;
			ColumnBinding val = (ColumnBinding)(object)((source is ColumnBinding) ? source : null);
			if (val != null)
			{
				return val.ColumnID;
			}
			return null;
		}
	}

	internal DimensionAttribute Attribute
	{
		get
		{
			if (Id == null || Table == null)
			{
				return null;
			}
			if (Table.Dimension.Attributes.Contains(Id))
			{
				return Table.Dimension.Attributes.Find(Id);
			}
			return null;
		}
	}

	public override bool IsAutoDataType => KeyColumn.DataType == OleDbType.Empty;

	public override bool IsRowNumber
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			if (Attribute != null)
			{
				return (int)Attribute.Type == 237;
			}
			return false;
		}
	}

	public override bool IsColumnQueriable => IsAttributeHierarchyQueriable;

	public override bool IsAttributeHierarchyQueriable
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			if (Attribute == null)
			{
				return false;
			}
			if ((int)Attribute.ProcessingState == 1)
			{
				return (int)Attribute.AttributeHierarchyProcessingState == 1;
			}
			return false;
		}
	}

	public override bool IsInErrorState
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected I4, but got Unknown
			if (base.IsCalculated && Attribute != null)
			{
				ProcessingState processingState = Attribute.ProcessingState;
				switch (processingState - 2)
				{
				case 0:
				case 1:
				case 2:
					return true;
				}
			}
			return false;
		}
	}

	internal override string FormatString => Attribute.FormatString;

	private DataItem KeyColumn
	{
		get
		{
			if (Attribute == null)
			{
				return null;
			}
			if (Attribute.KeyColumns.Count > 0)
			{
				return Attribute.KeyColumns[0];
			}
			return null;
		}
	}

	public override bool IsPrimaryKey => this == Table.PrimaryKeyColumn;

	public override string SortByColumnName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if ((int)Attribute.OrderBy == 2 && !string.IsNullOrEmpty(Attribute.OrderByAttributeID))
			{
				DataModelingColumn byID = Table.Columns.GetByID(Attribute.OrderByAttributeID);
				if (byID != null)
				{
					return byID.Name;
				}
			}
			return null;
		}
	}

	public override ProcessingState ProcessingState => Attribute.ProcessingState;

	public override string Description
	{
		get
		{
			return ((NamedComponent)Attribute).Description;
		}
		set
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			((NamedComponent)Attribute).Description = value;
			SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension, (UpdateOptions)0);
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "Description" }));
		}
	}

	public override DefaultAggregateFunction DefaultAggregation
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (Attribute.VisualizationProperties != null)
			{
				return Attribute.VisualizationProperties.DefaultAggregateFunction;
			}
			return (DefaultAggregateFunction)0;
		}
		set
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected O, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			if (Attribute.VisualizationProperties == null)
			{
				Attribute.VisualizationProperties = new DimensionAttributeVisualizationProperties();
			}
			Attribute.VisualizationProperties.DefaultAggregateFunction = value;
			Table.ScheduleUpdate();
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "DefaultAggregation" }));
		}
	}

	protected override bool IsDefaultLabel
	{
		get
		{
			int displayKeyPosition = GetDisplayKeyPosition();
			return displayKeyPosition != -1;
		}
		set
		{
			SetDisplayKeyPosition(value ? 1 : (-1));
		}
	}

	public override bool TableDetails
	{
		get
		{
			if (Attribute.VisualizationProperties != null)
			{
				return Attribute.VisualizationProperties.IsFolderDefault;
			}
			return false;
		}
	}

	public override int? TableDetailPosition
	{
		get
		{
			if (Attribute.VisualizationProperties != null)
			{
				return Attribute.VisualizationProperties.DefaultDetailsPosition;
			}
			return null;
		}
		set
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected O, but got Unknown
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected O, but got Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			if (value.HasValue)
			{
				if (Attribute.VisualizationProperties == null)
				{
					Attribute.VisualizationProperties = new DimensionAttributeVisualizationProperties();
				}
				Attribute.VisualizationProperties.DefaultDetailsPosition = value.Value;
				Table.ScheduleUpdate();
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "TableDetails" }));
			}
			else if (Attribute.VisualizationProperties != null)
			{
				Attribute.VisualizationProperties.DefaultDetailsPosition = -1;
				Table.ScheduleUpdate();
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "TableDetails" }));
			}
		}
	}

	public override int CharacterWidth
	{
		get
		{
			if (Attribute.VisualizationProperties != null)
			{
				return Attribute.VisualizationProperties.Width;
			}
			return -1;
		}
	}

	public override bool IsImageUrl
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			return (int)Attribute.Type == 238;
		}
		set
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected O, but got Unknown
			if (value)
			{
				Attribute.Type = (AttributeType)238;
			}
			else
			{
				Attribute.Type = (AttributeType)180;
				if (RepresentativeImage)
				{
					RepresentativeImage = false;
				}
			}
			Table.ScheduleUpdate();
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "ImageUrl" }));
		}
	}

	public override bool RepresentativeImage
	{
		get
		{
			if (Attribute.VisualizationProperties != null)
			{
				return Attribute.VisualizationProperties.IsDefaultImage;
			}
			return false;
		}
		set
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Expected O, but got Unknown
			if (Attribute.VisualizationProperties == null)
			{
				Attribute.VisualizationProperties = new DimensionAttributeVisualizationProperties();
			}
			if (!value)
			{
				Attribute.VisualizationProperties.IsDefaultImage = value;
			}
			else
			{
				foreach (DataModelingColumnAmo column in Table.Columns)
				{
					if (column.Attribute.VisualizationProperties != null)
					{
						column.Attribute.VisualizationProperties.IsDefaultImage = false;
					}
				}
				Attribute.VisualizationProperties.IsDefaultImage = true;
			}
			Table.ScheduleUpdate();
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "DefaultImage" }));
		}
	}

	public override bool TableIdentifier
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)Attribute.Usage == 1;
		}
		set
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Expected O, but got Unknown
			if (value)
			{
				if (!base.IsUnique)
				{
					throw new StorageException(StorageSR.ColumnNotUnique);
				}
				if (!IsSetToUnique)
				{
					SetUniqueness(IsUnique: true);
				}
				if (string.CompareOrdinal(Table.PrimaryKeyColumn.Id, Table.RowNumberColumn.Id) != 0)
				{
					bool resetUniqueness = !base.Sandbox.Relationships.IsToColumnInAnyRelationship(Table.PrimaryKeyColumn);
					Table.ResetPrimaryKeyFromColumnToRowNumber(Table.PrimaryKeyColumn, resetUniqueness);
				}
				Attribute.GroupingBehavior = (GroupingBehavior)1;
				Table.MarkColumnAsPrimaryKey(this);
			}
			else
			{
				bool resetUniqueness2 = !base.Sandbox.Relationships.IsToColumnInAnyRelationship(this);
				Attribute.GroupingBehavior = (GroupingBehavior)0;
				Table.ResetPrimaryKeyFromColumnToRowNumber(this, resetUniqueness2);
				Table.ScheduleUpdate();
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "TableId" }));
			}
		}
	}

	public DataModelingColumnAmo(DataModelingTableAmo table, string id, bool isCalculated, bool isNewCalculated)
		: base(isCalculated, isNewCalculated)
	{
		Table = table;
		this.id = id;
	}

	internal void SetUniqueness(bool IsUnique)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DimensionAttribute attribute = ((DataModelingColumnAmo)Table.RowNumberColumn).Attribute;
			AttributeRelationship val = attribute.AttributeRelationships[Id];
			if ((int)val.Cardinality != (IsUnique ? 1 : 0))
			{
				Cardinality cardinality = (Cardinality)(IsUnique ? 1 : 0);
				_ = SandboxImpl.Cube;
				val.Cardinality = cardinality;
				StorageUtility.SetNullProcessingFlag(Attribute, IsUnique);
				Table.ScheduleUpdate();
				IsSetToUnique = IsUnique;
			}
		}
		catch (Exception innerException)
		{
			throw new StorageException(StorageSR.FailToSetUniquenessOnColumn(base.Name), innerException);
		}
	}

	protected override bool IsPrivateInMetadata()
	{
		DimensionAttribute attribute = Attribute;
		if (attribute == null)
		{
			return false;
		}
		return !attribute.AttributeHierarchyVisible;
	}

	protected override void SetIsPrivateInMetadata(bool value)
	{
		Attribute.AttributeHierarchyVisible = !value;
		SandboxImpl.Cube.Dimensions[((NamedComponent)Table.Dimension).ID].Attributes[Id].AttributeHierarchyVisible = !value;
		if (Attribute.AttributeHierarchyVisible)
		{
			SandboxImpl.Cube.Dimensions[((NamedComponent)Table.Dimension).ID].Visible = true;
		}
		((MajorObject)Table.Dimension).Update((UpdateOptions)0);
		((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)0);
	}

	internal void RefreshCalculatedColumnDataType()
	{
		if (base.IsCalculated || base.IsCalculatedTableNormalColumn)
		{
			calcColDataType = OleDbType.Empty;
		}
	}

	internal override void Refresh()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		Dimension dimension = Table.Dimension;
		DimensionAttribute keyAttribute = dimension.KeyAttribute;
		if (Attribute == keyAttribute)
		{
			IsSetToUnique = true;
		}
		else if (keyAttribute != null && keyAttribute.AttributeRelationships.Contains(Id))
		{
			AttributeRelationship val = keyAttribute.AttributeRelationships[Id];
			IsSetToUnique = (int)val.Cardinality == 1;
		}
		else
		{
			IsSetToUnique = false;
		}
	}

	protected override FormatInformation LoadFormatInformation()
	{
		FormatInformation.TryLoadFromAnnotations(((ModelComponent)Attribute).Annotations, out var result);
		return result;
	}

	protected override string GetName()
	{
		DimensionAttribute attribute = Attribute;
		if (attribute != null)
		{
			return ((NamedComponent)attribute).Name;
		}
		return null;
	}

	protected override void SetNameInMetadataWithFixup(string newName)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		SandboxImpl.RenameServerObjectColumn(Attribute, newName);
		base.Sandbox.RequireSandboxRefresh(measuresRefreshRequired: true);
		foreach (DataModelingMeasure measure in base.Sandbox.Measures)
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", measure.Table, "Measures", measure.Name, "Formula" }));
		}
	}

	protected override void SetNameInMetadataNoFixup(string newName)
	{
		((NamedComponent)Attribute).Name = newName;
		DimensionAttribute keyAttribute = Table.Dimension.KeyAttribute;
		if (keyAttribute != null)
		{
			AttributeRelationshipCollection attributeRelationships = keyAttribute.AttributeRelationships;
			if (attributeRelationships.Contains(((NamedComponent)Attribute).ID))
			{
				attributeRelationships[((NamedComponent)Attribute).ID].Name = attributeRelationships.GetNewName(newName);
			}
		}
		SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension, (UpdateOptions)1);
		if (Table.IsCalculated)
		{
			SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube, (UpdateOptions)1);
		}
		else
		{
			SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube);
		}
	}

	protected override OleDbType GetDataType()
	{
		DataItem keyColumn = KeyColumn;
		if (keyColumn == null)
		{
			return OleDbType.IUnknown;
		}
		return KeyColumn.DataType;
	}

	protected override void SetDataTypeInMetadata(OleDbType value)
	{
		KeyColumn.DataType = value;
	}

	internal static void ApplyFormattingToAttribute(DimensionAttribute attr, FormatInformation formatInformation)
	{
		if (formatInformation != null)
		{
			attr.FormatString = formatInformation.FormatStringForCaptions;
		}
		if (((ModelComponent)attr).Annotations.Contains("Format"))
		{
			((ModelComponent)attr).Annotations.Remove("Format");
		}
		FormatInformation.WriteToAnnotation(((ModelComponent)attr).Annotations, formatInformation);
	}

	protected override void ApplyFormattingToMetadataObject(FormatInformation formatInformation, bool scheduleUpdate)
	{
		ApplyFormattingToAttribute(Attribute, formatInformation);
		if (scheduleUpdate)
		{
			SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension);
		}
	}

	public override void SetOrderByColumn(DataModelingColumn sourceColumn)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		try
		{
			if (sourceColumn != null)
			{
				SetOrderByColumnInternal(sourceColumn);
			}
			else
			{
				ClearSortOrderByColumn();
			}
			SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension, (UpdateOptions)1);
			SandboxImpl.UpdateServerObject((MajorObject)(object)SandboxImpl.Cube, (UpdateOptions)1);
			base.Sandbox.RequireProcessRecalc();
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", Table.Name, "Columns", base.Name, "SortOrder" }));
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

	protected override bool IsSortByColumnOf(DataModelingColumn targetColumn)
	{
		if (targetColumn != Table.RowNumberColumn && ((DataModelingColumnAmo)targetColumn).Attribute != null)
		{
			return string.Equals(((DataModelingColumnAmo)targetColumn).Attribute.OrderByAttributeID, ((NamedComponent)Attribute).ID, StringComparison.Ordinal);
		}
		return false;
	}

	internal override void ClearSortOrderByColumn()
	{
		Attribute.OrderBy = (OrderBy)0;
		Attribute.OrderByAttributeID = null;
	}

	private void SetOrderByColumnInternal(DataModelingColumn sourceColumn)
	{
		if (base.Sandbox.IsSortByAllowed(this, sourceColumn))
		{
			if (Attribute.OrderByAttributeID != null)
			{
				ClearSortOrderByColumn();
			}
			Attribute.OrderBy = (OrderBy)2;
			Attribute.OrderByAttributeID = ((NamedComponent)((DataModelingColumnAmo)sourceColumn).Attribute).ID;
			return;
		}
		throw new StorageException(StorageSR.SortNonUniqueByUnique(base.Name, sourceColumn.Name));
	}

	public string DetectAttributeRelationship(out string sourceTableName, out string sourceColumnName)
	{
		sourceTableName = null;
		sourceColumnName = null;
		string orderByAttributeID = Attribute.OrderByAttributeID;
		if (string.IsNullOrEmpty(orderByAttributeID))
		{
			return null;
		}
		AttributeRelationshipCollection attributeRelationships = Attribute.AttributeRelationships;
		if (attributeRelationships != null && ((ModelComponentCollection)attributeRelationships).Count > 0 && attributeRelationships[0].AttributeID == orderByAttributeID)
		{
			sourceTableName = ((NamedComponent)attributeRelationships[0].ParentDimension).Name;
			DataModelingTable dataModelingTable = base.Sandbox.Tables[sourceTableName];
			DataModelingColumn dataModelingColumn = dataModelingTable.Columns[((NamedComponent)attributeRelationships[0].Attribute).Name];
			if (dataModelingColumn != null)
			{
				sourceColumnName = dataModelingColumn.Name;
				return dataModelingColumn.Id;
			}
			return null;
		}
		return null;
	}

	public override void SetOrderByColumn(DataModelingColumn sourceColumn, SandboxUpdateOptions updateOptions)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		if (sourceColumn != null)
		{
			Attribute.OrderBy = (OrderBy)2;
			string iD = ((NamedComponent)((DataModelingColumnAmo)sourceColumn).Attribute).ID;
			((DataModelingColumnAmo)sourceColumn.Table.RowNumberColumn).Attribute.AttributeRelationships.Remove(iD);
			((ModelComponentCollection)Attribute.AttributeRelationships).Clear();
			AttributeRelationship val = new AttributeRelationship(iD);
			val.Name = string.Format(CultureInfo.InvariantCulture, "[{0}]", iD);
			val.Visible = false;
			Attribute.AttributeRelationships.Add(val);
			Attribute.OrderByAttributeID = iD;
		}
		else
		{
			string sourceTableName = null;
			string sourceColumnName = null;
			string value = DetectAttributeRelationship(out sourceTableName, out sourceColumnName);
			if (!string.IsNullOrEmpty(value))
			{
				DataModelingTable dataModelingTable = base.Sandbox.Tables[sourceTableName];
				DataModelingColumn dataModelingColumn = dataModelingTable.Columns[sourceColumnName];
				string iD2 = ((NamedComponent)((DataModelingColumnAmo)dataModelingColumn).Attribute).ID;
				AttributeRelationship val2 = new AttributeRelationship(iD2);
				val2.Name = string.Format(CultureInfo.InvariantCulture, "[{0}]", iD2);
				val2.Visible = false;
				((DataModelingColumnAmo)dataModelingColumn.Table.RowNumberColumn).Attribute.AttributeRelationships.Add(val2);
			}
			string orderByAttributeID = Attribute.OrderByAttributeID;
			if (!string.IsNullOrEmpty(orderByAttributeID))
			{
				Attribute.AttributeRelationships.Remove(orderByAttributeID, true);
			}
			Attribute.OrderBy = (OrderBy)0;
			Attribute.OrderByAttributeID = null;
		}
		if (updateOptions == SandboxUpdateOptions.Default)
		{
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				((MajorObject)Table.Dimension).Update((UpdateOptions)1);
				((MajorObject)SandboxImpl.Cube).Update((UpdateOptions)1);
			});
		}
	}

	public static bool IsAttributeCalculated(DimensionAttribute attr)
	{
		if (attr != null && attr.KeyColumns.Count == 1)
		{
			return attr.KeyColumns[0].Source is ExpressionBinding;
		}
		return false;
	}

	protected override string GetExpression()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!base.IsCalculated)
		{
			return null;
		}
		return ((ExpressionBinding)Attribute.KeyColumns[0].Source).Expression;
	}

	protected override void SetExpressionInMetadata(string value)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		string text = ((value == null) ? string.Empty : value);
		DataItem val = new DataItem((Binding)new ExpressionBinding(text), (KeyColumn != null) ? KeyColumn.DataType : OleDbType.Empty);
		if (Attribute.KeyColumns.Count > 0)
		{
			val.NullProcessing = Attribute.KeyColumns[0].NullProcessing;
		}
		Attribute.NameColumn = new DataItem((Binding)new ExpressionBinding(text));
		Attribute.KeyColumns.Clear();
		Attribute.KeyColumns.Add(val);
		Attribute.OrderBy = (OrderBy)0;
		SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension, (UpdateOptions)1);
	}

	private int GetDisplayKeyPosition()
	{
		DimensionAttribute attribute = Attribute;
		if (attribute.VisualizationProperties != null)
		{
			return attribute.VisualizationProperties.DisplayKeyPosition;
		}
		return -1;
	}

	private void SetDisplayKeyPosition(int value)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		DimensionAttribute attribute = Attribute;
		if (attribute.VisualizationProperties == null)
		{
			attribute.VisualizationProperties = new DimensionAttributeVisualizationProperties();
		}
		attribute.VisualizationProperties.DisplayKeyPosition = value;
		Table.ScheduleUpdate();
	}

	protected override GroupingBehavior GetGroupingBehavior()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Attribute.GroupingBehavior;
	}

	protected override void SetGroupingBehavior(GroupingBehavior value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Attribute.GroupingBehavior = value;
		Table.ScheduleUpdate();
	}

	protected override void GetDataCategory(out AttributeType category, out string customCategory)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected I4, but got Unknown
		DimensionAttribute attribute = Attribute;
		category = (AttributeType)(int)attribute.Type;
		customCategory = attribute.ExtendedType;
	}

	protected override void SetDataCategoryInMetadata(AttributeType category, string extendedType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DimensionAttribute attribute = Attribute;
		attribute.Type = category;
		attribute.ExtendedType = extendedType;
		SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension, (UpdateOptions)1);
	}

	protected override DataModelingTranslationCollection LoadTranslations()
	{
		return new DataModelingTranslationCollection(base.Sandbox, this, (TranslationCollection)(object)Attribute.Translations);
	}

	internal override string GetAnnotation(string name)
	{
		DimensionAttribute attribute = Attribute;
		if (attribute != null)
		{
			return ((ModelComponent)attribute).Annotations.GetText(name);
		}
		return null;
	}

	internal override void SetAnnotation(string name, string value)
	{
		DimensionAttribute attribute = Attribute;
		((ModelComponent)attribute).Annotations.SetText(name, value, true);
		SandboxImpl.UpdateServerObject((MajorObject)(object)Table.Dimension, (UpdateOptions)1);
	}

	internal override void RemoveAnnotation(string name)
	{
		((ModelComponent)Attribute).Annotations.Remove(name);
	}
}
