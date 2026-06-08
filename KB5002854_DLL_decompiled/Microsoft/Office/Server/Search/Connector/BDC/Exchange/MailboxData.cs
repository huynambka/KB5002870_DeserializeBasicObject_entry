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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class MailboxData
{
	private EmailAddress emailField;

	private MeetingAttendeeType attendeeTypeField;

	private bool excludeConflictsField;

	private bool excludeConflictsFieldSpecified;

	public EmailAddress Email
	{
		get
		{
			return emailField;
		}
		set
		{
			emailField = value;
		}
	}

	public MeetingAttendeeType AttendeeType
	{
		get
		{
			return attendeeTypeField;
		}
		set
		{
			attendeeTypeField = value;
		}
	}

	public bool ExcludeConflicts
	{
		get
		{
			return excludeConflictsField;
		}
		set
		{
			excludeConflictsField = value;
		}
	}

	[XmlIgnore]
	public bool ExcludeConflictsSpecified
	{
		get
		{
			return excludeConflictsFieldSpecified;
		}
		set
		{
			excludeConflictsFieldSpecified = value;
		}
	}
}
