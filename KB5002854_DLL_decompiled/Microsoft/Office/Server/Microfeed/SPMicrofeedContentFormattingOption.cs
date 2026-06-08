using System;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Internal use only", false)]
public enum SPMicrofeedContentFormattingOption
{
	None = 1,
	ReplaceTemplateVariablesWithPlaceHolders = 0,
	ReplaceTemplateVariablesWithValues = 2,
	ReplaceTemplateVariablesWithValues_NoHrefs = 3
}
