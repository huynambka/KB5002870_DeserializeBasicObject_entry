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
public class SuggestionsResponseType
{
	private ResponseMessageType responseMessageField;

	private SuggestionDayResult[] suggestionDayResultArrayField;

	[XmlElement(Order = 0)]
	public ResponseMessageType ResponseMessage
	{
		get
		{
			return responseMessageField;
		}
		set
		{
			responseMessageField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public SuggestionDayResult[] SuggestionDayResultArray
	{
		get
		{
			return suggestionDayResultArrayField;
		}
		set
		{
			suggestionDayResultArrayField = value;
		}
	}
}
