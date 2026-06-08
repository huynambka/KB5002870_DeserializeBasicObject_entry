using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.Core;

[DesignerSerializer("Microsoft.DataWarehouse.Serialization.DesignXmlSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.DesignerComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[DesignerSerializer("Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", "Microsoft.DataWarehouse.Serialization.OnlineComponentSerializer, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("3E7DF179-D73A-4426-A560-759FA6BC0FC3")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
[XmlRoot("Assembly", Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class Assembly : MajorObject, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Server IMajorObject.ParentServer
	{
		get
		{
			if (base.Parent is IMajorObject majorObject)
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
			if (base.Parent is IMajorObject majorObject)
			{
				return majorObject.ParentDatabase;
			}
			return null;
		}
	}

	Type IMajorObject.BaseType => GetBaseType();

	string IMajorObject.Path => ((!(base.Parent is IMajorObject majorObject)) ? string.Empty : majorObject.Path) + "<AssemblyID>" + base.ID + "</AssemblyID>";

	IObjectReference IMajorObject.ObjectReference => GetObjectReference();

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		if (base.Parent is IMajorObject majorObject)
		{
			majorObject.WriteRef(writer);
		}
		writer.WriteElementString("AssemblyID", base.ID);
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
		if (base.Parent != obj && ((IMajorObject)this).ParentDatabase != obj)
		{
			return ((IMajorObject)this).ParentServer == obj;
		}
		return true;
	}

	internal override IObjectReference GetObjectReference()
	{
		throw new NotImplementedException();
	}

	internal override Type GetBaseType()
	{
		return typeof(Assembly);
	}

	internal override void CreateBodyInternal()
	{
		throw new InvalidOperationException();
	}

	internal Assembly()
	{
	}

	internal Assembly(string name)
		: base(name)
	{
	}

	internal Assembly(string name, string id)
		: base(name, id)
	{
	}
}
