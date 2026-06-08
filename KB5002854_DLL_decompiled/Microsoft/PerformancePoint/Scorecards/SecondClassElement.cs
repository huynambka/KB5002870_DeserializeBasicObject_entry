using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public abstract class SecondClassElement : Element
{
	private Guid guid = Guid.Empty;

	[XmlAttribute]
	public override Guid Guid
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is SecondClassElement secondClassElement)
		{
			guid = secondClassElement.Guid;
		}
	}
}
