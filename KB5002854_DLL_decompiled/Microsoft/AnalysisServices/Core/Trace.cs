using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.Core;

[Guid("D56131F6-EE90-4B3D-8B6D-9D6EF2E37AB0")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class Trace : MajorObject, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	internal Server ParentOrException
	{
		get
		{
			IModelComponent parent = base.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException(this, typeof(Server));
			}
			return (Server)parent;
		}
	}

	internal Server ParentOrNull => (Server)base.Parent;

	[Browsable(false)]
	[XmlIgnore]
	public new Server Parent => ParentOrNull;

	Database IMajorObject.ParentDatabase => null;

	Server IMajorObject.ParentServer => Parent;

	Type IMajorObject.BaseType => GetBaseType();

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<TraceID>" + base.ID + "</TraceID>";
		}
	}

	IObjectReference IMajorObject.ObjectReference => GetObjectReference();

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		writer.WriteElementString("TraceID", base.ID);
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
		return Parent == obj;
	}

	internal override Type GetBaseType()
	{
		return typeof(Trace);
	}

	internal override void CreateBodyInternal()
	{
		body = new TraceBody(this);
	}

	internal Trace()
	{
	}

	internal Trace(string name, string id)
		: base(name, id)
	{
	}
}
