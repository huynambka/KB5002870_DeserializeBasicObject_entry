using System;
using System.ComponentModel;
using System.Data.OleDb;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.MeasureDesigner, Microsoft.AnalysisServices.Design, PublicKeyToken=89845dcd8080cc91")]
[Guid("0BFFF8F1-34F2-4408-8218-29E5D6E66014")]
public sealed class Measure : NamedComponent, ICloneable
{
	private AggregationFunction aggregateFunction;

	private MeasureDataType dataType = MeasureDataType.Inherited;

	private DataItem source;

	private bool visible = true;

	private string measureExpression;

	private string displayFolder;

	private string formatString;

	private string backColor;

	private string foreColor;

	private string fontName;

	private string fontSize;

	private string fontFlags;

	private TranslationCollection translations;

	internal bool IsSemiadditive
	{
		get
		{
			if (aggregateFunction != AggregationFunction.ByAccount && aggregateFunction != AggregationFunction.AverageOfChildren && aggregateFunction != AggregationFunction.FirstChild && aggregateFunction != AggregationFunction.LastChild && aggregateFunction != AggregationFunction.FirstNonEmpty)
			{
				return aggregateFunction == AggregationFunction.LastNonEmpty;
			}
			return true;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public bool IsLinked
	{
		get
		{
			if (Parent != null)
			{
				return Parent.IsLinked;
			}
			return false;
		}
	}

	[DefaultValue(AggregationFunction.Sum)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Measure_AggregateFunction")]
	public AggregationFunction AggregateFunction
	{
		get
		{
			return aggregateFunction;
		}
		set
		{
			aggregateFunction = value;
		}
	}

	[DefaultValue(MeasureDataType.Inherited)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Measure_DataType")]
	public MeasureDataType DataType
	{
		get
		{
			return dataType;
		}
		set
		{
			dataType = value;
		}
	}

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_Measure_Source")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem Source
	{
		get
		{
			return source;
		}
		set
		{
			source = DataItem.ChangeValue((ModelComponent)(object)this, source, value);
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Measure_Visible")]
	public bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			visible = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Measure_DisplayFolder")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DisplayFolderConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		set
		{
			displayFolder = Utils.Trim(value);
		}
	}

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_Measure_FormatString")]
	[TypeConverter("Microsoft.AnalysisServices.Design.FormatStringConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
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

	[Browsable(false)]
	[Editor("Microsoft.AnalysisServices.Design.MDXUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(IsNullable = false)]
	public string BackColor
	{
		get
		{
			return backColor;
		}
		set
		{
			backColor = value;
		}
	}

	[Browsable(false)]
	[Editor("Microsoft.AnalysisServices.Design.MDXUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(IsNullable = false)]
	public string ForeColor
	{
		get
		{
			return foreColor;
		}
		set
		{
			foreColor = value;
		}
	}

	[Browsable(false)]
	[Editor("Microsoft.AnalysisServices.Design.MDXUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(IsNullable = false)]
	public string FontName
	{
		get
		{
			return fontName;
		}
		set
		{
			fontName = value;
		}
	}

	[Browsable(false)]
	[Editor("Microsoft.AnalysisServices.Design.MDXUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(IsNullable = false)]
	public string FontSize
	{
		get
		{
			return fontSize;
		}
		set
		{
			fontSize = value;
		}
	}

	[Browsable(false)]
	[Editor("Microsoft.AnalysisServices.Design.MDXUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[XmlElement(IsNullable = false)]
	public string FontFlags
	{
		get
		{
			return fontFlags;
		}
		set
		{
			fontFlags = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.MeasureExpressionTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Measure_MeasureExpression")]
	[XmlElement(IsNullable = false)]
	public string MeasureExpression
	{
		get
		{
			return measureExpression;
		}
		set
		{
			measureExpression = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => translations;

	internal MeasureGroup ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			return (MeasureGroup)(object)parent;
		}
	}

	internal MeasureGroup ParentOrNull => (MeasureGroup)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentCubeOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Cube)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Cube ParentCube => ParentCubeOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Measure());
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		MeasureGroup parent = Parent;
		if (parent == null)
		{
			return;
		}
		Cube parentOrNull = parent.ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)parent).ID;
		string iD2 = ((NamedComponent)this).ID;
		foreach (Perspective item in (ModelComponentCollection)parentOrNull.Perspectives)
		{
			PerspectiveMeasureGroup perspectiveMeasureGroup = item.MeasureGroups.Find(iD);
			if (perspectiveMeasureGroup != null)
			{
				((ModelComponentCollection)perspectiveMeasureGroup.Measures).Remove(iD2, true, false);
			}
		}
		Database parentOrNull2 = parentOrNull.ParentOrNull;
		if (parentOrNull2 == null)
		{
			return;
		}
		string iD3 = ((NamedComponent)parentOrNull).ID;
		foreach (Cube item2 in (ModelComponentCollection)parentOrNull2.Cubes)
		{
			if (item2 == parentOrNull)
			{
				continue;
			}
			foreach (MeasureGroup item3 in (ModelComponentCollection)item2.MeasureGroups)
			{
				MeasureGroupBinding measureGroupBinding = item3.Source;
				if (measureGroupBinding == null || !(measureGroupBinding.DataSourceID == ".") || !Utils.AreIDsEqual(measureGroupBinding.CubeID, iD3) || !Utils.AreIDsEqual(measureGroupBinding.MeasureGroupID, iD))
				{
					continue;
				}
				MeasureCollection measures = item3.Measures;
				for (int num = ((ModelComponentCollection)measures).Count - 1; num >= 0; num--)
				{
					DataItem dataItem = measures[num].Source;
					if (dataItem != null && dataItem.Source is MeasureBinding && Utils.AreIDsEqual(((MeasureBinding)dataItem.Source).MeasureID, iD2))
					{
						((ModelComponentCollection)measures).RemoveAt(num);
					}
				}
			}
		}
	}

	public Measure()
	{
		Initialize();
	}

	public Measure(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
		Initialize();
	}

	public Measure(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public Measure CopyTo(Measure obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		obj.AggregateFunction = AggregateFunction;
		obj.DataType = DataType;
		obj.Source = DataItem.CopyTo(Source, obj.Source);
		obj.Visible = Visible;
		obj.MeasureExpression = MeasureExpression;
		obj.DisplayFolder = DisplayFolder;
		obj.FormatString = FormatString;
		obj.BackColor = BackColor;
		obj.ForeColor = ForeColor;
		obj.FontName = FontName;
		obj.FontSize = FontSize;
		obj.FontFlags = FontFlags;
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		return obj;
	}

	public Measure Clone()
	{
		return CopyTo(new Measure());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return Validate(errors, includeDetailedErrors, validateBindings: true, serverEdition);
	}

	internal bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, bool validateBindings, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition))
		{
			if (aggregateFunction != AggregationFunction.Sum && aggregateFunction != AggregationFunction.Count && aggregateFunction != AggregationFunction.Max && aggregateFunction != AggregationFunction.Min && aggregateFunction != AggregationFunction.DistinctCount && aggregateFunction != AggregationFunction.LastChild)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Measure_AggregateFunctionNotAllow(AggregateFunction.ToString()));
			}
			if (((ModelComponentCollection)Translations).Count > 0)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
			}
			if (!string.IsNullOrEmpty(MeasureExpression))
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MeasureExpressionSKUError);
			}
		}
		if (source == null)
		{
			if (validateBindings)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.SourceIsMissing);
			}
		}
		else
		{
			if (source.NullProcessing == NullProcessing.UnknownMember)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Measure_Source_ValueNotSupportedForNullProcessing(NullProcessing.UnknownMember.ToString(), DataItem.NullProcessingPropertyName));
			}
			if (source.NullProcessing == NullProcessing.Error)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Measure_Source_ValueNotSupportedForNullProcessing(NullProcessing.Error.ToString(), DataItem.NullProcessingPropertyName));
			}
			if (validateBindings)
			{
				Binding binding = source.Source;
				if (binding == null)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.SourceIsMissing);
				}
			}
		}
		if (aggregateFunction == AggregationFunction.DistinctCount)
		{
			if (dataType == MeasureDataType.Inherited)
			{
				if (source == null || !DataItem.IsNumericType(source.DataType))
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.Measure_DistinctCountRequiresNumericDataType);
				}
			}
			else if (!DataItem.IsNumericType((OleDbType)dataType))
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.Measure_DistinctCountRequiresNumericDataType);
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
