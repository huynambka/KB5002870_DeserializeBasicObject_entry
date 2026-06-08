using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.OleDb;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.DimensionAttributeDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Guid("DFCB3BDD-51BE-416d-9E6C-3655EBB2845D")]
public sealed class DimensionAttribute : NamedComponent, ICloneable
{
	private AttributeType type = AttributeType.Regular;

	private AttributeUsage usage;

	private Binding source;

	private long estimatedCount;

	private DataItemCollection keyColumns;

	private DataItem nameColumn;

	private DataItem valueColumn;

	private AttributeTranslationCollection translations;

	private AttributeRelationshipCollection attributeRelationships;

	private DiscretizationMethod discretizationMethod;

	private int discretizationBucketCount;

	private RootIfValue rootMemberIf;

	private OrderBy orderBy = OrderBy.Name;

	private string defaultMember;

	private string orderByAttributeID;

	private DataItem skippedLevelsColumn;

	private string namingTemplate;

	private TranslationCollection namingTemplateTranslations;

	private MembersWithData membersWithData = MembersWithData.NonLeafDataVisible;

	private string membersWithDataCaption;

	private DataItem customRollupColumn;

	private DataItem customRollupPropertiesColumn;

	private DataItem unaryOperatorColumn;

	private bool attributeHierarchyOrdered = true;

	private bool memberNamesUnique;

	private bool isAggregatable = true;

	private bool attributeHierarchyEnabled = true;

	private OptimizationType attributeHierarchyOptimizedState;

	private DataEncodingHint dataEncodingHint;

	private VertipaqCompressionHint vertipaqCompressionHint;

	private TokenizationBehavior tokenizationBehavior;

	private int userEditFlag;

	private bool hasLineage;

	private string derivedFromTableId;

	private string derivedFromColumnId;

	private bool attributeHierarchyVisible = true;

	private string attributeHierarchyDisplayFolder;

	private bool keyUniquenessGuarantee;

	private GroupingBehavior groupingBehavior;

	private InstanceSelection instanceSelection;

	private ProcessingState processingState;

	private ProcessingState attributeHierarchyProcessingState;

	private string formatString;

	private DimensionAttributeVisualizationProperties visualizationProperties;

	private string extendedType;

	[DefaultValue(AttributeType.Regular)]
	[Editor("Microsoft.AnalysisServices.Design.AttributeTypePropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_Type")]
	public AttributeType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[DefaultValue(AttributeUsage.Regular)]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_Usage")]
	[TypeConverter("Microsoft.AnalysisServices.Design.TypeConverterForAttributeUsage, Microsoft.AnalysisServices.Design")]
	public AttributeUsage Usage
	{
		get
		{
			return usage;
		}
		set
		{
			if (value == AttributeUsage.Key)
			{
				Dimension parentOrNull = ParentOrNull;
				if (parentOrNull != null)
				{
					foreach (DimensionAttribute item in (ModelComponentCollection)parentOrNull.Attributes)
					{
						if (item != this && item.Usage == AttributeUsage.Key)
						{
							item.Usage = AttributeUsage.Regular;
						}
					}
				}
			}
			usage = value;
		}
	}

	[Browsable(false)]
	[LocalizedCategory("PropertyCategory_Advanced")]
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

	[DefaultValue(0L)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_EstimatedCount")]
	public long EstimatedCount
	{
		get
		{
			return estimatedCount;
		}
		set
		{
			estimatedCount = value;
		}
	}

	[Browsable(true)]
	[Editor("Microsoft.AnalysisServices.Design.KeyColumnsPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_SourceRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_KeyColumns")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.KeyColumnsTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem("KeyColumn", typeof(DataItem))]
	[XmlArray]
	public DataItemCollection KeyColumns => keyColumns;

	[Browsable(true)]
	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_SourceRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_NameColumn")]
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

	[Browsable(false)]
	[XmlArrayItem("Translation", typeof(AttributeTranslation))]
	[XmlArray]
	public AttributeTranslationCollection Translations => translations;

	[Browsable(false)]
	[XmlArray]
	public AttributeRelationshipCollection AttributeRelationships => attributeRelationships;

	[DefaultValue(DiscretizationMethod.None)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_DiscretizationMethod")]
	public DiscretizationMethod DiscretizationMethod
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
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_DiscretizationBucketCount")]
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

	[DefaultValue(RootIfValue.ParentIsBlankSelfOrMissing)]
	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_RootMemberIf")]
	public RootIfValue RootMemberIf
	{
		get
		{
			return rootMemberIf;
		}
		set
		{
			rootMemberIf = value;
		}
	}

	[DefaultValue(OrderBy.Name)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_OrderBy")]
	public OrderBy OrderBy
	{
		get
		{
			return orderBy;
		}
		set
		{
			orderBy = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.DefaultMemberTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_DefaultMember")]
	[MergableProperty(false)]
	[XmlElement(IsNullable = false)]
	public string DefaultMember
	{
		get
		{
			return defaultMember;
		}
		set
		{
			defaultMember = value;
		}
	}

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string OrderByAttributeID
	{
		get
		{
			return orderByAttributeID;
		}
		set
		{
			orderByAttributeID = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_SkippedLevelsColumn")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem SkippedLevelsColumn
	{
		get
		{
			return skippedLevelsColumn;
		}
		set
		{
			skippedLevelsColumn = DataItem.ChangeValue((ModelComponent)(object)this, skippedLevelsColumn, value);
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.LevelNamingTemplateUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_NamingTemplate")]
	[XmlElement(IsNullable = false)]
	public string NamingTemplate
	{
		get
		{
			return namingTemplate;
		}
		set
		{
			namingTemplate = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[XmlArrayItem("NamingTemplateTranslation", typeof(Translation))]
	[XmlArray]
	public TranslationCollection NamingTemplateTranslations => namingTemplateTranslations;

	[DefaultValue(MembersWithData.NonLeafDataVisible)]
	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_MembersWithData")]
	public MembersWithData MembersWithData
	{
		get
		{
			return membersWithData;
		}
		set
		{
			membersWithData = value;
		}
	}

	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_MembersWithDataCaption")]
	[XmlElement(IsNullable = false)]
	public string MembersWithDataCaption
	{
		get
		{
			return membersWithDataCaption;
		}
		set
		{
			membersWithDataCaption = Utils.Trim(value);
		}
	}

	[Browsable(true)]
	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_SourceRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_CustomRollupColumn")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem CustomRollupColumn
	{
		get
		{
			return customRollupColumn;
		}
		set
		{
			customRollupColumn = DataItem.ChangeValue((ModelComponent)(object)this, customRollupColumn, value);
		}
	}

	[Browsable(true)]
	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_SourceRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_CustomRollupPropertiesColumn")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem CustomRollupPropertiesColumn
	{
		get
		{
			return customRollupPropertiesColumn;
		}
		set
		{
			customRollupPropertiesColumn = DataItem.ChangeValue((ModelComponent)(object)this, customRollupPropertiesColumn, value);
		}
	}

	[Browsable(true)]
	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_UnaryOperatorColumn")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem UnaryOperatorColumn
	{
		get
		{
			return unaryOperatorColumn;
		}
		set
		{
			unaryOperatorColumn = DataItem.ChangeValue((ModelComponent)(object)this, unaryOperatorColumn, value);
		}
	}

	[Browsable(true)]
	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_SourceRelated")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_ValueColumn")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem ValueColumn
	{
		get
		{
			return valueColumn;
		}
		set
		{
			valueColumn = DataItem.ChangeValue((ModelComponent)(object)this, valueColumn, value);
		}
	}

	[DefaultValue(true)]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_AttributeHierarchyOrdered")]
	public bool AttributeHierarchyOrdered
	{
		get
		{
			return attributeHierarchyOrdered;
		}
		set
		{
			attributeHierarchyOrdered = value;
		}
	}

	[DefaultValue(false)]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_MemberNamesUnique")]
	public bool MemberNamesUnique
	{
		get
		{
			return memberNamesUnique;
		}
		set
		{
			memberNamesUnique = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_IsAggregatable")]
	public bool IsAggregatable
	{
		get
		{
			return isAggregatable;
		}
		set
		{
			isAggregatable = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_AttributeHierarchyEnabled")]
	public bool AttributeHierarchyEnabled
	{
		get
		{
			return attributeHierarchyEnabled;
		}
		set
		{
			attributeHierarchyEnabled = value;
		}
	}

	[DefaultValue(OptimizationType.FullyOptimized)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_AttributeHierarchyOptimizedState")]
	public OptimizationType AttributeHierarchyOptimizedState
	{
		get
		{
			return attributeHierarchyOptimizedState;
		}
		set
		{
			attributeHierarchyOptimizedState = value;
		}
	}

	[DefaultValue(ColumnUsage.UnrestrictedUsage)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	[XmlIgnoreOnRead]
	private ColumnUsage ColumnUsage
	{
		get
		{
			return ColumnUsage.UnrestrictedUsage;
		}
		set
		{
		}
	}

	[DefaultValue(DataEncodingHint.AutomaticEncoding)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public DataEncodingHint DataEncodingHint
	{
		get
		{
			return dataEncodingHint;
		}
		set
		{
			dataEncodingHint = value;
		}
	}

	[DefaultValue(VertipaqCompressionHint.VertipaqAutomatic)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public VertipaqCompressionHint VertipaqCompressionHint
	{
		get
		{
			return vertipaqCompressionHint;
		}
		set
		{
			vertipaqCompressionHint = value;
		}
	}

	[DefaultValue(TokenizationBehavior.TokenizationNone)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public TokenizationBehavior TokenizationBehavior
	{
		get
		{
			return tokenizationBehavior;
		}
		set
		{
			tokenizationBehavior = value;
		}
	}

	[DefaultValue(0)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_UserEditFlag")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public int UserEditFlag
	{
		get
		{
			return userEditFlag;
		}
		set
		{
			userEditFlag = value;
		}
	}

	[DefaultValue(false)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_HasLineage")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public bool HasLineage
	{
		get
		{
			return hasLineage;
		}
		set
		{
			hasLineage = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_DerivedFromTableId")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500", IsNullable = false)]
	public string DerivedFromTableId
	{
		get
		{
			return derivedFromTableId;
		}
		set
		{
			derivedFromTableId = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_DerivedFromColumnId")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500", IsNullable = false)]
	public string DerivedFromColumnId
	{
		get
		{
			return derivedFromColumnId;
		}
		set
		{
			derivedFromColumnId = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_AttributeHierarchyVisible")]
	public bool AttributeHierarchyVisible
	{
		get
		{
			return attributeHierarchyVisible;
		}
		set
		{
			attributeHierarchyVisible = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_AttributeHierarchyDisplayFolder")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DisplayFolderConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string AttributeHierarchyDisplayFolder
	{
		get
		{
			return attributeHierarchyDisplayFolder;
		}
		set
		{
			attributeHierarchyDisplayFolder = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	public bool KeyUniquenessGuarantee
	{
		get
		{
			return keyUniquenessGuarantee;
		}
		set
		{
			keyUniquenessGuarantee = value;
		}
	}

	[DefaultValue(GroupingBehavior.EncourageGrouping)]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_GroupingBehavior")]
	public GroupingBehavior GroupingBehavior
	{
		get
		{
			return groupingBehavior;
		}
		set
		{
			groupingBehavior = value;
		}
	}

	[DefaultValue(InstanceSelection.None)]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_InstanceSelection")]
	public InstanceSelection InstanceSelection
	{
		get
		{
			return instanceSelection;
		}
		set
		{
			instanceSelection = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_ProcessingState")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200")]
	public ProcessingState ProcessingState
	{
		get
		{
			return processingState;
		}
		set
		{
			processingState = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_AttributeHierarchyProcessingState")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public ProcessingState AttributeHierarchyProcessingState
	{
		get
		{
			return attributeHierarchyProcessingState;
		}
		set
		{
			attributeHierarchyProcessingState = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_FormatString")]
	[TypeConverter("Microsoft.AnalysisServices.Design.FormatStringConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	public string FormatString
	{
		get
		{
			return formatString;
		}
		set
		{
			formatString = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public DimensionAttributeVisualizationProperties VisualizationProperties
	{
		get
		{
			return visualizationProperties;
		}
		set
		{
			visualizationProperties = value;
		}
	}

	[Browsable(true)]
	[LocalizedDescription("PropertyDescription_DimensionAttribute_ExtendedType")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2012/engine/400")]
	public string ExtendedType
	{
		get
		{
			return extendedType;
		}
		set
		{
			extendedType = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public DimensionAttribute OrderByAttribute
	{
		get
		{
			if (orderByAttributeID != null)
			{
				return OrderByAttributeOrException;
			}
			return null;
		}
	}

	internal DimensionAttribute OrderByAttributeOrException => ParentOrException.Attributes[orderByAttributeID];

	internal DimensionAttribute OrderByAttributeOrNull => ParentOrNull?.Attributes.Find(orderByAttributeID);

	private bool AllKeyColumnsAreNumeric
	{
		get
		{
			foreach (DataItem item in (IEnumerable)KeyColumns)
			{
				if (!DataItem.IsNumericType(item.DataType))
				{
					return false;
				}
			}
			return true;
		}
	}

	internal Dimension ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			return (Dimension)(object)parent;
		}
	}

	internal Dimension ParentOrNull => (Dimension)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Dimension Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentDatabaseOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Database)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase => ParentDatabaseOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentServerOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			parent = parent.Parent;
			if (parent == null)
			{
				return null;
			}
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	private void Initialize()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		attributeRelationships = new AttributeRelationshipCollection(this);
		keyColumns = new DataItemCollection((ModelComponent)(object)this);
		translations = new AttributeTranslationCollection(this);
		namingTemplateTranslations = new TranslationCollection((ModelComponent)(object)this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new DimensionAttribute());
	}

	public DimensionAttribute()
	{
		Initialize();
	}

	public DimensionAttribute(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
		Initialize();
	}

	public DimensionAttribute(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public DimensionAttribute CopyTo(DimensionAttribute obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		Binding binding = Source;
		obj.Type = Type;
		obj.Usage = Usage;
		obj.Source = binding?.Clone();
		obj.EstimatedCount = EstimatedCount;
		KeyColumns.CopyTo(obj.KeyColumns);
		obj.NameColumn = DataItem.CopyTo(NameColumn, obj.NameColumn);
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		((ModelComponentCollection)AttributeRelationships).CopyTo((ModelComponentCollection)(object)obj.AttributeRelationships);
		obj.DiscretizationMethod = DiscretizationMethod;
		obj.DiscretizationBucketCount = DiscretizationBucketCount;
		obj.RootMemberIf = RootMemberIf;
		obj.OrderBy = OrderBy;
		obj.DefaultMember = DefaultMember;
		obj.OrderByAttributeID = OrderByAttributeID;
		obj.SkippedLevelsColumn = DataItem.CopyTo(SkippedLevelsColumn, obj.SkippedLevelsColumn);
		obj.NamingTemplate = NamingTemplate;
		((ModelComponentCollection)NamingTemplateTranslations).CopyTo((ModelComponentCollection)(object)obj.NamingTemplateTranslations);
		obj.MembersWithData = MembersWithData;
		obj.MembersWithDataCaption = MembersWithDataCaption;
		obj.CustomRollupColumn = DataItem.CopyTo(CustomRollupColumn, obj.CustomRollupColumn);
		obj.CustomRollupPropertiesColumn = DataItem.CopyTo(CustomRollupPropertiesColumn, obj.CustomRollupPropertiesColumn);
		obj.UnaryOperatorColumn = DataItem.CopyTo(UnaryOperatorColumn, obj.UnaryOperatorColumn);
		obj.ValueColumn = DataItem.CopyTo(ValueColumn, obj.ValueColumn);
		obj.AttributeHierarchyOrdered = AttributeHierarchyOrdered;
		obj.MemberNamesUnique = MemberNamesUnique;
		obj.IsAggregatable = IsAggregatable;
		obj.AttributeHierarchyEnabled = AttributeHierarchyEnabled;
		obj.AttributeHierarchyOptimizedState = AttributeHierarchyOptimizedState;
		obj.DataEncodingHint = DataEncodingHint;
		obj.VertipaqCompressionHint = VertipaqCompressionHint;
		obj.TokenizationBehavior = TokenizationBehavior;
		obj.AttributeHierarchyVisible = AttributeHierarchyVisible;
		obj.AttributeHierarchyDisplayFolder = AttributeHierarchyDisplayFolder;
		obj.KeyUniquenessGuarantee = KeyUniquenessGuarantee;
		obj.GroupingBehavior = GroupingBehavior;
		obj.InstanceSelection = InstanceSelection;
		obj.ProcessingState = ProcessingState;
		obj.AttributeHierarchyProcessingState = AttributeHierarchyProcessingState;
		obj.FormatString = FormatString;
		obj.VisualizationProperties = DimensionAttributeVisualizationProperties.CopyTo(VisualizationProperties, obj.VisualizationProperties);
		obj.ExtendedType = ExtendedType;
		obj.ColumnUsage = ColumnUsage;
		obj.DataEncodingHint = DataEncodingHint;
		obj.VertipaqCompressionHint = VertipaqCompressionHint;
		obj.TokenizationBehavior = TokenizationBehavior;
		obj.DerivedFromColumnId = DerivedFromColumnId;
		obj.DerivedFromTableId = DerivedFromTableId;
		obj.UserEditFlag = UserEditFlag;
		obj.HasLineage = HasLineage;
		return obj;
	}

	public DimensionAttribute Clone()
	{
		return CopyTo(new DimensionAttribute());
	}

	internal void UpdateDependents(int index)
	{
		IContainer container = ((Component)this).Container;
		if (container != null)
		{
			((ModelComponent)this).AddToContainer(container);
		}
		if (Usage == AttributeUsage.Key)
		{
			Usage = AttributeUsage.Key;
		}
		Dimension parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		Database parentOrNull2 = parentOrNull.ParentOrNull;
		if (parentOrNull2 == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		string iD2 = ((NamedComponent)parentOrNull).ID;
		foreach (Cube item in (ModelComponentCollection)parentOrNull2.Cubes)
		{
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (Utils.AreIDsEqual(item2.DimensionID, iD2))
				{
					CubeAttributeCollection attributes = item2.Attributes;
					if (attributes.Contains(iD))
					{
						attributes.Move(iD, Math.Min(index, ((ModelComponentCollection)attributes).Count));
					}
					else
					{
						attributes.Insert(Math.Min(index, ((ModelComponentCollection)attributes).Count), iD);
					}
				}
			}
		}
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dimension parentOrNull = ParentOrNull;
		if (parentOrNull != null && (int)((MajorObject)parentOrNull).InternalState == 0)
		{
			UpdateDependents(index);
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		if (!cleanUp)
		{
			return;
		}
		Dimension parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (DimensionAttribute item in (ModelComponentCollection)parentOrNull.Attributes)
		{
			if (this == item)
			{
				continue;
			}
			((ModelComponentCollection)item.AttributeRelationships).Remove(iD, true, false);
			if (Utils.AreIDsEqual(iD, item.orderByAttributeID))
			{
				item.OrderByAttributeID = null;
				if (item.orderBy == OrderBy.AttributeKey || item.orderBy == OrderBy.AttributeName)
				{
					item.orderBy = OrderBy.Name;
				}
			}
		}
		foreach (Hierarchy item2 in (ModelComponentCollection)parentOrNull.Hierarchies)
		{
			LevelCollection levels = item2.Levels;
			for (int num = ((ModelComponentCollection)levels).Count - 1; num >= 0; num--)
			{
				if (Utils.AreIDsEqual(levels[num].SourceAttributeID, iD))
				{
					((ModelComponentCollection)levels).RemoveAt(num);
				}
			}
		}
		foreach (DimensionPermission item3 in (ModelComponentCollection)parentOrNull.DimensionPermissions)
		{
			((ModelComponentCollection)item3.AttributePermissions).Remove(iD, true, false);
		}
		Database parentOrNull2 = parentOrNull.ParentOrNull;
		if (parentOrNull2 == null)
		{
			return;
		}
		foreach (Cube item4 in (ModelComponentCollection)parentOrNull2.Cubes)
		{
			foreach (CubeDimension item5 in (ModelComponentCollection)item4.Dimensions)
			{
				if (item5.DimensionOrNull == parentOrNull)
				{
					((ModelComponentCollection)item5.Attributes).Remove(iD, true, false);
				}
			}
		}
	}

	protected internal override void AfterMove(int fromIndex, int toIndex)
	{
		Dimension parentOrNull = ParentOrNull;
		Database parentDatabaseOrNull = ParentDatabaseOrNull;
		if (parentOrNull == null || parentDatabaseOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		string iD2 = ((NamedComponent)parentOrNull).ID;
		foreach (Cube item in (ModelComponentCollection)parentDatabaseOrNull.Cubes)
		{
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (item2.DimensionID == iD2)
				{
					item2.Attributes.Move(iD, toIndex);
				}
			}
		}
	}

	public void Rename(string name, FixUpExpressions fixupExpressions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Server.SendRenameTableColumn(this, name, fixupExpressions);
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		Dimension parentOrException = ParentOrException;
		_ = ((NamedComponent)this).Name;
		_ = ((NamedComponent)parentOrException).Name;
		DataSourceView dataSourceView = parentOrException.DataSourceView;
		string text = ((dataSourceView == null) ? string.Empty : ((NamedComponent)dataSourceView).Name);
		DataTableCollection dataTableCollection = (dataSourceView?.Schema)?.Tables;
		bool flag = usage == AttributeUsage.Key;
		bool flag2 = parentOrException.StorageMode == DimensionStorageMode.InMemory;
		if (keyColumns.Count == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_KeyColumns_Empty);
		}
		else
		{
			int i = 0;
			for (int count2 = keyColumns.Count; i < count2; i++)
			{
				DataItem dataItem = keyColumns[i];
				Binding binding = dataItem.Source;
				if (dataItem.DataType == OleDbType.Binary)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.DataItems_DataType_IsInvalid(AllowedBindingsHelper.DimensionAttributeKeyColumns, i, dataItem.DataType.ToString()));
				}
				if (dataItem.NullProcessing == NullProcessing.UnknownMember && parentOrException.UnknownMember != UnknownMemberBehavior.Hidden && parentOrException.UnknownMember != UnknownMemberBehavior.Visible)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMemberForKey(AllowedBindingsHelper.DimensionAttributeKeyColumns, i));
				}
				if (binding == null)
				{
					continue;
				}
				if (binding is ColumnBinding)
				{
					if (dataTableCollection != null && parentOrException.MiningModelID == null)
					{
						ColumnBinding columnBinding = (ColumnBinding)binding;
						string tableID = columnBinding.TableID;
						string columnID = columnBinding.ColumnID;
						switch (Utils.TestBinding(dataTableCollection, tableID, columnID))
						{
						case BindingTestingResult.InvalidTable:
							errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_KeyColumn_InvalidTable(i, tableID, text));
							break;
						case BindingTestingResult.InvalidColumn:
							errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_KeyColumn_InvalidColumn(i, tableID, columnID, text));
							break;
						}
					}
				}
				else if (!(binding is TimeAttributeBinding) && (!flag2 || (!(binding is RowNumberBinding) && !(binding is ExpressionBinding))))
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_KeyColumn_InvalidSourceType(i, binding.GetType().Name));
				}
			}
		}
		if (nameColumn != null)
		{
			if (nameColumn.DataType != OleDbType.WChar)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_DataType_IsUnexpected(AllowedBindingsHelper.DimensionAttributeNameColumn, nameColumn.DataType.ToString(), OleDbType.WChar.ToString()));
			}
			if (nameColumn.NullProcessing == NullProcessing.UnknownMember)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMember(AllowedBindingsHelper.DimensionAttributeNameColumn));
			}
			Binding binding2 = nameColumn.Source;
			if (binding2 != null)
			{
				if (binding2 is ColumnBinding)
				{
					if (dataTableCollection != null && parentOrException.MiningModelID == null)
					{
						ColumnBinding columnBinding2 = (ColumnBinding)binding2;
						string tableID2 = columnBinding2.TableID;
						string columnID2 = columnBinding2.ColumnID;
						switch (Utils.TestBinding(dataTableCollection, tableID2, columnID2))
						{
						case BindingTestingResult.InvalidTable:
							errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_NameColumn_InvalidTable(tableID2, text));
							break;
						case BindingTestingResult.InvalidColumn:
							errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_NameColumn_InvalidColumn(tableID2, columnID2, text));
							break;
						}
					}
				}
				else if (!(binding2 is TimeAttributeBinding) && (!flag2 || (!(binding2 is RowNumberBinding) && !(binding2 is ExpressionBinding))))
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_NameColumn_InvalidSourceType(binding2.GetType().Name));
				}
			}
		}
		else if (keyColumns.Count > 1 && usage != AttributeUsage.Parent)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.NameColumnShouldBeDefinedIfMoreThanOneKeyColumnIsDefined);
		}
		if (skippedLevelsColumn != null)
		{
			if (!skippedLevelsColumn.HasIntegerDataType)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_DataType_IsInvalid(AllowedBindingsHelper.DimensionAttributeSkippedLevelsColumn, skippedLevelsColumn.DataType.ToString()));
			}
			if (skippedLevelsColumn.NullProcessing == NullProcessing.UnknownMember)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMember(AllowedBindingsHelper.DimensionAttributeSkippedLevelsColumn));
			}
		}
		if (customRollupColumn != null)
		{
			if (customRollupColumn.DataType != OleDbType.WChar)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_DataType_IsUnexpected(AllowedBindingsHelper.DimensionAttributeCustomRollupColumn, customRollupColumn.DataType.ToString(), OleDbType.WChar.ToString()));
			}
			if (customRollupColumn.NullProcessing == NullProcessing.UnknownMember)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMember(AllowedBindingsHelper.DimensionAttributeCustomRollupColumn));
			}
		}
		if (customRollupPropertiesColumn != null)
		{
			if (customRollupPropertiesColumn.DataType != OleDbType.WChar)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_DataType_IsUnexpected(AllowedBindingsHelper.DimensionAttributeCustomRollupPropertiesColumn, customRollupPropertiesColumn.DataType.ToString(), OleDbType.WChar.ToString()));
			}
			if (customRollupPropertiesColumn.NullProcessing == NullProcessing.UnknownMember)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMember(AllowedBindingsHelper.DimensionAttributeCustomRollupPropertiesColumn));
			}
		}
		if (unaryOperatorColumn != null)
		{
			if (unaryOperatorColumn.DataType != OleDbType.WChar)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_DataType_IsUnexpected(AllowedBindingsHelper.DimensionAttributeUnaryOperatorColumn, unaryOperatorColumn.DataType.ToString(), OleDbType.WChar.ToString()));
			}
			if (unaryOperatorColumn.NullProcessing == NullProcessing.UnknownMember)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMember(AllowedBindingsHelper.DimensionAttributeUnaryOperatorColumn));
			}
		}
		if (valueColumn != null && valueColumn.NullProcessing == NullProcessing.UnknownMember)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_NullProcessing_UnknownMember("ValueColumn"));
		}
		int j = 0;
		for (int count3 = ((ModelComponentCollection)translations).Count; j < count3; j++)
		{
			((ModelComponent)translations[j]).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (((ModelComponentCollection)attributeRelationships).Count > 0)
		{
			bool flag3 = false;
			if (!attributeHierarchyEnabled)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_AttributeRelationshipsRequireAttributeHierarchyEnabled);
			}
			if (usage == AttributeUsage.Parent)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_ParentAttributeCannotHaveAttributeRelationships);
			}
			foreach (AttributeRelationship item in (ModelComponentCollection)attributeRelationships)
			{
				DimensionAttribute attributeOrNull = item.AttributeOrNull;
				if (attributeOrNull == null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_AttributeRelationshipIsUnknown(item.AttributeID));
				}
				else if (attributeOrNull.AttributeHierarchyEnabled)
				{
					flag3 = true;
				}
			}
			if (flag3 && !isAggregatable)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_BrowsableRelatedAttributesRequireIsAggregatable);
			}
		}
		if (flag && !attributeHierarchyEnabled)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_KeyRequiresAttributeHierarchyEnabled);
		}
		if (orderByAttributeID != null)
		{
			if (Utils.AreIDsEqual(orderByAttributeID, ((NamedComponent)this).ID))
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_OrderByAttribute_IsSelf);
			}
			else
			{
				DimensionAttribute orderByAttributeOrNull = OrderByAttributeOrNull;
				if (orderByAttributeOrNull == null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_OrderByAttribute_IsUnknown(orderByAttributeID));
				}
				else if (!attributeRelationships.Contains(orderByAttributeID))
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_OrderByAttribute_IsNotRelated(((NamedComponent)orderByAttributeOrNull).Name));
				}
			}
		}
		else if (orderBy == OrderBy.AttributeKey || orderBy == OrderBy.AttributeName)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_OrderBy_IsSetWithoutOrderByAttributeID(orderBy.ToString()));
		}
		if (flag && parentOrException.Source is TimeBinding && type != AttributeType.Days)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Attribute_Type_ShouldBeDaysForTheKeyOfATimeDimension);
		}
		return count == errors.Count;
	}

	internal void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults, DimensionAttribute keyAttribute, DimensionAttribute parentAttribute)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if ((flags & 4) == 0)
		{
			return;
		}
		if (!isAggregatable && string.IsNullOrEmpty(defaultMember))
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.NonAggregatableAttributeNeedsDefaultMember, dismissedRules, dismissedResults, new string[0]);
		}
		if (parentAttribute != null && !isAggregatable && usage != AttributeUsage.Parent)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.ParentChildDimensionWithNonAggregatableAttribute, dismissedRules, dismissedResults, new string[0]);
		}
		if (parentAttribute != null && usage == AttributeUsage.Key && attributeHierarchyVisible)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.KeyAttributeOfParentChildHasVisibleHierarchy, dismissedRules, dismissedResults, new string[0]);
		}
		if ((dismissedRules == null || !dismissedRules.Contains(ValidationRule.AttributeIsLargeWithNonNumericKey)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.AttributeIsLargeWithNonNumericKey, new string[0])) && EstimatedCount > 500000 && !AllKeyColumnsAreNumeric)
		{
			results.Add((ModelComponent)(object)this, ValidationRule.AttributeIsLargeWithNonNumericKey, new string[0]);
		}
		if (attributeHierarchyEnabled && estimatedCount >= 1000000 && usage != AttributeUsage.Key && keyAttribute != null && keyAttribute.estimatedCount > 0 && estimatedCount / keyAttribute.estimatedCount >= 0)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.NonKeyLargeAttributeWithVisibleHierarchy, dismissedRules, dismissedResults, new string[0]);
		}
		DimensionType dimensionType = ParentOrException.Type;
		DimensionType dimensionType2 = AttributeTypeCategory.GetDimensionType(type);
		switch (dimensionType2)
		{
		case DimensionType.Time:
		case DimensionType.Accounts:
			if (dimensionType != dimensionType2)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.AttributeTypeAccountOrTimeNeedsMatchingDimension, dismissedRules, dismissedResults, new string[2]
				{
					type.ToString(),
					dimensionType.ToString()
				});
			}
			break;
		default:
			if (dimensionType != dimensionType2)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.AttributeTypeNeedsMatchingDimension, dismissedRules, dismissedResults, new string[2]
				{
					type.ToString(),
					dimensionType.ToString()
				});
			}
			break;
		case DimensionType.Regular:
			break;
		}
		if (((ModelComponentCollection)attributeRelationships).Count >= 2 && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.RedundantRelationship)))
		{
			foreach (AttributeRelationship item in (ModelComponentCollection)attributeRelationships)
			{
				if ((dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)item, ValidationRule.RedundantRelationship, new string[0])) && item.IsRedundant)
				{
					results.Add((ModelComponent)(object)item, ValidationRule.RedundantRelationship, new string[0]);
				}
			}
		}
		if (dismissedRules == null || !dismissedRules.Contains(ValidationRule.AttributeRelationshipName))
		{
			foreach (AttributeRelationship item2 in (ModelComponentCollection)attributeRelationships)
			{
				DimensionAttribute attributeOrNull = item2.AttributeOrNull;
				if (attributeOrNull != null && string.Compare(item2.Name, ((NamedComponent)attributeOrNull).Name, StringComparison.InvariantCultureIgnoreCase) != 0)
				{
					results.AddIfAllowed((ModelComponent)(object)item2, ValidationRule.AttributeRelationshipName, dismissedRules, dismissedResults, new string[0]);
				}
			}
		}
		if (dismissedRules != null && dismissedRules.Contains(ValidationRule.AttributeRelationshipNamedDescription))
		{
			return;
		}
		foreach (AttributeRelationship item3 in (ModelComponentCollection)attributeRelationships)
		{
			if (string.Equals(item3.Name, "Description", StringComparison.OrdinalIgnoreCase))
			{
				results.AddIfAllowed((ModelComponent)(object)item3, ValidationRule.AttributeRelationshipNamedDescription, dismissedRules, dismissedResults, new string[0]);
			}
		}
	}

	internal static bool PathExists(DimensionAttribute from, DimensionAttribute to, Hashtable visitedAttributes)
	{
		if (from == null)
		{
			return false;
		}
		if (from == to)
		{
			return true;
		}
		if (visitedAttributes.Contains(from))
		{
			return false;
		}
		visitedAttributes.Add(from, null);
		foreach (AttributeRelationship item in (ModelComponentCollection)from.AttributeRelationships)
		{
			if (PathExists(item.AttributeOrNull, to, visitedAttributes))
			{
				return true;
			}
		}
		return false;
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
