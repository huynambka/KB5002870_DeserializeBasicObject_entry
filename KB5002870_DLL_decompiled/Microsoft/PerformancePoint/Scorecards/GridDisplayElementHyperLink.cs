using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridDisplayElementHyperLink : GridDisplayElement
{
	private string linkUrl;

	[XmlAttribute]
	public string LinkUrl
	{
		get
		{
			return linkUrl;
		}
		set
		{
			linkUrl = value;
		}
	}

	public GridDisplayElementHyperLink()
	{
	}

	public GridDisplayElementHyperLink(GridDisplayElementHyperLink template)
		: base(template)
	{
		if (template != null)
		{
			linkUrl = template.linkUrl;
		}
	}
}
