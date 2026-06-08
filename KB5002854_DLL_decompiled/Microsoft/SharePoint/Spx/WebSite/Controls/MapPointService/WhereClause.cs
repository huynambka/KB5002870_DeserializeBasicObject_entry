using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class WhereClause
{
	private EntityPropertyValue[] searchPropertiesField;

	private SearchOperatorFlag searchOperatorField;

	[XmlArrayItem("Property")]
	public EntityPropertyValue[] SearchProperties
	{
		get
		{
			return searchPropertiesField;
		}
		set
		{
			searchPropertiesField = value;
		}
	}

	public SearchOperatorFlag SearchOperator
	{
		get
		{
			return searchOperatorField;
		}
		set
		{
			searchOperatorField = value;
		}
	}
}
