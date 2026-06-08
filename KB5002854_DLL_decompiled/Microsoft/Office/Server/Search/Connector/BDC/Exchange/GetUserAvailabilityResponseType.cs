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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetUserAvailabilityResponseType
{
	private FreeBusyResponseType[] freeBusyResponseArrayField;

	private SuggestionsResponseType suggestionsResponseField;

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
