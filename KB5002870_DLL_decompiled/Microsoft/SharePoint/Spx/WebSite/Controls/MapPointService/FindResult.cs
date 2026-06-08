using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindResult
{
	private double scoreField;

	private Location foundLocationField;

	public double Score
	{
		get
		{
			return scoreField;
		}
		set
		{
			scoreField = value;
		}
	}

	public Location FoundLocation
	{
		get
		{
			return foundLocationField;
		}
		set
		{
			foundLocationField = value;
		}
	}
}
