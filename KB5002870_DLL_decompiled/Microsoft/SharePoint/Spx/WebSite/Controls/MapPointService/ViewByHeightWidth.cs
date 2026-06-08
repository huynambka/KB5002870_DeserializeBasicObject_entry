using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class ViewByHeightWidth : MapView
{
	private double heightField;

	private double widthField;

	private LatLong centerPointField;

	[DefaultValue(0)]
	public double Height
	{
		get
		{
			return heightField;
		}
		set
		{
			heightField = value;
		}
	}

	[DefaultValue(0)]
	public double Width
	{
		get
		{
			return widthField;
		}
		set
		{
			widthField = value;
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

	public ViewByHeightWidth()
	{
		heightField = 0.0;
		widthField = 0.0;
	}
}
