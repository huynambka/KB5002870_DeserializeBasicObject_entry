using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class ViewByScale : MapView
{
	private double mapScaleField;

	private LatLong centerPointField;

	[DefaultValue(0)]
	public double MapScale
	{
		get
		{
			return mapScaleField;
		}
		set
		{
			mapScaleField = value;
		}
	}

	public LatLong CenterPoint
	{
		get
		{
			return centerPointField;
		}
		set
		{
			centerPointField = value;
		}
	}

	public ViewByScale()
	{
		mapScaleField = 0.0;
	}
}
