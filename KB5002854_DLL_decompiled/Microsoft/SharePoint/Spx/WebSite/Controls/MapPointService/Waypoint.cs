using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Waypoint
{
	private Location locationField;

	private SnapType snapField;

	private string nameField;

	private Location calculatedLocationField;

	public Location Location
	{
		get
		{
			return locationField;
		}
		set
		{
			locationField = value;
		}
	}

	public SnapType Snap
	{
		get
		{
			return snapField;
		}
		set
		{
			snapField = value;
		}
	}

	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	public Location CalculatedLocation
	{
		get
		{
			return calculatedLocationField;
		}
		set
		{
			calculatedLocationField = value;
		}
	}
}
