using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum CalendarPermissionLevelType
{
	None,
	Owner,
	PublishingEditor,
	Editor,
	PublishingAuthor,
	Author,
	NoneditingAuthor,
	Reviewer,
	Contributor,
	FreeBusyTimeOnly,
	FreeBusyTimeAndSubjectAndLocation,
	Custom
}
