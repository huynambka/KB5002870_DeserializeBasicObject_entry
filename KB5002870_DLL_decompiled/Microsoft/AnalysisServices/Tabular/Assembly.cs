using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("8EF950A1-B9A6-4d80-9891-7DB638615A2D")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
[XmlInclude(typeof(ClrAssembly))]
[XmlInclude(typeof(ComAssembly))]
[XmlRoot("Assembly", Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class Assembly : Assembly, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Server IMajorObject.ParentServer
	{
		get
		{
			if (((ModelComponent)this).Parent is IMajorObject majorObject)
			{
				return majorObject.ParentServer;
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase
	{
		get
		{
			if (((ModelComponent)this).Parent is IMajorObject majorObject)
			{
				return majorObject.ParentDatabase;
			}
			return null;
		}
	}

	Type IMajorObject.BaseType => typeof(Assembly);

	string IMajorObject.Path => ((!(((ModelComponent)this).Parent is IMajorObject majorObject)) ? string.Empty : majorObject.Path) + "<AssemblyID>" + ((NamedComponent)this).ID + "</AssemblyID>";

	ObjectReference IMajorObject.ObjectReference
	{
		get
		{
			IMajorObject majorObject = ((ModelComponent)this).Parent as IMajorObject;
			if (majorObject is Server)
			{
				ObjectReference objectReference = new ObjectReference();
				objectReference.AssemblyID = ((NamedComponent)this).ID;
				return objectReference;
			}
			ObjectReference objectReference2 = majorObject.ObjectReference;
			if (objectReference2 != null)
			{
				objectReference2.AssemblyID = ((NamedComponent)this).ID;
				return objectReference2;
			}
			return null;
		}
	}

	Server IMajorObject.ParentServer
	{
		get
		{
			if (((ModelComponent)this).Parent is IMajorObject majorObject)
			{
				return (Server)(object)majorObject.ParentServer;
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase
	{
		get
		{
			if (((ModelComponent)this).Parent is IMajorObject majorObject)
			{
				return (Database)(object)majorObject.ParentDatabase;
			}
			return null;
		}
	}

	Type IMajorObject.BaseType => typeof(Assembly);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => ((MajorObject)this).GetObjectReference();

	private AssemblyBody Body => (AssemblyBody)(object)((MajorObject)this).Body;

	[LocalizedDescription("PropertyDescription_Assembly_ImpersonationInfo")]
	[XmlElement(IsNullable = false)]
	public ImpersonationInfo ImpersonationInfo
	{
		get
		{
			return Body.impersonationInfo;
		}
		set
		{
			Body.impersonationInfo = value;
		}
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		if (((ModelComponent)this).Parent is IMajorObject majorObject)
		{
			majorObject.WriteRef(writer);
		}
		writer.WriteElementString("AssemblyID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		throw new InvalidOperationException();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (((ModelComponent)this).Parent != obj && ((IMajorObject)this).ParentDatabase != obj)
		{
			return ((IMajorObject)this).ParentServer == obj;
		}
		return true;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).CreateBodyInternal();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	internal override IObjectReference GetObjectReference()
	{
		IMajorObject majorObject = ((ModelComponent)this).Parent as IMajorObject;
		if (majorObject is Server)
		{
			ObjectReference objectReference = new ObjectReference();
			objectReference.AssemblyID = ((NamedComponent)this).ID;
			return (IObjectReference)(object)objectReference;
		}
		ObjectReference objectReference2 = majorObject.ObjectReference;
		if (objectReference2 != null)
		{
			objectReference2.AssemblyID = ((NamedComponent)this).ID;
			return (IObjectReference)(object)objectReference2;
		}
		return null;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Assembly assembly))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			assembly.ImpersonationInfo = ((ImpersonationInfo == null) ? null : ImpersonationInfo.Clone());
		}
	}

	protected Assembly()
	{
	}

	protected Assembly(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	protected Assembly(string name, string id)
		: base(name, id)
	{
	}

	public Assembly CopyTo(Assembly obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public abstract Assembly Clone();
}
