using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class FriendlyUrl
{
	private string serverRelativeUrlField;

	private string hostNameField;

	private DateTime lastModifiedField;

	private DateTime lastUpdatedField;

	private string titleField;

	private string seoPropertyNameField;

	private string seoPropertyTitleField;

	private string seoPropertyBrowserTitleField;

	private string seoPropertyDescriptionField;

	private string seoPropertyKeywordsField;

	private string seoPropertyPriorityField;

	private string seoPropertyChangeFrequencyField;

	private string seoPropertyInternetSearchEngineInclusionField;

	private string nameField;

	private string pathField;

	private byte[] securityDescriptorField;

	private string customPropertyField;

	private string searchUrlField;

	private Property[] otherPropertiesField;

	private ChangeType typeOfChangeField;

	private string uniqueIdField;

	public string ServerRelativeUrl
	{
		get
		{
			return serverRelativeUrlField;
		}
		set
		{
			serverRelativeUrlField = value;
		}
	}

	public string HostName
	{
		get
		{
			return hostNameField;
		}
		set
		{
			hostNameField = value;
		}
	}

	public DateTime LastModified
	{
		get
		{
			return lastModifiedField;
		}
		set
		{
			lastModifiedField = value;
		}
	}

	public DateTime LastUpdated
	{
		get
		{
			return lastUpdatedField;
		}
		set
		{
			lastUpdatedField = value;
		}
	}

	public string Title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	public string SeoPropertyName
	{
		get
		{
			return seoPropertyNameField;
		}
		set
		{
			seoPropertyNameField = value;
		}
	}

	public string SeoPropertyTitle
	{
		get
		{
			return seoPropertyTitleField;
		}
		set
		{
			seoPropertyTitleField = value;
		}
	}

	public string SeoPropertyBrowserTitle
	{
		get
		{
			return seoPropertyBrowserTitleField;
		}
		set
		{
			seoPropertyBrowserTitleField = value;
		}
	}

	public string SeoPropertyDescription
	{
		get
		{
			return seoPropertyDescriptionField;
		}
		set
		{
			seoPropertyDescriptionField = value;
		}
	}

	public string SeoPropertyKeywords
	{
		get
		{
			return seoPropertyKeywordsField;
		}
		set
		{
			seoPropertyKeywordsField = value;
		}
	}

	public string SeoPropertyPriority
	{
		get
		{
			return seoPropertyPriorityField;
		}
		set
		{
			seoPropertyPriorityField = value;
		}
	}

	public string SeoPropertyChangeFrequency
	{
		get
		{
			return seoPropertyChangeFrequencyField;
		}
		set
		{
			seoPropertyChangeFrequencyField = value;
		}
	}

	public string SeoPropertyInternetSearchEngineInclusion
	{
		get
		{
			return seoPropertyInternetSearchEngineInclusionField;
		}
		set
		{
			seoPropertyInternetSearchEngineInclusionField = value;
		}
	}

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

	public string Path
	{
		get
		{
			return pathField;
		}
		set
		{
			pathField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] SecurityDescriptor
	{
		get
		{
			return securityDescriptorField;
		}
		set
		{
			securityDescriptorField = value;
		}
	}

	public string CustomProperty
	{
		get
		{
			return customPropertyField;
		}
		set
		{
			customPropertyField = value;
		}
	}

	public string SearchUrl
	{
		get
		{
			return searchUrlField;
		}
		set
		{
			searchUrlField = value;
		}
	}

	[XmlArrayItem(IsNullable = false)]
	public Property[] OtherProperties
	{
		get
		{
			return otherPropertiesField;
		}
		set
		{
			otherPropertiesField = value;
		}
	}

	public ChangeType TypeOfChange
	{
		get
		{
			return typeOfChangeField;
		}
		set
		{
			typeOfChangeField = value;
		}
	}

	public string UniqueId
	{
		get
		{
			return uniqueIdField;
		}
		set
		{
			uniqueIdField = value;
		}
	}
}
