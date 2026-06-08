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
