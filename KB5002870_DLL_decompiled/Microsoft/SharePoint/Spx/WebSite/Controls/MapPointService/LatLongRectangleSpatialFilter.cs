using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class LatLongRectangleSpatialFilter : SpatialFilter
{
	private LatLongRectangle boundingRectangleField;

	private SpatialRelation polygonRectangleRelationField;

	public LatLongRectangle BoundingRectangle
	{
		get
		{
			return boundingRectangleField;
		}
		set
		{
			boundingRectangleField = value;
		}
	}

	public SpatialRelation PolygonRectangleRelation
	{
		get
		{
			return polygonRectangleRelationField;
		}
		set
		{
			polygonRectangleRelationField = value;
		}
	}
}
