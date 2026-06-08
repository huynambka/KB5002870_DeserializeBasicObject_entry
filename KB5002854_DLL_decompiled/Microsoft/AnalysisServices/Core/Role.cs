using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.Core;

[Guid("59FDCCCD-71F2-4C6F-84A0-2D8EA1FB7072")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class Role : MajorObject, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private IMajorObject ParentOrException
	{
		get
		{
			IMajorObject majorObject = (IMajorObject)base.Parent;
			if (majorObject == null)
			{
				throw Utils.CreateParentMissingException(this, typeof(IMajorObject));
			}
			return majorObject;
		}
	}

	Database IMajorObject.ParentDatabase => base.Parent as Database;

	Type IMajorObject.BaseType => GetBaseType();

	Server IMajorObject.ParentServer
	{
		get
		{
			IModelComponent parent = base.Parent;
			if (parent is Database database)
			{
				return database.Parent;
			}
			return parent as Server;
		}
	}

	string IMajorObject.Path => ((!(base.Parent is IMajorObject majorObject)) ? string.Empty : majorObject.Path) + "<RoleID>" + base.ID + "</RoleID>";

	IObjectReference IMajorObject.ObjectReference => GetObjectReference();

	private new RoleBody Body => (RoleBody)base.Body;

	[Browsable(false)]
	[XmlArrayItem("Member", typeof(RoleMember))]
	[XmlArray]
	public RoleMemberCollection Members => Body.members;

	[Browsable(false)]
	[XmlArray(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	[XmlArrayItem(ElementName = "ExternalMember", Type = typeof(ExternalRoleMember), Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500")]
	public ExternalRoleMemberCollection ExternalMembers => Body.extMembers;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		ParentOrException.WriteRef(writer);
		writer.WriteElementString("RoleID", base.ID);
	}

	void IMajorObject.CreateBody()
	{
		CreateBodyInternal();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		return base.Parent == obj;
	}

	internal Role()
	{
	}

	internal Role(string name)
		: base(name)
	{
	}

	internal Role(string name, string id)
		: base(name, id)
	{
	}

	internal override IObjectReference GetObjectReference()
	{
		throw new NotImplementedException();
	}

	internal override Type GetBaseType()
	{
		return typeof(Role);
	}

	internal override void CreateBodyInternal()
	{
		body = new RoleBody(this);
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Role role))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		base.CopyTo(destination, forceBodyLoading);
		if (base.IsLoaded || forceBodyLoading)
		{
			Members.CopyTo(role.Members);
			ExternalMembers.CopyTo(role.ExternalMembers);
		}
	}
}
