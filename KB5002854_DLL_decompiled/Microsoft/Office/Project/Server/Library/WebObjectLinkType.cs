using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
public enum WebObjectLinkType
{
	NoLink,
	General,
	[PSObsolete]
	Affected,
	[PSObsolete]
	Action,
	[PSObsolete]
	Impact,
	[PSObsolete]
	Trigger,
	[PSObsolete]
	Mitigation,
	[PSObsolete]
	Contingency,
	[PSObsolete]
	DocGeneral,
	[PSObsolete]
	TaskIsDoc
}
