using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindPolygonSpecification
{
	private string dataSourceNameField;

	private FindFilter filterField;

	private FindOptions optionsField;

	private SpatialFilter spatialFilterField;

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

	public FindFilter Filter
	{
		get
		{
			return filterField;
		}
		set
		{
			filterField = value;
		}
	}

	public FindOptions Options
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

	public SpatialFilter SpatialFilter
	{
		get
		{
			return spatialFilterField;
		}
		set
		{
			spatialFilterField = value;
		}
	}
}
