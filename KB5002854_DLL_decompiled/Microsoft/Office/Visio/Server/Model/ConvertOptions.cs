using System;

namespace Microsoft.Office.Visio.Server.Model;

[Flags]
internal enum ConvertOptions
{
	Default = 0,
	ThemeValue = 1,
	EvaluateFormula = 2,
	All = 3
}
