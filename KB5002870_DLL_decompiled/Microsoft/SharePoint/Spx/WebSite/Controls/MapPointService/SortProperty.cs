using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class SortProperty
{
	private string propertyNameField;

	private SortDirection directionField;

	public string PropertyName
	{
		get
		{
			return propertyNameField;
		}
		set
		{
			propertyNameField = value;
		}
	}

	public SortDirection Direction
	{
		get
		{
			return directionField;
		}
		set
		{
			directionField = value;
		}
	}
}
