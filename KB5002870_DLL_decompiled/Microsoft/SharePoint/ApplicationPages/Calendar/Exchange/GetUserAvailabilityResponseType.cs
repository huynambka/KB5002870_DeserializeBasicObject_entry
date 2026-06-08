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
public class GetUserAvailabilityResponseType
{
	private FreeBusyResponseType[] freeBusyResponseArrayField;

	private SuggestionsResponseType suggestionsResponseField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("FreeBusyResponse", IsNullable = false)]
	public FreeBusyResponseType[] FreeBusyResponseArray
	{
		get
		{
			return freeBusyResponseArrayField;
		}
		set
		{
			freeBusyResponseArrayField = value;
		}
	}

	[XmlElement(Order = 1)]
	public SuggestionsResponseType SuggestionsResponse
	{
		get
		{
			return suggestionsResponseField;
		}
		set
		{
			suggestionsResponseField = value;
		}
	}
}
