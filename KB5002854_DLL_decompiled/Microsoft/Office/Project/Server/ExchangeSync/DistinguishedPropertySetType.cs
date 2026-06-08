using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum DistinguishedPropertySetType
{
	Meeting,
	Appointment,
	Common,
	PublicStrings,
	Address,
	InternetHeaders,
	CalendarAssistant,
	UnifiedMessaging,
	Task
}
