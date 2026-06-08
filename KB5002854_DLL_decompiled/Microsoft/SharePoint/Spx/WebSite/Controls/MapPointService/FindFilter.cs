using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class FindFilter
{
	private string entityTypeNameField;

	private string[] propertyNamesField;

	private WhereClause whereClauseField;

	private SortProperty[] sortPropertiesField;

	private FilterExpression expressionField;

	public string EntityTypeName
	{
		get
		{
			return entityTypeNameField;
		}
		set
		{
			entityTypeNameField = value;
		}
	}

	public string[] PropertyNames
	{
		get
		{
			return propertyNamesField;
		}
		set
		{
			propertyNamesField = value;
		}
	}

	public WhereClause WhereClause
	{
		get
		{
			return whereClauseField;
		}
		set
		{
			whereClauseField = value;
		}
	}

	public SortProperty[] SortProperties
	{
		get
		{
			return sortPropertiesField;
		}
		set
		{
			sortPropertiesField = value;
		}
	}

	public FilterExpression Expression
	{
		get
		{
			return expressionField;
		}
		set
		{
			expressionField = value;
		}
	}
}
