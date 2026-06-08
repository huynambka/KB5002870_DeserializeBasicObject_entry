using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindSpecification
{
	private string dataSourceNameField;

	private string inputPlaceField;

	private string[] entityTypeNamesField;

	private FindOptions optionsField;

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

	public string InputPlace
	{
		get
		{
			return inputPlaceField;
		}
		set
		{
			inputPlaceField = value;
		}
	}

	public string[] EntityTypeNames
	{
		get
		{
			return entityTypeNamesField;
		}
		set
		{
			entityTypeNamesField = value;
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
}
