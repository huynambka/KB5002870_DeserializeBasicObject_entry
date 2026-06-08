using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindRange
{
	private int startIndexField;

	private int countField;

	[DefaultValue(0)]
	public int StartIndex
	{
		get
		{
			return startIndexField;
		}
		set
		{
			startIndexField = value;
		}
	}

	[DefaultValue(25)]
	public int Count
	{
		get
		{
			return countField;
		}
		set
		{
			countField = value;
		}
	}

	public FindRange()
	{
		startIndexField = 0;
		countField = 25;
	}
}
