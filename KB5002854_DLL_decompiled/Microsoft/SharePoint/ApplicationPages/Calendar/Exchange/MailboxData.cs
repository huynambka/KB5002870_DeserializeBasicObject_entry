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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class MailboxData
{
	private EmailAddress emailField;

	private MeetingAttendeeType attendeeTypeField;

	private bool excludeConflictsField;

	private bool excludeConflictsFieldSpecified;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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
