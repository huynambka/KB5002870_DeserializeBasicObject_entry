using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class MapViewRepresentations
{
	private ViewByScale viewByScaleField;

	private ViewByHeightWidth viewByHeightWidthField;

	private ViewByBoundingRectangle viewByBoundingRectangleField;

	public ViewByScale ByScale
	{
		get
		{
			return viewByScaleField;
		}
		set
		{
			viewByScaleField = value;
		}
	}

	public ViewByHeightWidth ByHeightWidth
	{
		get
		{
			return viewByHeightWidthField;
		}
		set
		{
			viewByHeightWidthField = value;
		}
	}

	public ViewByBoundingRectangle ByBoundingRectangle
	{
		get
		{
			return viewByBoundingRectangleField;
		}
		set
		{
			viewByBoundingRectangleField = value;
		}
	}
}
