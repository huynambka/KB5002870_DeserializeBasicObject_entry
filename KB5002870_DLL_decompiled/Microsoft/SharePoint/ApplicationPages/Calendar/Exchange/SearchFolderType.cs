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
public class SearchFolderType : FolderType
{
	private SearchParametersType searchParametersField;

	[XmlElement(Order = 0)]
	public SearchParametersType SearchParameters
	{
		get
		{
			return searchParametersField;
		}
		set
		{
			searchParametersField = value;
		}
	}
}
