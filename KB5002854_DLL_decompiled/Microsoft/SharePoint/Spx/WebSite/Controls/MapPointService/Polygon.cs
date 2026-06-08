using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class Polygon
{
	private string dataSourceNameField;

	private int entityIDField;

	private ElementColor borderColorField;

	private ElementColor fillColorField;

	private string labelField;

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

	public ElementColor BorderColor
	{
		get
		{
			return borderColorField;
		}
		set
		{
			borderColorField = value;
		}
	}

	public ElementColor FillColor
	{
		get
		{
			return fillColorField;
		}
		set
		{
			fillColorField = value;
		}
	}

	public string Label
	{
		get
		{
			return labelField;
		}
		set
		{
			labelField = value;
		}
	}
}
