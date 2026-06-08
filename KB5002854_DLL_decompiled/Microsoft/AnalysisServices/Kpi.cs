using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("8627F50A-070E-4501-86E0-1BB6CA124473")]
public sealed class Kpi : NamedComponent, ICloneable
{
	private TranslationCollection translations;

	private string displayFolder;

	private string associatedMeasureGroupID;

	private string valueExpression;

	private string goal;

	private string status;

	private string trend;

	private string weight;

	private string trendGraphic;

	private string statusGraphic;

	private string currentTimeMember;

	private string parentKpiID;

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => translations;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Kpi_DisplayFolder")]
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
			displayFolder = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_AssociatedMeasureGroupID")]
	[ReadOnly(true)]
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

	[LocalizedDescription("PropertyDescription_Kpi_Value")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Value
	{
		get
		{
			return valueExpression;
		}
		set
		{
			valueExpression = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_Goal")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Goal
	{
		get
		{
			return goal;
		}
		set
		{
			goal = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_Status")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_Trend")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Trend
	{
		get
		{
			return trend;
		}
		set
		{
			trend = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_Weight")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Weight
	{
		get
		{
			return weight;
		}
		set
		{
			weight = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_TrendGraphic")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string TrendGraphic
	{
		get
		{
			return trendGraphic;
		}
		set
		{
			trendGraphic = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_StatusGraphic")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string StatusGraphic
	{
		get
		{
			return statusGraphic;
		}
		set
		{
			statusGraphic = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_CurrentTimeMember")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string CurrentTimeMember
	{
		get
		{
			return currentTimeMember;
		}
		set
		{
			currentTimeMember = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Kpi_ParentKpiID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string ParentKpiID
	{
		get
		{
			return parentKpiID;
		}
		set
		{
			parentKpiID = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup AssociatedMeasureGroup
	{
		get
		{
			if (associatedMeasureGroupID != null)
			{
				return AssociatedMeasureGroupOrException;
			}
			return null;
		}
	}

	internal MeasureGroup AssociatedMeasureGroupOrException => ParentOrException.MeasureGroups[associatedMeasureGroupID];

	internal MeasureGroup AssociatedMeasureGroupOrNull
	{
		get
		{
			string text = AssociatedMeasureGroupID;
			if (text == null)
			{
				return null;
			}
			return ParentOrNull?.MeasureGroups.Find(text);
		}
	}

	internal Cube ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentOrNull => (Cube)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Cube Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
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
		return CopyTo(new Kpi());
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		Cube parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		foreach (Perspective item in (ModelComponentCollection)parentOrNull.Perspectives)
		{
			((ModelComponentCollection)item.Kpis).Remove(iD, true, false);
		}
	}

	public Kpi()
	{
		Initialize();
	}

	public Kpi(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public Kpi CopyTo(Kpi obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		obj.DisplayFolder = DisplayFolder;
		obj.AssociatedMeasureGroupID = AssociatedMeasureGroupID;
		obj.Value = Value;
		obj.Goal = Goal;
		obj.Status = Status;
		obj.Trend = Trend;
		obj.Weight = Weight;
		obj.TrendGraphic = TrendGraphic;
		obj.StatusGraphic = StatusGraphic;
		obj.CurrentTimeMember = CurrentTimeMember;
		obj.ParentKpiID = ParentKpiID;
		return obj;
	}

	public Kpi Clone()
	{
		return CopyTo(new Kpi());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		string text = AssociatedMeasureGroupID;
		if (text != null && AssociatedMeasureGroupOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Kpi_AssociatedMeasureGroupIsUnknown(text));
		}
		text = Utils.Trim(Value);
		if (text == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Kpi_Value_Missing);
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
