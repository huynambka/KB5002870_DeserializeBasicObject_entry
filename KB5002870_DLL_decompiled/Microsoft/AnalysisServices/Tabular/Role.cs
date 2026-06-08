using System;
using System.Xml;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

public class Role : Role, ICloneable, IMajorObject
{
	private IMajorObject ParentOrException
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			IMajorObject val = (IMajorObject)((ModelComponent)this).Parent;
			if (val == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(IMajorObject));
			}
			return val;
		}
	}

	Database IMajorObject.ParentDatabase => ((ModelComponent)this).Parent as Database;

	Type IMajorObject.BaseType => ((MajorObject)this).GetBaseType();

	Server IMajorObject.ParentServer
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent is Database database)
			{
				return database.Parent;
			}
			return parent as Server;
		}
	}

	string IMajorObject.Path => ((!(((ModelComponent)this).Parent is IMajorObject majorObject)) ? string.Empty : majorObject.Path) + "<RoleID>" + ((NamedComponent)this).ID + "</RoleID>";

	ObjectReference IMajorObject.ObjectReference => (ObjectReference)(object)((MajorObject)this).GetObjectReference();

	private RoleBody Body => (RoleBody)((MajorObject)this).Body;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		ParentOrException.WriteRef(writer);
		writer.WriteElementString("RoleID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).CreateBodyInternal();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		return ((ModelComponent)this).Parent == obj;
	}

	internal override IObjectReference GetObjectReference()
	{
		IMajorObject majorObject = ((ModelComponent)this).Parent as IMajorObject;
		if (majorObject is Server)
		{
			ObjectReference objectReference = new ObjectReference();
			objectReference.RoleID = ((NamedComponent)this).ID;
			return (IObjectReference)(object)objectReference;
		}
		if (majorObject is Database)
		{
			ObjectReference objectReference2 = majorObject.ObjectReference;
			if (objectReference2 != null)
			{
				objectReference2.RoleID = ((NamedComponent)this).ID;
				return (IObjectReference)(object)objectReference2;
			}
		}
		return null;
	}

	internal override Type GetBaseType()
	{
		return typeof(Role);
	}

	internal override void CreateBodyInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		((MajorObject)this).body = (MajorObjectBody)new RoleBody((Role)(object)this);
	}

	public Role()
	{
	}

	public Role(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	public Role(string name, string id)
		: base(name, id)
	{
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Role());
	}

	public Role Clone()
	{
		return CopyTo(new Role());
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Role))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((Role)this).CopyTo(destination, forceBodyLoading);
	}

	public Role CopyTo(Role obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new Role();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, ref error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, ref error);
	}
}
