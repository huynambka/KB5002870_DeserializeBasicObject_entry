using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("D739F326-6B36-4683-B859-DE64F230F422")]
public sealed class PerspectiveMeasure : ModelComponent, ICloneable
{
	private string measureID;

	protected internal override string FriendlyName
	{
		get
		{
			Measure measureOrNull = MeasureOrNull;
			if (measureOrNull != null)
			{
				return ((NamedComponent)measureOrNull).Name;
			}
			return measureID;
		}
	}

	internal PerspectiveMeasureGroup ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveMeasureGroup));
			}
			return (PerspectiveMeasureGroup)(object)parent;
		}
	}

	internal PerspectiveMeasureGroup ParentOrNull => (PerspectiveMeasureGroup)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public PerspectiveMeasureGroup Parent => ParentOrNull;

	internal Perspective ParentPerspectiveOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveMeasureGroup));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
			}
			return (Perspective)(object)parent;
		}
	}

	internal Perspective ParentPerspectiveOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Perspective)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Perspective ParentPerspective => ParentPerspectiveOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveMeasureGroup));
			}
			parent = parent.Parent;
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
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveMeasureGroup));
			}
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveMeasureGroup));
			}
			parent = parent.Parent;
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

	protected internal override string KeyForCollection => MeasureID;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string MeasureID
	{
		get
		{
			return measureID;
		}
		set
		{
			if (value != measureID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("MeasureID", typeof(PerspectiveMeasure).Name));
				}
				measureID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Measure Measure
	{
		get
		{
			if (measureID != null)
			{
				return MeasureOrException;
			}
			return null;
		}
	}

	internal Measure MeasureOrException => ParentOrException.MeasureGroupOrException.Measures[measureID];

	internal Measure MeasureOrNull => ParentOrNull?.MeasureGroupOrNull?.Measures.Find(measureID);

	object ICloneable.Clone()
	{
		return CopyTo(new PerspectiveMeasure());
	}

	public PerspectiveMeasure()
	{
	}

	public PerspectiveMeasure(string measureId)
	{
		MeasureID = measureId;
	}

	public PerspectiveMeasure CopyTo(PerspectiveMeasure obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.MeasureID = MeasureID;
		return obj;
	}

	public PerspectiveMeasure Clone()
	{
		return CopyTo(new PerspectiveMeasure());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (MeasureOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.Measure, measureID, "MeasureID"));
			return false;
		}
		return true;
	}
}
