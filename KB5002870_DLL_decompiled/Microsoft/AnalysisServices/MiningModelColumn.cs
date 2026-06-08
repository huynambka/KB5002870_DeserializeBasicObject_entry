using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.MiningModelColumnDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Guid("686D369C-BFD1-4d56-8A2C-C7041904167B")]
[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnTypeConverter, Microsoft.AnalysisServices.Design")]
public sealed class MiningModelColumn : NamedComponent, ICloneable
{
	private string sourceColumnID;

	private string usage = "Input";

	private TranslationCollection translations;

	private MiningModelColumnCollection columns;

	private StringCollection modelingFlags = new StringCollection();

	private string filter;

	internal bool IsKey => 0 == string.Compare(usage, "Key", ignoreCase: true, CultureInfo.InvariantCulture);

	internal bool IsPredictable
	{
		get
		{
			if (string.Compare(usage, "Predict", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				return 0 == string.Compare(usage, "PredictOnly", ignoreCase: true, CultureInfo.InvariantCulture);
			}
			return true;
		}
	}

	internal bool HasPredictableColumn
	{
		get
		{
			foreach (MiningModelColumn item in (ModelComponentCollection)Columns)
			{
				if (item.IsPredictable)
				{
					return true;
				}
			}
			return false;
		}
	}

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_MiningModelColumn_SourceColumnID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string SourceColumnID
	{
		get
		{
			return sourceColumnID;
		}
		set
		{
			sourceColumnID = Utils.Trim(value);
		}
	}

	[DefaultValue("Input")]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_MiningModelColumn_Usage")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DerivedMiningModelColumnUsageTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Usage
	{
		get
		{
			return usage;
		}
		set
		{
			usage = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem(typeof(Translation), ElementName = "Translation")]
	public TranslationCollection Translations => translations;

	[Browsable(false)]
	[XmlArrayItem(typeof(MiningModelColumn), ElementName = "Column")]
	public MiningModelColumnCollection Columns => columns;

	[Editor("Microsoft.AnalysisServices.Design.MiningModelColumnModelingFlagsPropertyEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_MiningModelColumn_ModelingFlags")]
	[ReadOnly(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.MiningModelColumnModelingFlagsTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem("ModelingFlag")]
	[XmlArray]
	public StringCollection ModelingFlags => modelingFlags;

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.FilterPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_MiningModel_NestedTable_Filter")]
	[TypeConverter(typeof(StringConverter))]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100")]
	public string Filter
	{
		get
		{
			return filter;
		}
		set
		{
			filter = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MiningStructureColumn SourceColumn
	{
		get
		{
			if (sourceColumnID != null)
			{
				return SourceColumnOrException;
			}
			return null;
		}
	}

	internal MiningStructureColumn SourceColumnOrException
	{
		get
		{
			MiningStructure parentMiningStructureOrException = ParentMiningStructureOrException;
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent is MiningModel)
			{
				return parentMiningStructureOrException.Columns[sourceColumnID];
			}
			TableMiningStructureColumn tableMiningStructureColumn = (TableMiningStructureColumn)parentMiningStructureOrException.Columns[((MiningModelColumn)(object)parent).SourceColumnID];
			return tableMiningStructureColumn.Columns[sourceColumnID];
		}
	}

	internal MiningStructureColumn SourceColumnOrNull
	{
		get
		{
			MiningStructure parentMiningStructureOrNull = ParentMiningStructureOrNull;
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parentMiningStructureOrNull == null)
			{
				return null;
			}
			if (parent is MiningModel)
			{
				return parentMiningStructureOrNull.Columns.Find(sourceColumnID);
			}
			TableMiningStructureColumn tableMiningStructureColumn = parentMiningStructureOrNull.Columns.Find(((MiningModelColumn)(object)parent).SourceColumnID) as TableMiningStructureColumn;
			return tableMiningStructureColumn.Columns.Find(sourceColumnID);
		}
	}

	internal MiningStructure ParentMiningStructureOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MiningStructure));
			}
			if (parent is MiningModelColumn)
			{
				if (parent == null)
				{
					throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MiningStructure));
				}
				return ((MiningModelColumn)(object)parent).ParentMiningStructureOrException;
			}
			return ((MiningModel)(object)parent).ParentOrException;
		}
	}

	internal MiningStructure ParentMiningStructureOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			if (parent is MiningModel)
			{
				return ((MiningModel)(object)parent).ParentOrNull;
			}
			if (parent != null)
			{
				return ((MiningModelColumn)(object)parent).ParentMiningStructureOrNull;
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MiningModel ParentMiningModel
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			if (parent is MiningModel)
			{
				return (MiningModel)(object)parent;
			}
			return ((MiningModelColumn)(object)parent).ParentMiningModel;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MiningStructure ParentMiningStructure => ParentMiningStructureOrNull;

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase => ParentMiningStructureOrNull?.Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentMiningStructureOrNull?.ParentServer;

	private void Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)this);
		columns = new MiningModelColumnCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new MiningModelColumn());
	}

	public MiningModelColumn()
	{
		Initialize();
	}

	public MiningModelColumn(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public MiningModelColumn CopyTo(MiningModelColumn obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		obj.SourceColumnID = SourceColumnID;
		obj.Usage = Usage;
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		((ModelComponentCollection)Columns).CopyTo((ModelComponentCollection)(object)obj.Columns);
		Utils.Copy(ModelingFlags, obj.ModelingFlags);
		obj.Filter = Filter;
		return obj;
	}

	public MiningModelColumn Clone()
	{
		return CopyTo(new MiningModelColumn());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		_ = ParentMiningModel;
		MiningStructureColumn sourceColumnOrNull = SourceColumnOrNull;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		if (sourceColumnOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.MiningStructureColumn, sourceColumnID, "SourceColumnID"));
		}
		else if (sourceColumnOrNull is ScalarMiningStructureColumn)
		{
			if (((ModelComponentCollection)columns).Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MiningModelColumn_NoNestedColumnShouldBeDefinedBecauseSourceIsScalar);
			}
			if (!string.IsNullOrEmpty(Filter))
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MiningModelColumn_NoFilterShouldBeDefinedBecauseSourceIsScalar);
			}
		}
		else if (sourceColumnOrNull is TableMiningStructureColumn)
		{
			bool flag = false;
			foreach (MiningModelColumn item in (ModelComponentCollection)columns)
			{
				MiningStructureColumn sourceColumnOrNull2 = item.SourceColumnOrNull;
				if (string.Compare(item.Usage, "Key", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					flag = true;
				}
				if (sourceColumnOrNull2 == null)
				{
					errors.Add((IModelComponent)(object)item, ValidationSR.ReferenceIsInvalid(SR.MiningStructureColumn, item.sourceColumnID, "SourceColumnID"));
				}
				else if (!(sourceColumnOrNull2 is ScalarMiningStructureColumn))
				{
					errors.Add((IModelComponent)(object)item, ValidationSR.MiningModelColumn_UnexpectedType(((object)sourceColumnOrNull2).GetType().Name, typeof(ScalarMiningStructureColumn).Name));
				}
			}
			if (!flag)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MiningModelColumn_Columns_KeyNotDefined);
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
