using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("2A455141-E3C6-435b-808D-8F3D8EAB120D")]
public sealed class PerspectiveKpi : ModelComponent, ICloneable
{
	private string kpiID;

	protected internal override string FriendlyName
	{
		get
		{
			Kpi kpiOrNull = KpiOrNull;
			if (kpiOrNull != null)
			{
				return ((NamedComponent)kpiOrNull).Name;
			}
			return kpiID;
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

	protected internal override string KeyForCollection => KpiID;

	[XmlElement(IsNullable = false)]
	public string KpiID
	{
		get
		{
			return kpiID;
		}
		set
		{
			if (value != kpiID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("KpiID", typeof(PerspectiveKpi).Name));
				}
				kpiID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Kpi Kpi
	{
		get
		{
			if (kpiID != null)
			{
				return KpiOrException;
			}
			return null;
		}
	}

	internal Kpi KpiOrException => ParentCubeOrException.Kpis[kpiID];

	internal Kpi KpiOrNull => ParentCubeOrNull?.Kpis.Find(kpiID);

	object ICloneable.Clone()
	{
		return CopyTo(new PerspectiveKpi());
	}

	public PerspectiveKpi()
	{
	}

	[ReadOnly(true)]
	public PerspectiveKpi(string kpiId)
	{
		KpiID = kpiId;
	}

	public PerspectiveKpi CopyTo(PerspectiveKpi obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.KpiID = KpiID;
		return obj;
	}

	public PerspectiveKpi Clone()
	{
		return CopyTo(new PerspectiveKpi());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (KpiOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.Kpi, kpiID, "KpiID"));
			return false;
		}
		return true;
	}
}
