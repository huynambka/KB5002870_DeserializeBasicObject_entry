using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class ViewByBoundingLocations : MapView
{
	private Location[] locationsField;

	public Location[] Locations
	{
		get
		{
			return locationsField;
		}
		set
		{
			locationsField = value;
		}
	}
}
