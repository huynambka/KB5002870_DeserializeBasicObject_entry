using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class SegmentOptions
{
	private SegmentPreference preferenceField;

	private bool calculateSegmentMapViewField;

	private bool calculateDirectionMapViewField;

	public SegmentPreference Preference
	{
		get
		{
			return preferenceField;
		}
		set
		{
			preferenceField = value;
		}
	}

	[DefaultValue(true)]
	public bool CalculateSegmentMapView
	{
		get
		{
			return calculateSegmentMapViewField;
		}
		set
		{
			calculateSegmentMapViewField = value;
		}
	}

	[DefaultValue(true)]
	public bool CalculateDirectionMapView
	{
		get
		{
			return calculateDirectionMapViewField;
		}
		set
		{
			calculateDirectionMapViewField = value;
		}
	}

	public SegmentOptions()
	{
		calculateSegmentMapViewField = true;
		calculateDirectionMapViewField = true;
	}
}
