using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SuggestionDayResult
{
	private DateTime dateField;

	private SuggestionQuality dayQualityField;

	private Suggestion[] suggestionArrayField;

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
