using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("B76F2594-6867-4e8a-B314-FA8372C31760")]
public sealed class CalculationProperty : ModelComponent, ICloneable
{
	private string calculationReference;

	private CalculationType calculationType;

	private TranslationCollection translations;

	private int language;

	private string description;

	private bool visible = true;

	private int solveOrder;

	private string formatString;

	private string foreColor;

	private string backColor;

	private string fontName;

	private string fontSize;

	private string fontFlags;

	private string nonEmptyBehavior;

	private string associatedMeasureGroupID;

	private string displayFolder;

	private CalculationPropertyVisualizationProperties visualizationProperties;

	protected internal override string KeyForCollection => CalculationReference;

	[LocalizedDescription("PropertyDescription_CalculationProperty_CalculationReference")]
	[XmlElement(IsNullable = false)]
	public string CalculationReference
	{
		get
		{
			return calculationReference;
		}
		set
		{
			if (value != calculationReference)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("CalculationReference", typeof(CalculationProperty).Name));
				}
				calculationReference = Utils.Trim(value);
			}
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_CalculationType")]
	public CalculationType CalculationType
	{
		get
		{
			return calculationType;
		}
		set
		{
			calculationType = value;
		}
	}

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public TranslationCollection Translations => translations;

	[DefaultValue(0)]
	[LocalizedDescription("PropertyDescription_CalculationProperty_Language")]
	public int Language
	{
		get
		{
			return language;
		}
		set
		{
			language = value;
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_Description")]
	[XmlElement(IsNullable = false)]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedDescription("PropertyDescription_CalculationProperty_Visible")]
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

	[DefaultValue(0)]
	[LocalizedDescription("PropertyDescription_CalculationProperty_SolveOrder")]
	public int SolveOrder
	{
		get
		{
			return solveOrder;
		}
		set
		{
			solveOrder = value;
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_FormatString")]
	[XmlElement(IsNullable = false)]
	public string FormatString
	{
		get
		{
			return formatString;
		}
		set
		{
			formatString = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_ForeColor")]
	[XmlElement(IsNullable = false)]
	public string ForeColor
	{
		get
		{
			return foreColor;
		}
		set
		{
			foreColor = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_BackColor")]
	[XmlElement(IsNullable = false)]
	public string BackColor
	{
		get
		{
			return backColor;
		}
		set
		{
			backColor = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_FontName")]
	[XmlElement(IsNullable = false)]
	public string FontName
	{
		get
		{
			return fontName;
		}
		set
		{
			fontName = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_FontSize")]
	[XmlElement(IsNullable = false)]
	public string FontSize
	{
		get
		{
			return fontSize;
		}
		set
		{
			fontSize = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_FontFlags")]
	[XmlElement(IsNullable = false)]
	public string FontFlags
	{
		get
		{
			return fontFlags;
		}
		set
		{
			fontFlags = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_NonEmptyBehavior")]
	[XmlElement(IsNullable = false)]
	public string NonEmptyBehavior
	{
		get
		{
			return nonEmptyBehavior;
		}
		set
		{
			nonEmptyBehavior = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_AssociatedMeasureGroupID")]
	[XmlElement(IsNullable = false)]
	public string AssociatedMeasureGroupID
	{
		get
		{
			return associatedMeasureGroupID;
		}
		set
		{
			associatedMeasureGroupID = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_CalculationProperty_DisplayFolder")]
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

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public CalculationPropertyVisualizationProperties VisualizationProperties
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

	protected internal override string FriendlyName => calculationReference;

	internal MdxScript ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MdxScript));
			}
			return (MdxScript)(object)parent;
		}
	}

	internal MdxScript ParentOrNull => (MdxScript)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public MdxScript Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MdxScript));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MdxScript));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MdxScript));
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

	object ICloneable.Clone()
	{
		return Clone();
	}

	private void Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)this);
	}

	public CalculationProperty()
	{
		Initialize();
	}

	public CalculationProperty(string calculationReference)
	{
		Initialize();
		CalculationReference = calculationReference;
	}

	public CalculationProperty(string calculationReference, CalculationType type)
	{
		Initialize();
		CalculationReference = calculationReference;
		CalculationType = type;
	}

	public CalculationProperty CopyTo(CalculationProperty obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.CalculationReference = CalculationReference;
		obj.CalculationType = CalculationType;
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		obj.Language = Language;
		obj.Description = Description;
		obj.Visible = Visible;
		obj.SolveOrder = SolveOrder;
		obj.FormatString = FormatString;
		obj.ForeColor = ForeColor;
		obj.BackColor = BackColor;
		obj.FontName = FontName;
		obj.FontSize = FontSize;
		obj.FontFlags = FontSize;
		obj.FontFlags = FontFlags;
		obj.NonEmptyBehavior = NonEmptyBehavior;
		obj.AssociatedMeasureGroupID = AssociatedMeasureGroupID;
		obj.DisplayFolder = DisplayFolder;
		obj.VisualizationProperties = CalculationPropertyVisualizationProperties.CopyTo(VisualizationProperties, obj.VisualizationProperties);
		return obj;
	}

	public CalculationProperty Clone()
	{
		return CopyTo(new CalculationProperty());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		return count == errors.Count;
	}
}
