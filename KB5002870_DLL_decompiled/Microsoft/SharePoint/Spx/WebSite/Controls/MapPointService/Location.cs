using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Location
{
	private LatLong latLongField;

	private Entity entityField;

	private Address addressField;

	private MapViewRepresentations bestMapViewField;

	private string dataSourceNameField;

	public LatLong LatLong
	{
		get
		{
			return latLongField;
		}
		set
		{
			latLongField = value;
		}
	}

	public Entity Entity
	{
		get
		{
			return entityField;
		}
		set
		{
			entityField = value;
		}
	}

	public Address Address
	{
		get
		{
			return addressField;
		}
		set
		{
			addressField = value;
		}
	}

	public MapViewRepresentations BestMapView
	{
		get
		{
			return bestMapViewField;
		}
		set
		{
			bestMapViewField = value;
		}
	}

	public string DataSourceName
	{
		get
		{
			return dataSourceNameField;
		}
		set
		{
			dataSourceNameField = value;
		}
	}
}
