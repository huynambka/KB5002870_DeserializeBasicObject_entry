using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class RouteSpecification
{
	private SegmentSpecification[] segmentsField;

	private RouteResultMask resultMaskField;

	private string dataSourceNameField;

	private DriverProfile driverProfileField;

	public SegmentSpecification[] Segments
	{
		get
		{
			return segmentsField;
		}
		set
		{
			segmentsField = value;
		}
	}

	public RouteResultMask ResultMask
	{
		get
		{
			return resultMaskField;
		}
		set
		{
			resultMaskField = value;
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

	public DriverProfile DriverProfile
	{
		get
		{
			return driverProfileField;
		}
		set
		{
			driverProfileField = value;
		}
	}
}
