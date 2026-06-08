using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[GeneratedCode("svcutil", "3.0.4506.2152")]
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
