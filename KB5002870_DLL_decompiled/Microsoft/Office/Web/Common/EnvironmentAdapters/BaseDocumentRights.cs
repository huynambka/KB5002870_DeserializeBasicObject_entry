using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[Flags]
public enum BaseDocumentRights
{
	None = 0,
	Read = 1,
	Write = 2,
	ViewOnly = 4,
	Publish = 8,
	Present = 0x10,
	Attend = 0x20,
	Review = 0x40
}
