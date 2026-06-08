using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("22139520-9191-4a87-81AB-6A1035DB969B")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Perspective : MajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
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

	Type IMajorObject.BaseType => typeof(Perspective);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<PerspectiveID>" + ((NamedComponent)this).ID + "</PerspectiveID>";
		}
	}

	ObjectReference IMajorObject.ObjectReference
	{
		get
		{
			IMajorObject parent = Parent;
			if (parent != null)
			{
				ObjectReference objectReference = parent.ObjectReference;
				if (objectReference != null)
				{
					objectReference.PerspectiveID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(Perspective);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private PerspectiveBody Body => (PerspectiveBody)(object)((MajorObject)this).Body;

	[Browsable(false)]
	[XmlArrayItem("Translation")]
	[XmlArray]
	public TranslationCollection Translations => Body.translations;

	[Browsable(false)]
	[XmlArrayItem("Dimension")]
	[XmlArray]
	public PerspectiveDimensionCollection Dimensions => Body.dimensions;

	[Browsable(false)]
	[XmlArrayItem("MeasureGroup")]
	[XmlArray]
	public PerspectiveMeasureGroupCollection MeasureGroups => Body.measureGroups;

	[Browsable(false)]
	[XmlArrayItem("Calculation")]
	[XmlArray]
	public PerspectiveCalculationCollection Calculations => Body.calculations;

	[Browsable(false)]
	[XmlArrayItem("Kpi")]
	[XmlArray]
	public PerspectiveKpiCollection Kpis => Body.kpis;

	[Browsable(false)]
	[XmlArrayItem("Action")]
	[XmlArray]
	public PerspectiveActionCollection Actions => Body.actions;

	[LocalizedDescription("PropertyDescription_Perspective_DefaultMeasure")]
	[XmlElement(IsNullable = false)]
	public string DefaultMeasure
	{
		get
		{
			return Body.defaultMeasure;
		}
		set
		{
			Body.defaultMeasure = Utils.Trim(value);
		}
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("PerspectiveID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new PerspectiveBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent == obj || ParentDatabase == obj || ParentServer == obj)
		{
			return true;
		}
		if (ParentDatabase != obj.ParentDatabase)
		{
			return false;
		}
		if (obj is Dimension)
		{
			foreach (PerspectiveDimension item in (ModelComponentCollection)Dimensions)
			{
				if (item.DimensionOrNull == obj)
				{
					return true;
				}
			}
		}
		else if (obj is MeasureGroup)
		{
			foreach (PerspectiveMeasureGroup item2 in (ModelComponentCollection)MeasureGroups)
			{
				if (item2.MeasureGroupOrNull == obj)
				{
					return true;
				}
			}
		}
		return false;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new PerspectiveBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Perspective());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Perspective();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Perspective perspective))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)perspective.Translations);
			((ModelComponentCollection)Dimensions).CopyTo((ModelComponentCollection)(object)perspective.Dimensions);
			((ModelComponentCollection)MeasureGroups).CopyTo((ModelComponentCollection)(object)perspective.MeasureGroups);
			((ModelComponentCollection)Calculations).CopyTo((ModelComponentCollection)(object)perspective.Calculations);
			((ModelComponentCollection)Kpis).CopyTo((ModelComponentCollection)(object)perspective.Kpis);
			((ModelComponentCollection)Actions).CopyTo((ModelComponentCollection)(object)perspective.Actions);
			perspective.DefaultMeasure = DefaultMeasure;
		}
	}

	public Perspective()
	{
	}

	public Perspective(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public Perspective(string name, string id)
		: base(name, id)
	{
	}

	public Perspective CopyTo(Perspective obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public Perspective Clone()
	{
		return CopyTo(new Perspective());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		PerspectiveDimensionCollection dimensions = Dimensions;
		foreach (Translation item in (ModelComponentCollection)Translations)
		{
			Translation val = item;
			((ModelComponent)val).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (((ModelComponentCollection)dimensions).Count == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Perspective_NoDimensionsDefined);
		}
		else
		{
			foreach (PerspectiveDimension item2 in (ModelComponentCollection)dimensions)
			{
				((ModelComponent)item2).Validate(errors, includeDetailedErrors, serverEdition);
			}
		}
		foreach (PerspectiveMeasureGroup item3 in (ModelComponentCollection)MeasureGroups)
		{
			((ModelComponent)item3).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (PerspectiveCalculation item4 in (ModelComponentCollection)Calculations)
		{
			((ModelComponent)item4).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (PerspectiveKpi item5 in (ModelComponentCollection)Kpis)
		{
			((ModelComponent)item5).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (PerspectiveAction item6 in (ModelComponentCollection)Actions)
		{
			((ModelComponent)item6).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((MajorObject)this).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		if ((flags & 4) != 0 && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.PerspectiveDefaultMeasureNotIncluded)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.PerspectiveDefaultMeasureNotIncluded, new string[0])))
		{
			Measure measure = FindDefaultMeasure();
			if (measure != null && !HasMeasure(measure))
			{
				results.Add((ModelComponent)(object)this, ValidationRule.PerspectiveDefaultMeasureNotIncluded, new string[1] { ((NamedComponent)measure).Name });
			}
		}
	}

	private Measure FindDefaultMeasure()
	{
		Cube parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return null;
		}
		string defaultMeasure = DefaultMeasure;
		if (string.IsNullOrEmpty(defaultMeasure))
		{
			defaultMeasure = parentOrNull.DefaultMeasure;
		}
		if (string.IsNullOrEmpty(defaultMeasure) || !defaultMeasure.StartsWith("[Measures].[", StringComparison.InvariantCultureIgnoreCase) || defaultMeasure.IndexOf(']', 11) != defaultMeasure.Length - 1)
		{
			return null;
		}
		defaultMeasure = defaultMeasure.Substring(12, defaultMeasure.Length - 13);
		if (!string.IsNullOrEmpty(defaultMeasure))
		{
			foreach (MeasureGroup item in (ModelComponentCollection)parentOrNull.MeasureGroups)
			{
				Measure measure = item.Measures.FindByName(defaultMeasure);
				if (measure != null)
				{
					return measure;
				}
			}
		}
		return null;
	}

	private bool HasMeasure(Measure measure)
	{
		return MeasureGroups.Find(((NamedComponent)measure.ParentOrException).ID)?.Measures.Contains(((NamedComponent)measure).ID) ?? false;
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
