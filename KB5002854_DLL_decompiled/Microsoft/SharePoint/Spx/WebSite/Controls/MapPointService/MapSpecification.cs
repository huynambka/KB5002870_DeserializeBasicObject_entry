using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class MapSpecification
{
	private Polygon[] polygonsField;

	private string dataSourceNameField;

	private int[] highlightedEntityIDsField;

	private string[] hideEntityTypesField;

	private MapOptions optionsField;

	private Pushpin[] pushpinsField;

	private Route routeField;

	private MapView[] viewsField;

	public Polygon[] Polygons
	{
		get
		{
			return polygonsField;
		}
		set
		{
			polygonsField = value;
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

	public int[] HighlightedEntityIDs
	{
		get
		{
			return highlightedEntityIDsField;
		}
		set
		{
			highlightedEntityIDsField = value;
		}
	}

	public string[] HideEntityTypes
	{
		get
		{
			return hideEntityTypesField;
		}
		set
		{
			hideEntityTypesField = value;
		}
	}

	public MapOptions Options
	{
		get
		{
			return optionsField;
		}
		set
		{
			optionsField = value;
		}
	}

	public Pushpin[] Pushpins
	{
		get
		{
			return pushpinsField;
		}
		set
		{
			pushpinsField = value;
		}
	}

	public Route Route
	{
		get
		{
			return routeField;
		}
		set
		{
			routeField = value;
		}
	}

	public MapView[] Views
	{
		get
		{
			return viewsField;
		}
		set
		{
			viewsField = value;
		}
	}
}
