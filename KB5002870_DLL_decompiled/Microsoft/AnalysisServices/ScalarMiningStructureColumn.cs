using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("B09355EC-A733-4c99-A2B4-B5608929FE75")]
public sealed class ScalarMiningStructureColumn : MiningStructureColumn, ICloneable
{
	private bool isKey;

	private string type;

	private Binding source;

	private string distribution;

	private StringCollection modelingFlags;

	private string content;

	private StringCollection classifiedColumnIDs;

	private string discretizationMethod;

	private int discretizationBucketCount;

	private DataItem nameColumn;

	private DataItemCollection keyColumns;

	private AttributeTranslationCollection translations;

	private bool isColumnTypeSet;

	internal ModelComponent SourceObject
	{
		get
		{
			if (source == null)
			{
				return null;
			}
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent is MiningStructure)
			{
				MiningStructure miningStructure = (MiningStructure)(object)parent;
				Binding binding = miningStructure.Source;
				if (binding is CubeDimensionBinding)
				{
					if (source is CubeAttributeBinding)
					{
						return (ModelComponent)(object)BindingResolver.GetCubeAttribute(miningStructure.SourceCubeDimension, (CubeAttributeBinding)source);
					}
					if (source is MeasureBinding)
					{
						return (ModelComponent)(object)BindingResolver.GetMeasure(miningStructure.SourceCube, (MeasureBinding)source);
					}
				}
			}
			else if (parent is TableMiningStructureColumn)
			{
				TableMiningStructureColumn tableMiningStructureColumn = (TableMiningStructureColumn)(object)parent;
				MeasureGroupBinding sourceMeasureGroup = tableMiningStructureColumn.SourceMeasureGroup;
				if (sourceMeasureGroup != null)
				{
					if (source is CubeAttributeBinding)
					{
						Cube cube = BindingResolver.GetCube(tableMiningStructureColumn.ParentDatabase, tableMiningStructureColumn.SourceMeasureGroup);
						return (ModelComponent)(object)BindingResolver.GetCubeAttribute(cube, (CubeAttributeBinding)source);
					}
					if (source is MeasureBinding)
					{
						MeasureGroup measureGroup = BindingResolver.GetMeasureGroup(tableMiningStructureColumn.ParentDatabase, tableMiningStructureColumn.SourceMeasureGroup);
						if (measureGroup != null)
						{
							return (ModelComponent)(object)measureGroup.Measures.Find(((MeasureBinding)source).MeasureID);
						}
					}
				}
			}
			return null;
		}
	}

	[DefaultValue(false)]
	[LocalizedCategory("PropertyCategory_General")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_IsKey")]
	[RefreshProperties(RefreshProperties.All)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnUsageTypeConverter, Microsoft.AnalysisServices.Design")]
	public bool IsKey
	{
		get
		{
			return isKey;
		}
		set
		{
			isKey = value;
		}
	}

	[LocalizedCategory("PropertyCategory_DataType")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_Type")]
	[RefreshProperties(RefreshProperties.All)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnTypeTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Type
	{
		get
		{
			if (!isColumnTypeSet && keyColumns.Count > 0)
			{
				type = MiningStructureColumnTypes.GetColumnType(keyColumns[0].DataType);
			}
			return type;
		}
		set
		{
			isColumnTypeSet = true;
			type = value;
		}
	}

	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_Source")]
	[MergableProperty(false)]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.BindingTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public Binding Source
	{
		get
		{
			return source;
		}
		set
		{
			source = Binding.ChangeValue(this, source, value);
		}
	}

	[LocalizedCategory("PropertyCategory_General")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_Distribution")]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnDistributionTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Distribution
	{
		get
		{
			return distribution;
		}
		set
		{
			distribution = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.MiningModelColumnModelingFlagsPropertyEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_General")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_ModelingFlags")]
	[ReadOnly(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnModelingFlagsTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem("ModelingFlag")]
	[XmlArray]
	public StringCollection ModelingFlags => modelingFlags;

	[LocalizedCategory("PropertyCategory_DataType")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_Content")]
	[RefreshProperties(RefreshProperties.All)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnContentTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Content
	{
		get
		{
			return content;
		}
		set
		{
			content = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.MiningModelColumnClassifiedColumnsPropertyEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_General")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_ClassifiedColumns")]
	[ReadOnly(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningStructureColumnClassifiesTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem(typeof(string), ElementName = "ClassifiedColumnID")]
	public StringCollection ClassifiedColumns => classifiedColumnIDs;

	[LocalizedCategory("PropertyCategory_DataType")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_DiscretizationMethod")]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnDiscretizationMethodTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string DiscretizationMethod
	{
		get
		{
			return discretizationMethod;
		}
		set
		{
			discretizationMethod = value;
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_DataType")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_DiscretizationBucketCount")]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnDiscretizationBucketsTypeConverter, Microsoft.AnalysisServices.Design")]
	public int DiscretizationBucketCount
	{
		get
		{
			return discretizationBucketCount;
		}
		set
		{
			discretizationBucketCount = value;
		}
	}

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_NameColumn")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem NameColumn
	{
		get
		{
			return nameColumn;
		}
		set
		{
			nameColumn = DataItem.ChangeValue((ModelComponent)(object)this, nameColumn, value);
		}
	}

	[LocalizedCategory("PropertyCategory_General")]
	[LocalizedDescription("PropertyDescription_ScalarMiningStructureColumn_KeyColumns")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.KeyColumnsTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem(typeof(DataItem), ElementName = "KeyColumn")]
	[XmlArray]
	public DataItemCollection KeyColumns => keyColumns;

	[Browsable(false)]
	[XmlArrayItem(typeof(Translation), ElementName = "Translation")]
	public TranslationCollection Translations => (TranslationCollection)(object)translations;

	object ICloneable.Clone()
	{
		return CopyTo(new ScalarMiningStructureColumn());
	}

	private void Initialize()
	{
		modelingFlags = new StringCollection();
		classifiedColumnIDs = new StringCollection();
		keyColumns = new DataItemCollection((ModelComponent)(object)this);
		translations = new AttributeTranslationCollection(this);
	}

	public ScalarMiningStructureColumn()
	{
		Initialize();
	}

	public ScalarMiningStructureColumn(string name)
		: base(name)
	{
		Initialize();
	}

	public ScalarMiningStructureColumn(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public override MiningModelColumn CreateDerivedColumn()
	{
		MiningModelColumn miningModelColumn = base.CreateDerivedColumn();
		miningModelColumn.Usage = (IsKey ? "Key" : "Input");
		return miningModelColumn;
	}

	public ScalarMiningStructureColumn CopyTo(ScalarMiningStructureColumn obj)
	{
		CopyTo((MiningStructureColumn)obj);
		Binding binding = Source;
		obj.IsKey = IsKey;
		obj.Type = Type;
		obj.isColumnTypeSet = isColumnTypeSet;
		obj.Source = binding?.Clone();
		obj.Distribution = Distribution;
		Utils.Copy(ModelingFlags, obj.ModelingFlags);
		obj.Content = Content;
		Utils.Copy(ClassifiedColumns, obj.ClassifiedColumns);
		obj.DiscretizationMethod = DiscretizationMethod;
		obj.DiscretizationBucketCount = DiscretizationBucketCount;
		obj.NameColumn = DataItem.CopyTo(NameColumn, obj.NameColumn);
		KeyColumns.CopyTo(obj.KeyColumns);
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		return obj;
	}

	public override MiningStructureColumn Clone()
	{
		return CopyTo(new ScalarMiningStructureColumn());
	}

	public StringCollection GetAvailableContentType()
	{
		if (IsKey)
		{
			if (base.ParentMiningStructure.HoldoutMaxCases > 0 || base.ParentMiningStructure.HoldoutMaxPercent > 0)
			{
				return Utils.GetCollectionFromArray(MiningStructureColumnContents.KeyHoldoutContents);
			}
			return Utils.GetCollectionFromArray(MiningStructureColumnContents.KeyStandardContents);
		}
		return Utils.GetCollectionFromArray(MiningStructureColumnContents.GetStandardContents(Type));
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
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
		Binding binding = parentMiningStructure.Source;
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		if (source != null)
		{
			if (keyColumns.Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.PropertiesCannotBeSpecifiedInTheSameTime(AllowedBindingsHelper.ScalarMiningStructureColumnSource, AllowedBindingsHelper.ScalarMiningStructureColumnKeyColumns));
			}
			if (nameColumn != null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.PropertiesCannotBeSpecifiedInTheSameTime(AllowedBindingsHelper.ScalarMiningStructureColumnSource, AllowedBindingsHelper.ScalarMiningStructureColumnNameColumn));
			}
			if (binding is DataSourceViewBinding)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_PropertyShouldNotBeDefinedInRelationalMiningStructure(AllowedBindingsHelper.ScalarMiningStructureColumnSource));
			}
			else if (binding is CubeDimensionBinding)
			{
				if (source is CubeAttributeBinding)
				{
					CubeDimensionBinding cubeDimensionBinding = (CubeDimensionBinding)binding;
					CubeAttributeBinding cubeAttributeBinding = (CubeAttributeBinding)source;
					if (Utils.AreIDsEqual(cubeAttributeBinding.CubeID, cubeDimensionBinding.CubeID))
					{
						if (cubeAttributeBinding.AttributeID == null)
						{
							errors.Add((IModelComponent)(object)this, ValidationSR.BindingProperty_UnspecifiedReference(AllowedBindingsHelper.ScalarMiningStructureColumnSource, SR.CubeAttribute));
						}
						else
						{
							Cube cube = BindingResolver.GetCube(parentMiningStructure, binding);
							if (cube != null)
							{
								CubeAttribute cubeAttribute = BindingResolver.GetCubeAttribute(cube, cubeAttributeBinding);
								if (cubeAttribute == null)
								{
									errors.Add((IModelComponent)(object)this, ValidationSR.BindingProperty_UnknownReference(AllowedBindingsHelper.ScalarMiningStructureColumnSource, SR.CubeAttribute, cubeAttributeBinding.AttributeID));
								}
								else
								{
									if (!cubeAttribute.AttributeHierarchyEnabled)
									{
										DimensionAttribute attributeOrNull = cubeAttribute.AttributeOrNull;
										errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_AttributeHierarchyNotEnabled((attributeOrNull != null) ? ((NamedComponent)attributeOrNull).Name : string.Empty));
									}
									if (cubeAttribute.Attribute != null && cubeAttribute.Attribute.DiscretizationMethod != Microsoft.AnalysisServices.DiscretizationMethod.None && Content != "Discretized" && Content != "Discrete" && Content != "Key" && Content != "Key Sequence" && Content != "Key Time")
									{
										errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_IncompatibleContentType(Content));
									}
								}
							}
						}
					}
					else
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_SourceCubeNeedsToBeTheSameAsForTheMiningStructure);
					}
				}
				else if (source is MeasureBinding)
				{
					_ = (CubeDimensionBinding)binding;
					MeasureBinding measureBinding = (MeasureBinding)source;
					if (measureBinding.MeasureID == null)
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.BindingProperty_UnspecifiedReference(AllowedBindingsHelper.ScalarMiningStructureColumnSource, SR.Measure));
					}
					else
					{
						Cube cube2 = BindingResolver.GetCube(parentMiningStructure, binding);
						if (cube2 != null && BindingResolver.GetMeasure(cube2, measureBinding) == null)
						{
							errors.Add((IModelComponent)(object)this, ValidationSR.BindingProperty_UnknownReference(AllowedBindingsHelper.ScalarMiningStructureColumnSource, SR.Measure, measureBinding.MeasureID));
						}
					}
				}
				else if (!(source is CalculatedMeasureBinding))
				{
					string localizedList = Utils.GetLocalizedList(typeof(CubeAttributeBinding), typeof(MeasureBinding), typeof(CalculatedMeasureBinding));
					errors.Add((IModelComponent)(object)this, ValidationSR.BindingProperty_InvalidType(AllowedBindingsHelper.ScalarMiningStructureColumnSource, source.GetType().Name, localizedList));
				}
			}
		}
		else if (binding is CubeDimensionBinding)
		{
			if (keyColumns.Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_PropertyShouldNotBeDefinedInOlapMiningStructure(AllowedBindingsHelper.ScalarMiningStructureColumnKeyColumns));
			}
			if (nameColumn != null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_PropertyShouldNotBeDefinedInOlapMiningStructure(AllowedBindingsHelper.ScalarMiningStructureColumnSource));
			}
		}
		else if (binding is DataSourceViewBinding)
		{
			DataTableCollection tables = parentMiningStructure.SourceSchema?.Tables;
			string dataItemsTableName = null;
			bool allDataItemsAreInTheSameTable = true;
			Utils.ValidateDataItems(errors, (IModelComponent)(object)this, AllowedBindingsHelper.ScalarMiningStructureColumnKeyColumns, keyColumns, tables, out allDataItemsAreInTheSameTable, out dataItemsTableName);
			if (nameColumn != null)
			{
				Binding binding2 = nameColumn.Source;
				if (nameColumn.DataType != OleDbType.WChar)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_DataType_IsUnexpected(AllowedBindingsHelper.DimensionAttributeNameColumn, nameColumn.DataType.ToString(), OleDbType.WChar.ToString()));
				}
				if (binding2 == null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_Source_NotSpecified(AllowedBindingsHelper.ScalarMiningStructureColumnNameColumn));
				}
				else if (binding2 is ColumnBinding)
				{
					_ = ((ColumnBinding)binding2).TableID;
					Utils.ValidateColumnBinding(errors, (IModelComponent)(object)this, (ColumnBinding)binding2, tables, AllowedBindingsHelper.ScalarMiningStructureColumnNameColumn, -1);
				}
				else
				{
					string localizedList2 = Utils.GetLocalizedList(AllowedBindingsHelper.GetAllowedBindingTypes(this, AllowedBindingsHelper.ScalarMiningStructureColumnNameColumn));
					errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_Source_InvalidType(AllowedBindingsHelper.ScalarMiningStructureColumnNameColumn, binding2.GetType().Name, localizedList2));
				}
			}
			else if (keyColumns.Count > 1)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.NameColumnShouldBeDefinedIfMoreThanOneKeyColumnIsDefined);
			}
		}
		if (nameColumn != null && "Key" == Content && Type != "Text")
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructureColumn_Columns_KeyNotTextType);
		}
		if (!isKey && !(content == "Discrete") && !(content == "Discretized"))
		{
			foreach (MiningModel item in (ModelComponentCollection)parentMiningStructure.MiningModels)
			{
				if ((string.Compare(item.Algorithm, "Microsoft_Association_Rules", ignoreCase: true, CultureInfo.InvariantCulture) == 0 || string.Compare(item.Algorithm, "Microsoft_Naive_Bayes", ignoreCase: true, CultureInfo.InvariantCulture) == 0) && item.FindRelatedColumn(this) != null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.MiningStructure_ContentTypeNotSupportedMessage(((NamedComponent)this).Name, Content));
					break;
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
