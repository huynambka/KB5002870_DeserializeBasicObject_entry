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
public class SuggestionsViewOptionsType
{
	private int goodThresholdField;

	private bool goodThresholdFieldSpecified;

	private int maximumResultsByDayField;

	private bool maximumResultsByDayFieldSpecified;

	private int maximumNonWorkHourResultsByDayField;

	private bool maximumNonWorkHourResultsByDayFieldSpecified;

	private int meetingDurationInMinutesField;

	private bool meetingDurationInMinutesFieldSpecified;

	private SuggestionQuality minimumSuggestionQualityField;

	private bool minimumSuggestionQualityFieldSpecified;

	private Duration detailedSuggestionsWindowField;

	private DateTime currentMeetingTimeField;

	private bool currentMeetingTimeFieldSpecified;

	private string globalObjectIdField;

	[XmlElement(Order = 0)]
	public int GoodThreshold
	{
		get
		{
			return goodThresholdField;
		}
		set
		{
			goodThresholdField = value;
		}
	}

	[XmlIgnore]
	public bool GoodThresholdSpecified
	{
		get
		{
			return goodThresholdFieldSpecified;
		}
		set
		{
			goodThresholdFieldSpecified = value;
		}
	}

	[XmlElement(Order = 1)]
	public int MaximumResultsByDay
	{
		get
		{
			return maximumResultsByDayField;
		}
		set
		{
			maximumResultsByDayField = value;
		}
	}

	[XmlIgnore]
	public bool MaximumResultsByDaySpecified
	{
		get
		{
			return maximumResultsByDayFieldSpecified;
		}
		set
		{
			maximumResultsByDayFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public int MaximumNonWorkHourResultsByDay
	{
		get
		{
			return maximumNonWorkHourResultsByDayField;
		}
		set
		{
			maximumNonWorkHourResultsByDayField = value;
		}
	}

	[XmlIgnore]
	public bool MaximumNonWorkHourResultsByDaySpecified
	{
		get
		{
			return maximumNonWorkHourResultsByDayFieldSpecified;
		}
		set
		{
			maximumNonWorkHourResultsByDayFieldSpecified = value;
		}
	}

	[XmlElement(Order = 3)]
	public int MeetingDurationInMinutes
	{
		get
		{
			return meetingDurationInMinutesField;
		}
		set
		{
			meetingDurationInMinutesField = value;
		}
	}

	[XmlIgnore]
	public bool MeetingDurationInMinutesSpecified
	{
		get
		{
			return meetingDurationInMinutesFieldSpecified;
		}
		set
		{
			meetingDurationInMinutesFieldSpecified = value;
		}
	}

	[XmlElement(Order = 4)]
	public SuggestionQuality MinimumSuggestionQuality
	{
		get
		{
			return minimumSuggestionQualityField;
		}
		set
		{
			minimumSuggestionQualityField = value;
		}
	}

	[XmlIgnore]
	public bool MinimumSuggestionQualitySpecified
	{
		get
		{
			return minimumSuggestionQualityFieldSpecified;
		}
		set
		{
			minimumSuggestionQualityFieldSpecified = value;
		}
	}

	[XmlElement(Order = 5)]
	public Duration DetailedSuggestionsWindow
	{
		get
		{
			return detailedSuggestionsWindowField;
		}
		set
		{
			detailedSuggestionsWindowField = value;
		}
	}

	[XmlElement(Order = 6)]
	public DateTime CurrentMeetingTime
	{
		get
		{
			return currentMeetingTimeField;
		}
		set
		{
			currentMeetingTimeField = value;
		}
	}

	[XmlIgnore]
	public bool CurrentMeetingTimeSpecified
	{
		get
		{
			return currentMeetingTimeFieldSpecified;
		}
		set
		{
			currentMeetingTimeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 7)]
	public string GlobalObjectId
	{
		get
		{
			return globalObjectIdField;
		}
		set
		{
			globalObjectIdField = value;
		}
	}
}
