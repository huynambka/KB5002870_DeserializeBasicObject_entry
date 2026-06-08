using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class MapOptions
{
	private RouteHighlightColor routeHighlightColorField;

	private RouteHighlightColor constructionDelayHighlightColorField;

	private RouteHighlightColor constructionClosureHighlightColorField;

	private MapFontSize fontSizeField;

	private ImageFormat formatField;

	private bool isOverviewMapField;

	private MapReturnType returnTypeField;

	private double panHorizontalField;

	private double panVerticalField;

	private MapStyle styleField;

	private double zoomField;

	private bool preventIconCollisionsField;

	public RouteHighlightColor RouteHighlightColor
	{
		get
		{
			return routeHighlightColorField;
		}
		set
		{
			routeHighlightColorField = value;
		}
	}

	public RouteHighlightColor ConstructionDelayHighlightColor
	{
		get
		{
			return constructionDelayHighlightColorField;
		}
		set
		{
			constructionDelayHighlightColorField = value;
		}
	}

	public RouteHighlightColor ConstructionClosureHighlightColor
	{
		get
		{
			return constructionClosureHighlightColorField;
		}
		set
		{
			constructionClosureHighlightColorField = value;
		}
	}

	[DefaultValue(MapFontSize.Smaller)]
	public MapFontSize FontSize
	{
		get
		{
			return fontSizeField;
		}
		set
		{
			fontSizeField = value;
		}
	}

	public ImageFormat Format
	{
		get
		{
			return formatField;
		}
		set
		{
			formatField = value;
		}
	}

	[DefaultValue(false)]
	public bool IsOverviewMap
	{
		get
		{
			return isOverviewMapField;
		}
		set
		{
			isOverviewMapField = value;
		}
	}

	[DefaultValue(MapReturnType.ReturnImage)]
	public MapReturnType ReturnType
	{
		get
		{
			return returnTypeField;
		}
		set
		{
			returnTypeField = value;
		}
	}

	public double PanHorizontal
	{
		get
		{
			return panHorizontalField;
		}
		set
		{
			panHorizontalField = value;
		}
	}

	public double PanVertical
	{
		get
		{
			return panVerticalField;
		}
		set
		{
			panVerticalField = value;
		}
	}

	public MapStyle Style
	{
		get
		{
			return styleField;
		}
		set
		{
			styleField = value;
		}
	}

	[DefaultValue(1)]
	public double Zoom
	{
		get
		{
			return zoomField;
		}
		set
		{
			zoomField = value;
		}
	}

	[DefaultValue(false)]
	public bool PreventIconCollisions
	{
		get
		{
			return preventIconCollisionsField;
		}
		set
		{
			preventIconCollisionsField = value;
		}
	}

	public MapOptions()
	{
		fontSizeField = MapFontSize.Smaller;
		isOverviewMapField = false;
		returnTypeField = MapReturnType.ReturnImage;
		zoomField = 1.0;
		preventIconCollisionsField = false;
	}
}
