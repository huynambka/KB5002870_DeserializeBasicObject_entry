using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("99043B0B-15AC-4d2c-9786-E5622A4354D0")]
public sealed class TableMiningStructureColumn : MiningStructureColumn, ICloneable
{
	private DataItemCollection foreignKeyColumns;

	private MeasureGroupBinding sourceMeasureGroup;

	private MiningStructureColumnCollection columns;

	private TranslationCollection translations;

	internal DataSourceView DataSourceViewOrNull => base.ParentMiningStructure?.DataSourceView;

	[LocalizedDescription("PropertyDescription_TableMiningStructureColumn_ForeignKeyColumns")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.KeyColumnsTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem("ForeignKeyColumn")]
	[XmlArray]
	public DataItemCollection ForeignKeyColumns => foreignKeyColumns;

	[LocalizedDescription("PropertyDescription_TableMiningStructureColumn_SourceMeasureGroup")]
	[MergableProperty(false)]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.BindingTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public MeasureGroupBinding SourceMeasureGroup
	{
		get
		{
			return sourceMeasureGroup;
		}
		set
		{
			sourceMeasureGroup = (MeasureGroupBinding)Binding.ChangeValue(this, sourceMeasureGroup, value);
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public string FilterComponent
	{
		get
		{
			return ((ModelComponent)this).Annotations.GetText("MDXFilterComponent");
		}
		set
		{
			((ModelComponent)this).Annotations.SetText("MDXFilterComponent", value);
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Column")]
	[XmlArray]
	public MiningStructureColumnCollection Columns => columns;

	[Browsable(false)]
	[XmlArrayItem(typeof(Translation), ElementName = "Translation")]
	public TranslationCollection Translations => translations;

	object ICloneable.Clone()
	{
		return CopyTo(new TableMiningStructureColumn());
	}

	private void Initialize()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		foreignKeyColumns = new DataItemCollection((ModelComponent)(object)this);
		columns = new MiningStructureColumnCollection(this);
		translations = new TranslationCollection((ModelComponent)(object)this);
	}

	public TableMiningStructureColumn()
	{
		Initialize();
	}

	public TableMiningStructureColumn(string name)
		: base(name)
	{
		Initialize();
	}

	public TableMiningStructureColumn(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public override MiningModelColumn CreateDerivedColumn()
	{
		MiningModelColumn miningModelColumn = base.CreateDerivedColumn();
		for (int i = 0; i < ((ModelComponentCollection)Columns).Count; i++)
		{
			miningModelColumn.Columns.Add(Columns[i].CreateDerivedColumn());
		}
		return miningModelColumn;
	}

	public MiningModelColumn CreateDerivedColumn(bool includeNestedColumns)
	{
		if (includeNestedColumns)
		{
			return CreateDerivedColumn();
		}
		return base.CreateDerivedColumn();
	}

	public TableMiningStructureColumn CopyTo(TableMiningStructureColumn obj)
	{
		CopyTo((MiningStructureColumn)obj);
		MeasureGroupBinding measureGroupBinding = SourceMeasureGroup;
		ForeignKeyColumns.CopyTo(obj.ForeignKeyColumns);
		obj.SourceMeasureGroup = (MeasureGroupBinding)(measureGroupBinding?.Clone());
		obj.FilterComponent = FilterComponent;
		((ModelComponentCollection)Columns).CopyTo((ModelComponentCollection)(object)obj.Columns);
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		return obj;
	}

	public override MiningStructureColumn Clone()
	{
		return CopyTo(new TableMiningStructureColumn());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		MiningStructure parentMiningStructure = base.ParentMiningStructure;
		if (parentMiningStructure == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ParentOfParticularTypeIsMissing(SR.MiningStructure));
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		bool flag;
		DataTableCollection dataTableCollection;
		bool flag2;
		string foreignKeyColumnsTable;
		if (sourceMeasureGroup != null)
		{
			flag = false;
			dataTableCollection = null;
			flag2 = true;
			foreignKeyColumnsTable = null;
			sourceMeasureGroup.Validate((ModelComponent)(object)this, AllowedBindingsHelper.TableMiningStructureColumnSourceMeasureGroup, base.ParentDatabase, errors, serverEdition);
			if (foreignKeyColumns.Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.PropertiesCannotBeSpecifiedInTheSameTime(AllowedBindingsHelper.TableMiningStructureColumnSourceMeasureGroup, "ForeignKeyColumns"));
			}
		}
		else
		{
			if (parentMiningStructure.Source is DataSourceViewBinding)
			{
				DataSet sourceSchema = parentMiningStructure.SourceSchema;
				flag = true;
				dataTableCollection = sourceSchema?.Tables;
			}
			else
			{
				flag = false;
				dataTableCollection = null;
			}
			flag2 = ValidateForeignKeyColumns(errors, parentMiningStructure, dataTableCollection, out foreignKeyColumnsTable);
		}
		ArrayList arrayList = new ArrayList(1);
		ArrayList arrayList2 = new ArrayList(((ModelComponentCollection)columns).Count);
		bool flag3 = true;
		foreach (MiningStructureColumn item in (ModelComponentCollection)columns)
		{
			if (item is ScalarMiningStructureColumn)
			{
				bool flag4 = ((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
				if (((ScalarMiningStructureColumn)item).IsKey)
				{
					arrayList.Add(item);
					if (!flag4)
					{
						flag3 = false;
					}
				}
				else if (flag4)
				{
					arrayList2.Add(item);
				}
			}
			else
			{
				errors.Add((IModelComponent)(object)item, ValidationSR.MiningStructureColumn_UnexpectedType(((object)item).GetType().Name, typeof(ScalarMiningStructureColumn).Name));
			}
		}
		if (arrayList.Count == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumns_KeyColumnNotDefined);
		}
		else if (arrayList.Count > 1)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumns_MultipleKeyColumnsDefined(Utils.GetLocalizedList(arrayList)));
		}
		else if (flag && flag3 && dataTableCollection != null)
		{
			if (arrayList2.Count > 0)
			{
				Utils.CheckThePathsBetweenTheKeyAndTheOtherColumns(errors, (ScalarMiningStructureColumn)arrayList[0], arrayList2, DataSourceViewOrNull);
			}
			if (flag2 && foreignKeyColumnsTable != null)
			{
				string tableID = Utils.GetTableID(((ScalarMiningStructureColumn)arrayList[0]).KeyColumns);
				if (tableID != null)
				{
					switch (Utils.CheckIfPathExists(dataTableCollection, tableID, foreignKeyColumnsTable))
					{
					case PathSearchResult.None:
						errors.Add((IModelComponent)(object)this, ValidationSR.TableMiningStructureColumn_ForeignKeyColumns_NoPathFromTheNestedKey(foreignKeyColumnsTable, tableID));
						break;
					case PathSearchResult.Multiple:
						errors.Add((IModelComponent)(object)this, ValidationSR.TableMiningStructureColumn_ForeignKeyColumns_MultiPathsFromTheNestedKey(foreignKeyColumnsTable, tableID));
						break;
					}
				}
			}
		}
		return count == errors.Count;
	}

	private bool ValidateForeignKeyColumns(ValidationErrorCollection errors, MiningStructure parentStructure, DataTableCollection tables, out string foreignKeyColumnsTable)
	{
		foreignKeyColumnsTable = null;
		if (foreignKeyColumns.Count > 0)
		{
			return true;
		}
		int count = errors.Count;
		Utils.ValidateDataItems(errors, (IModelComponent)(object)this, "ForeignKeyColumns", foreignKeyColumns, tables, out var _, out foreignKeyColumnsTable);
		ScalarMiningStructureColumn primaryKeyColumn = parentStructure.PrimaryKeyColumn;
		if (primaryKeyColumn != null)
		{
			DataItemCollection keyColumns = primaryKeyColumn.KeyColumns;
			if (keyColumns.Count > 0)
			{
				if (keyColumns.Count != foreignKeyColumns.Count)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_ForeignKeyColumns_Count(((NamedComponent)primaryKeyColumn).Name, foreignKeyColumns.Count, keyColumns.Count));
				}
				else
				{
					int i = 0;
					for (int count2 = foreignKeyColumns.Count; i < count2; i++)
					{
						DataItem dataItem = foreignKeyColumns[i];
						DataItem dataItem2 = keyColumns[i];
						if (dataItem.DataType != dataItem2.DataType)
						{
							errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_ForeignKeyColumns_DataType(((NamedComponent)primaryKeyColumn).Name, i, dataItem.DataType.ToString(), dataItem2.DataType.ToString()));
						}
					}
				}
			}
		}
		return count == errors.Count;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
