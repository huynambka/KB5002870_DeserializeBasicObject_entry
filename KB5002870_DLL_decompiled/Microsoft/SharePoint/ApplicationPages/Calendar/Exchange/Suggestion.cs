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
public class Suggestion
{
	private DateTime meetingTimeField;

	private bool isWorkTimeField;

	private SuggestionQuality suggestionQualityField;

	private AttendeeConflictData[] attendeeConflictDataArrayField;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlArray(Order = 3)]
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
