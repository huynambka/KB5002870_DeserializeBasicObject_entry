using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IncludeInSchema = false)]
public enum ItemsChoiceType
{
	CopiedEvent,
	CreatedEvent,
	DeletedEvent,
	ModifiedEvent,
	MovedEvent,
	NewMailEvent,
	StatusEvent
}
