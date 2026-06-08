using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType("ReportMessage")]
public sealed class ReportMessage
{
	private string title;

	private DateTime time;

	private MessageSeverity severity;

	private string description;

	private string recommendation;

	private string objectName;

	private string phase;

	[XmlAttribute(AttributeName = "Title")]
	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	[XmlAttribute(AttributeName = "Time")]
	public DateTime Time
	{
		get
		{
			return time;
		}
		set
		{
			time = value;
		}
	}

	[XmlAttribute(AttributeName = "Severity")]
	public MessageSeverity Severity
	{
		get
		{
			return severity;
		}
		set
		{
			severity = value;
		}
	}

	[XmlAttribute(AttributeName = "Description")]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[XmlAttribute(AttributeName = "Recommendation")]
	public string Recommendation
	{
		get
		{
			return recommendation;
		}
		set
		{
			recommendation = value;
		}
	}

	[XmlAttribute(AttributeName = "ObjectName")]
	public string ObjectName
	{
		get
		{
			return objectName;
		}
		set
		{
			objectName = value;
		}
	}

	[XmlAttribute(AttributeName = "Phase")]
	public string Phase
	{
		get
		{
			return phase;
		}
		set
		{
			phase = value;
		}
	}

	public ReportMessage()
	{
		time = DateTime.UtcNow;
	}

	public ReportMessage(string title, MessageSeverity severity, string phase, string description, string recommendation, string objectName)
	{
		time = DateTime.UtcNow;
		this.title = title;
		this.severity = severity;
		this.phase = phase;
		this.description = description;
		this.recommendation = recommendation;
		this.objectName = objectName;
	}
}
