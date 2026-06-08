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
public class PublishingObjectStatus
{
	private PublishingObjectType objectTypeField;

	private string urlField;

	private string publishingUrlField;

	private string pathNameField;

	private string descriptionField;

	private decimal lastMajorVersionField;

	private DateTime lastMajorModifiedTimeField;

	private decimal lastMinorVersionField;

	private DateTime lastMinorModifiedTimeField;

	private DateTime scheduledStartTimeField;

	private DateTime scheduledEndTimeField;

	private SPModerationStatusType moderationStatusField;

	public PublishingObjectType ObjectType
	{
		get
		{
			return objectTypeField;
		}
		set
		{
			objectTypeField = value;
		}
	}

	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

	public string PublishingUrl
	{
		get
		{
			return publishingUrlField;
		}
		set
		{
			publishingUrlField = value;
		}
	}

	public string PathName
	{
		get
		{
			return pathNameField;
		}
		set
		{
			pathNameField = value;
		}
	}

	public string Description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	public decimal LastMajorVersion
	{
		get
		{
			return lastMajorVersionField;
		}
		set
		{
			lastMajorVersionField = value;
		}
	}

	public DateTime LastMajorModifiedTime
	{
		get
		{
			return lastMajorModifiedTimeField;
		}
		set
		{
			lastMajorModifiedTimeField = value;
		}
	}

	public decimal LastMinorVersion
	{
		get
		{
			return lastMinorVersionField;
		}
		set
		{
			lastMinorVersionField = value;
		}
	}

	public DateTime LastMinorModifiedTime
	{
		get
		{
			return lastMinorModifiedTimeField;
		}
		set
		{
			lastMinorModifiedTimeField = value;
		}
	}

	public DateTime ScheduledStartTime
	{
		get
		{
			return scheduledStartTimeField;
		}
		set
		{
			scheduledStartTimeField = value;
		}
	}

	public DateTime ScheduledEndTime
	{
		get
		{
			return scheduledEndTimeField;
		}
		set
		{
			scheduledEndTimeField = value;
		}
	}

	public SPModerationStatusType ModerationStatus
	{
		get
		{
			return moderationStatusField;
		}
		set
		{
			moderationStatusField = value;
		}
	}
}
