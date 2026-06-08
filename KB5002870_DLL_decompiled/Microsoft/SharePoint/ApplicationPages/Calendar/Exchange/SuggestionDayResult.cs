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
public class SuggestionDayResult
{
	private DateTime dateField;

	private SuggestionQuality dayQualityField;

	private Suggestion[] suggestionArrayField;

	[XmlElement(Order = 0)]
	public DateTime Date
	{
		get
		{
			return dateField;
		}
		set
		{
			dateField = value;
		}
	}

	[XmlElement(Order = 1)]
	public SuggestionQuality DayQuality
	{
		get
		{
			return dayQualityField;
		}
		set
		{
			dayQualityField = value;
		}
	}

	[XmlArray(Order = 2)]
	[XmlArrayItem(IsNullable = false)]
	public Suggestion[] SuggestionArray
	{
		get
		{
			return suggestionArrayField;
		}
		set
		{
			suggestionArrayField = value;
		}
	}
}
