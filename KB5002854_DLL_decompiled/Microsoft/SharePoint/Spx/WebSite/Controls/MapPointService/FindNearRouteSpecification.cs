using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindNearRouteSpecification
{
	private string dataSourceNameField;

	private double distanceField;

	private FindFilter filterField;

	private FindOptions optionsField;

	private Route routeField;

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

	public double Distance
	{
		get
		{
			return distanceField;
		}
		set
		{
			distanceField = value;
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
}
