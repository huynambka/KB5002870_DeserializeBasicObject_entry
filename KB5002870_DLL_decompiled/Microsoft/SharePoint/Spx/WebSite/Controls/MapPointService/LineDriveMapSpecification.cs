using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class LineDriveMapSpecification
{
	private Route routeField;

	private LineDriveMapOptions optionsField;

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

	public LineDriveMapOptions Options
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
}
