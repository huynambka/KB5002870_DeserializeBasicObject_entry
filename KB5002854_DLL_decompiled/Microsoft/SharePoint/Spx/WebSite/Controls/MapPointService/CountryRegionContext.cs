using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class CountryRegionContext
{
	private int entityIDField;

	private string iso2Field;

	[DefaultValue(0)]
	public int EntityID
	{
		get
		{
			return entityIDField;
		}
		set
		{
			entityIDField = value;
		}
	}

	public string Iso2
	{
		get
		{
			return iso2Field;
		}
		set
		{
			iso2Field = value;
		}
	}

	public CountryRegionContext()
	{
		entityIDField = 0;
	}
}
