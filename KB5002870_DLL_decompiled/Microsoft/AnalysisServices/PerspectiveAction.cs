using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("8B2BD297-1605-4953-956C-02D342C73731")]
public sealed class PerspectiveAction : ModelComponent, ICloneable
{
	private string actionID;

	protected internal override string FriendlyName
	{
		get
		{
			Action actionOrNull = ActionOrNull;
			if (actionOrNull != null)
			{
				return ((NamedComponent)actionOrNull).Name;
			}
			return actionID;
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

	protected internal override string KeyForCollection => ActionID;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string ActionID
	{
		get
		{
			return actionID;
		}
		set
		{
			if (value != actionID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("ActionID", typeof(PerspectiveAction).Name));
				}
				actionID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Action Action
	{
		get
		{
			if (actionID != null)
			{
				return ActionOrException;
			}
			return null;
		}
	}

	internal Action ActionOrException => ParentCubeOrException.Actions[actionID];

	internal Action ActionOrNull => ParentCubeOrNull?.Actions.Find(actionID);

	object ICloneable.Clone()
	{
		return CopyTo(new PerspectiveAction());
	}

	public PerspectiveAction()
	{
	}

	public PerspectiveAction(string actionId)
	{
		ActionID = actionId;
	}

	public PerspectiveAction CopyTo(PerspectiveAction obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.ActionID = ActionID;
		return obj;
	}

	public PerspectiveAction Clone()
	{
		return CopyTo(new PerspectiveAction());
	}
}
