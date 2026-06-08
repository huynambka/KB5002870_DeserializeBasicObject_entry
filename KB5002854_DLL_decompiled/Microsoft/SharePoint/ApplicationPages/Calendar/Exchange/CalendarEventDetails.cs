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
public class CalendarEventDetails
{
	private string idField;

	private string subjectField;

	private string locationField;

	private bool isMeetingField;

	private bool isRecurringField;

	private bool isExceptionField;

	private bool isReminderSetField;

	private bool isPrivateField;

	[XmlElement(Order = 0)]
	public string ID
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

	[XmlElement(Order = 1)]
	public string Subject
	{
		get
		{
			return subjectField;
		}
		set
		{
			subjectField = value;
		}
	}

	[XmlElement(Order = 2)]
	public string Location
	{
		get
		{
			return locationField;
		}
		set
		{
			locationField = value;
		}
	}

	[XmlElement(Order = 3)]
	public bool IsMeeting
	{
		get
		{
			return isMeetingField;
		}
		set
		{
			isMeetingField = value;
		}
	}

	[XmlElement(Order = 4)]
	public bool IsRecurring
	{
		get
		{
			return isRecurringField;
		}
		set
		{
			isRecurringField = value;
		}
	}

	[XmlElement(Order = 5)]
	public bool IsException
	{
		get
		{
			return isExceptionField;
		}
		set
		{
			isExceptionField = value;
		}
	}

	[XmlElement(Order = 6)]
	public bool IsReminderSet
	{
		get
		{
			return isReminderSetField;
		}
		set
		{
			isReminderSetField = value;
		}
	}

	[XmlElement(Order = 7)]
	public bool IsPrivate
	{
		get
		{
			return isPrivateField;
		}
		set
		{
			isPrivateField = value;
		}
	}
}
