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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class FindMessageTrackingReportResponseMessageType : ResponseMessageType
{
	private string[] diagnosticsField;

	private FindMessageTrackingSearchResultType[] messageTrackingSearchResultsField;

	[XmlArrayItem("String", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public string[] Diagnostics
	{
		get
		{
			return diagnosticsField;
		}
		set
		{
			diagnosticsField = value;
		}
	}

	[XmlArrayItem("MessageTrackingSearchResult", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public FindMessageTrackingSearchResultType[] MessageTrackingSearchResults
	{
		get
		{
			return messageTrackingSearchResultsField;
		}
		set
		{
			messageTrackingSearchResultsField = value;
		}
	}
}
