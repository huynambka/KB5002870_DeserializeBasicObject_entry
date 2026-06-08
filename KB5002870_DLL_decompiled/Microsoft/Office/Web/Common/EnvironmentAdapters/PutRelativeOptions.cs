using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[Flags]
public enum PutRelativeOptions
{
	None = 0,
	CreateRelativeName = 1,
	RequireExactName = 2,
	OverwriteExisting = 4,
	ForConversion = 8
}
