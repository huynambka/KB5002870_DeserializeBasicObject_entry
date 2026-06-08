using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("DB17C295-0EBA-45c7-B426-EBC4E3C193DB")]
public sealed class PerspectiveMeasureGroup : ModelComponent, ICloneable
{
	private string measureGroupID;

	private PerspectiveMeasureCollection measures;

	protected internal override string FriendlyName
	{
		get
		{
			MeasureGroup measureGroupOrNull = MeasureGroupOrNull;
			if (measureGroupOrNull != null)
			{
				return ((NamedComponent)measureGroupOrNull).Name;
			}
			return measureGroupID;
		}
	}

	internal Perspective ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
			}
			return (Perspective)(object)parent;
		}
	}

	internal Perspective ParentOrNull => (Perspective)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Perspective Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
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

	protected internal override string KeyForCollection => MeasureGroupID;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string MeasureGroupID
	{
		get
		{
			return measureGroupID;
		}
		set
		{
			if (value != measureGroupID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("MeasureGroupID", typeof(PerspectiveMeasureGroup).Name));
				}
				measureGroupID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Measure")]
	[XmlArray]
	public PerspectiveMeasureCollection Measures => measures;

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup MeasureGroup
	{
		get
		{
			if (measureGroupID != null)
			{
				return MeasureGroupOrException;
			}
			return null;
		}
	}

	internal MeasureGroup MeasureGroupOrException => ParentCubeOrException.MeasureGroups[measureGroupID];

	internal MeasureGroup MeasureGroupOrNull => ParentCubeOrNull?.MeasureGroups.Find(measureGroupID);

	private void Initialize()
	{
		measures = new PerspectiveMeasureCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new PerspectiveMeasureGroup());
	}

	public PerspectiveMeasureGroup()
	{
		Initialize();
	}

	public PerspectiveMeasureGroup(string measureGroupId)
	{
		Initialize();
		MeasureGroupID = measureGroupId;
	}

	public PerspectiveMeasureGroup CopyTo(PerspectiveMeasureGroup obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.MeasureGroupID = MeasureGroupID;
		((ModelComponentCollection)Measures).CopyTo((ModelComponentCollection)(object)obj.Measures);
		return obj;
	}

	public PerspectiveMeasureGroup Clone()
	{
		return CopyTo(new PerspectiveMeasureGroup());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		MeasureGroup measureGroupOrNull = MeasureGroupOrNull;
		if (measureGroupOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.MeasureGroup, measureGroupID, "MeasureGroupID"));
			return false;
		}
		foreach (PerspectiveMeasure item in (ModelComponentCollection)Measures)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}
}
