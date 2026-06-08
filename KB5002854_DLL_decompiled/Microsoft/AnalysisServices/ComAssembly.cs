using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("EB79D51C-7F27-46f6-A089-43DD46C6D6F3")]
public sealed class ComAssembly : Assembly, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private ComAssemblyBody Body => (ComAssemblyBody)(object)((MajorObject)this).Body;

	[LocalizedDescription("PropertyDescription_ComAssembly_Source")]
	[XmlElement(IsNullable = false)]
	public string Source
	{
		get
		{
			return Body.source;
		}
		set
		{
			Body.source = value;
		}
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).CreateBodyInternal();
	}

	internal override void CreateBodyInternal()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new ComAssemblyBody(this);
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new ComAssembly();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is ComAssembly comAssembly))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		base.CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			comAssembly.Source = Source;
		}
	}

	public ComAssembly()
	{
	}

	public ComAssembly(string name)
		: base(name)
	{
	}

	public ComAssembly(string name, string id)
		: base(name, id)
	{
	}

	public ComAssembly CopyTo(ComAssembly obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public override Assembly Clone()
	{
		return CopyTo(new ComAssembly());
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
