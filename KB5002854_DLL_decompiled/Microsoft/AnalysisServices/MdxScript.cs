using System;
using System.Collections;
using System.ComponentModel;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class MdxScript : MajorObject, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Type IMajorObject.BaseType => typeof(MdxScript);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<MdxScriptID>" + ((NamedComponent)this).ID + "</MdxScriptID>";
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
					objectReference.MdxScriptID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => (Database)(object)ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(MdxScript);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private MdxScriptBody Body => (MdxScriptBody)(object)((MajorObject)this).Body;

	[Browsable(false)]
	[XmlArrayItem("Command", typeof(Command))]
	[XmlArray]
	public CommandCollection Commands => Body.commands;

	[DefaultValue(true)]
	public bool DefaultScript
	{
		get
		{
			return Body.defaultScript;
		}
		set
		{
			Body.defaultScript = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public CalculationPropertyCollection CalculationProperties => Body.calculationProperties;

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

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)Parent)?.WriteRef(writer);
		writer.WriteElementString("MdxScriptID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new MdxScriptBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (Parent != obj && ParentDatabase != obj)
		{
			return ParentServer == obj;
		}
		return true;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		base.body = (MajorObjectBody)(object)new MdxScriptBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new MdxScript();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is MdxScript mdxScript))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			Commands.CopyTo(mdxScript.Commands);
			mdxScript.DefaultScript = DefaultScript;
			((ModelComponentCollection)CalculationProperties).CopyTo((ModelComponentCollection)(object)mdxScript.CalculationProperties);
		}
	}

	public MdxScript()
	{
	}

	public MdxScript(string name, string id)
		: base(name, id)
	{
	}

	public MdxScript CopyTo(MdxScript obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public MdxScript Clone()
	{
		return CopyTo(new MdxScript());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		CommandCollection commands = Commands;
		int i = 0;
		for (int count2 = commands.Count; i < count2; i++)
		{
			if (commands[i].Text == null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.MdxScript_CommandHasNoText(i));
			}
		}
		CalculationPropertyCollection calculationProperties = CalculationProperties;
		for (int j = 0; j < ((ModelComponentCollection)calculationProperties).Count; j++)
		{
			((ModelComponent)calculationProperties[j]).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}

	internal override bool IsCompatible(ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!((MajorObject)this).IsBodyLoadable())
		{
			error = null;
			return true;
		}
		foreach (Command item in (IEnumerable)Commands)
		{
			if (!item.IsCompatible(modelType, compatibilityLevel, out error))
			{
				return false;
			}
		}
		error = null;
		return true;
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
