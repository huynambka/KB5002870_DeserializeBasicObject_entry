using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("5F977A7C-9B76-4f84-87F4-82F7A7A0D49D")]
public sealed class Group : ICloneable
{
	private string name;

	private StringCollection members = new StringCollection();

	[XmlElement(IsNullable = false)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[XmlArrayItem("Member")]
	[XmlArray]
	public StringCollection Members => members;

	object ICloneable.Clone()
	{
		return Clone();
	}

	public Group CopyTo(Group obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		obj.Name = Name;
		Utils.Copy(Members, obj.Members);
		return obj;
	}

	public Group Clone()
	{
		return CopyTo(new Group());
	}
}
