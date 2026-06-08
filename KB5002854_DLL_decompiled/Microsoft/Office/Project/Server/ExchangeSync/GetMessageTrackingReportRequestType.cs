using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetMessageTrackingReportRequestType : BaseRequestType
{
	private MessageTrackingScopeType scopeField;

	private MessageTrackingReportTemplateType reportTemplateField;

	private EmailAddressType recipientFilterField;

	private string messageTrackingReportIdField;

	private bool returnQueueEventsField;

	private bool returnQueueEventsFieldSpecified;

	private string diagnosticsLevelField;

	public MessageTrackingScopeType Scope
	{
		get
		{
			return scopeField;
		}
		set
		{
			scopeField = value;
		}
	}

	public MessageTrackingReportTemplateType ReportTemplate
	{
		get
		{
			return reportTemplateField;
		}
		set
		{
			reportTemplateField = value;
		}
	}

	public EmailAddressType RecipientFilter
	{
		get
		{
			return recipientFilterField;
		}
		set
		{
			recipientFilterField = value;
		}
	}

	public string MessageTrackingReportId
	{
		get
		{
			return messageTrackingReportIdField;
		}
		set
		{
			messageTrackingReportIdField = value;
		}
	}

	public bool ReturnQueueEvents
	{
		get
		{
			return returnQueueEventsField;
		}
		set
		{
			returnQueueEventsField = value;
		}
	}

	[XmlIgnore]
	public bool ReturnQueueEventsSpecified
	{
		get
		{
			return returnQueueEventsFieldSpecified;
		}
		set
		{
			returnQueueEventsFieldSpecified = value;
		}
	}

	public string DiagnosticsLevel
	{
		get
		{
			return diagnosticsLevelField;
		}
		set
		{
			diagnosticsLevelField = value;
		}
	}
}
