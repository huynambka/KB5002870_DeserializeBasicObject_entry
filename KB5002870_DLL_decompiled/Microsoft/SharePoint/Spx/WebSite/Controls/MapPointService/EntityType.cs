using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://s.mappoint.net/mappoint-30/")]
public class EntityType
{
	private string nameField;

	private string displayNameField;

	private string parentNameField;

	private string definitionField;

	private EntityProperty[] propertiesField;

	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	public string ParentName
	{
		get
		{
			return parentNameField;
		}
		set
		{
			parentNameField = value;
		}
	}

	public string Definition
	{
		get
		{
			return definitionField;
		}
		set
		{
			definitionField = value;
		}
	}

	[XmlArrayItem("Property")]
	public EntityProperty[] Properties
	{
		get
		{
			return propertiesField;
		}
		set
		{
			propertiesField = value;
		}
	}
}
