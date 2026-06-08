using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindAddressSpecification
{
	private string dataSourceNameField;

	private Address inputAddressField;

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

	public Address InputAddress
	{
		get
		{
			return inputAddressField;
		}
		set
		{
			inputAddressField = value;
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
