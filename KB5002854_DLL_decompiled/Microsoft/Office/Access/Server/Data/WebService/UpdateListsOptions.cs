using System;

namespace Microsoft.Office.Access.Server.Data.WebService;

[Flags]
internal enum UpdateListsOptions
{
	None = 0,
	ReturnFieldsInResponse = 1,
	TrackMacroState = 2,
	AllowPartialUpdates = 4
}
