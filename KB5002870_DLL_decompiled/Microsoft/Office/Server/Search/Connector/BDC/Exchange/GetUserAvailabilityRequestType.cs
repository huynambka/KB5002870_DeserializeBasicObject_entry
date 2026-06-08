using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetUserAvailabilityRequestType : BaseRequestType
{
	private SerializableTimeZone timeZoneField;

	private MailboxData[] mailboxDataArrayField;

	private FreeBusyViewOptionsType freeBusyViewOptionsField;

	private SuggestionsViewOptionsType suggestionsViewOptionsField;

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public SerializableTimeZone TimeZone
	{
		get
		{
			return timeZoneField;
		}
		set
		{
			timeZoneField = value;
		}
	}

	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public MailboxData[] MailboxDataArray
	{
		get
		{
			return mailboxDataArrayField;
		}
		set
		{
			mailboxDataArrayField = value;
		}
	}

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public FreeBusyViewOptionsType FreeBusyViewOptions
	{
		get
		{
			return freeBusyViewOptionsField;
		}
		set
		{
			freeBusyViewOptionsField = value;
		}
	}

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public SuggestionsViewOptionsType SuggestionsViewOptions
	{
		get
		{
			return suggestionsViewOptionsField;
		}
		set
		{
			suggestionsViewOptionsField = value;
		}
	}
}
