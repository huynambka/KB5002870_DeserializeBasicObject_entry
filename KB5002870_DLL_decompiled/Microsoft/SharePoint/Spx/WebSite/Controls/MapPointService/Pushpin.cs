using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Pushpin
{
	private string iconDataSourceField;

	private string iconNameField;

	private string labelField;

	private LatLong latLongField;

	private string pinIDField;

	private PixelCoord pixelField;

	private bool returnsHotAreaField;

	private bool labelNearbyRoadsField;

	public string IconDataSource
	{
		get
		{
			return iconDataSourceField;
		}
		set
		{
			iconDataSourceField = value;
		}
	}

	public string IconName
	{
		get
		{
			return iconNameField;
		}
		set
		{
			iconNameField = value;
		}
	}

	public string Label
	{
		get
		{
			return labelField;
		}
		set
		{
			labelField = value;
		}
	}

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

	public string PinID
	{
		get
		{
			return pinIDField;
		}
		set
		{
			pinIDField = value;
		}
	}

	public PixelCoord Pixel
	{
		get
		{
			return pixelField;
		}
		set
		{
			pixelField = value;
		}
	}

	public bool ReturnsHotArea
	{
		get
		{
			return returnsHotAreaField;
		}
		set
		{
			returnsHotAreaField = value;
		}
	}

	public bool LabelNearbyRoads
	{
		get
		{
			return labelNearbyRoadsField;
		}
		set
		{
			labelNearbyRoadsField = value;
		}
	}
}
