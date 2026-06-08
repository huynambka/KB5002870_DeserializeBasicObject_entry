using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class LatLong
{
	private double latitudeField;

	private double longitudeField;

	[DefaultValue(0)]
	public double Latitude
	{
		get
		{
			return latitudeField;
		}
		set
		{
			latitudeField = value;
		}
	}

	[DefaultValue(0)]
	public double Longitude
	{
		get
		{
			return longitudeField;
		}
		set
		{
			longitudeField = value;
		}
	}

	public LatLong()
	{
		latitudeField = 0.0;
		longitudeField = 0.0;
	}
}
