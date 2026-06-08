using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[Flags]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum FreeBusyViewType
{
	None = 1,
	MergedOnly = 2,
	FreeBusy = 4,
	FreeBusyMerged = 8,
	Detailed = 0x10,
	DetailedMerged = 0x20
}
