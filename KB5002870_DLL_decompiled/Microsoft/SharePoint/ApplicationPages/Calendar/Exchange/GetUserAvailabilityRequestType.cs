using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetUserAvailabilityRequestType : BaseRequestType
{
	private SerializableTimeZone timeZoneField;

	private MailboxData[] mailboxDataArrayField;

	private FreeBusyViewOptionsType freeBusyViewOptionsField;

	private SuggestionsViewOptionsType suggestionsViewOptionsField;

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 0)]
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

	[XmlArray(Order = 1)]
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

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 2)]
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

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 3)]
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
