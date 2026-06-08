using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPAlert
{
	private object filterField;

	private DictionaryEntry[] propertiesField;

	private string idField;

	private string titleField;

	private SPAlertType alertTypeField;

	private SPAlertEventType eventTypeField;

	private string alertTemplateNameField;

	private int userIdField;

	private string webIdField;

	private string listIdField;

	private string parentIdField;

	private int listItemIntIdField;

	private bool listItemIntIdFieldSpecified;

	private string docIdField;

	private string listUrlField;

	private string objectUrlField;

	private bool alwaysNotifyField;

	private SPAlertFrequency notifyFrequencyField;

	private DateTime notifyTimeField;

	private bool notifyTimeFieldSpecified;

	private SPAlertDeliveryChannels deliveryChannelField;

	private bool deliveryChannelFieldSpecified;

	private SPAlertStatus statusField;

	public object Filter
	{
		get
		{
			return filterField;
		}
		set
		{
			filterField = value;
		}
	}

	[XmlArrayItem("Property", IsNullable = false)]
	public DictionaryEntry[] Properties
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

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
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

	[XmlAttribute]
	public SPAlertType AlertType
	{
		get
		{
			return alertTypeField;
		}
		set
		{
			alertTypeField = value;
		}
	}

	[XmlAttribute]
	public SPAlertEventType EventType
	{
		get
		{
			return eventTypeField;
		}
		set
		{
			eventTypeField = value;
		}
	}

	[XmlAttribute]
	public string AlertTemplateName
	{
		get
		{
			return alertTemplateNameField;
		}
		set
		{
			alertTemplateNameField = value;
		}
	}

	[XmlAttribute]
	public int UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlAttribute]
	public string WebId
	{
		get
		{
			return webIdField;
		}
		set
		{
			webIdField = value;
		}
	}

	[XmlAttribute]
	public string ListId
	{
		get
		{
			return listIdField;
		}
		set
		{
			listIdField = value;
		}
	}

	[XmlAttribute]
	public string ParentId
	{
		get
		{
			return parentIdField;
		}
		set
		{
			parentIdField = value;
		}
	}

	[XmlAttribute]
	public int ListItemIntId
	{
		get
		{
			return listItemIntIdField;
		}
		set
		{
			listItemIntIdField = value;
		}
	}

	[XmlIgnore]
	public bool ListItemIntIdSpecified
	{
		get
		{
			return listItemIntIdFieldSpecified;
		}
		set
		{
			listItemIntIdFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string DocId
	{
		get
		{
			return docIdField;
		}
		set
		{
			docIdField = value;
		}
	}

	[XmlAttribute]
	public string ListUrl
	{
		get
		{
			return listUrlField;
		}
		set
		{
			listUrlField = value;
		}
	}

	[XmlAttribute]
	public string ObjectUrl
	{
		get
		{
			return objectUrlField;
		}
		set
		{
			objectUrlField = value;
		}
	}

	[XmlAttribute]
	public bool AlwaysNotify
	{
		get
		{
			return alwaysNotifyField;
		}
		set
		{
			alwaysNotifyField = value;
		}
	}

	[XmlAttribute]
	public SPAlertFrequency NotifyFrequency
	{
		get
		{
			return notifyFrequencyField;
		}
		set
		{
			notifyFrequencyField = value;
		}
	}

	[XmlAttribute]
	public DateTime NotifyTime
	{
		get
		{
			return notifyTimeField;
		}
		set
		{
			notifyTimeField = value;
		}
	}

	[XmlIgnore]
	public bool NotifyTimeSpecified
	{
		get
		{
			return notifyTimeFieldSpecified;
		}
		set
		{
			notifyTimeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPAlertDeliveryChannels DeliveryChannel
	{
		get
		{
			return deliveryChannelField;
		}
		set
		{
			deliveryChannelField = value;
		}
	}

	[XmlIgnore]
	public bool DeliveryChannelSpecified
	{
		get
		{
			return deliveryChannelFieldSpecified;
		}
		set
		{
			deliveryChannelFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPAlertStatus Status
	{
		get
		{
			return statusField;
		}
		set
		{
			statusField = value;
		}
	}
}
