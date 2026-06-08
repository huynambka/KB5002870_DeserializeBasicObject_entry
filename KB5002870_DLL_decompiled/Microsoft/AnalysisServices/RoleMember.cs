using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("557892C9-D64E-4db1-961B-5942124B4906")]
public class RoleMember : ICloneable
{
	private string name;

	private string sid;

	[XmlElement(IsNullable = false)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = Utils.Trim(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string Sid
	{
		get
		{
			return sid;
		}
		set
		{
			sid = Utils.Trim(value);
		}
	}

	public RoleMember()
	{
	}

	public RoleMember(string name)
	{
		Name = name;
	}

	public RoleMember(string name, string sid)
	{
		Name = name;
		Sid = sid;
	}

	object ICloneable.Clone()
	{
		return new RoleMember(name, sid);
	}

	public RoleMember CopyTo(RoleMember obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.Name = Name;
		obj.Sid = Sid;
		return obj;
	}

	public RoleMember Clone()
	{
		return new RoleMember(name, sid);
	}
}
