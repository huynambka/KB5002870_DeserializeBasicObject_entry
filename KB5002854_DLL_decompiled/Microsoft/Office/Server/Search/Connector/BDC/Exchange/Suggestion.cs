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
public class Suggestion
{
	private DateTime meetingTimeField;

	private bool isWorkTimeField;

	private SuggestionQuality suggestionQualityField;

	private AttendeeConflictData[] attendeeConflictDataArrayField;

	public DateTime MeetingTime
	{
		get
		{
			return meetingTimeField;
		}
		set
		{
			meetingTimeField = value;
		}
	}

	public bool IsWorkTime
	{
		get
		{
			return isWorkTimeField;
		}
		set
		{
			isWorkTimeField = value;
		}
	}

	public SuggestionQuality SuggestionQuality
	{
		get
		{
			return suggestionQualityField;
		}
		set
		{
			suggestionQualityField = value;
		}
	}

	[XmlArrayItem(typeof(GroupAttendeeConflictData))]
	[XmlArrayItem(typeof(IndividualAttendeeConflictData))]
	[XmlArrayItem(typeof(TooBigGroupAttendeeConflictData))]
	[XmlArrayItem(typeof(UnknownAttendeeConflictData))]
	public AttendeeConflictData[] AttendeeConflictDataArray
	{
		get
		{
			return attendeeConflictDataArrayField;
		}
		set
		{
			attendeeConflictDataArrayField = value;
		}
	}
}
