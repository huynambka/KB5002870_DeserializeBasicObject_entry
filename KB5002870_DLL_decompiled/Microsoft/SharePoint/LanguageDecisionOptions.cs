using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Flags]
[SubsetCallableType]
public enum LanguageDecisionOptions
{
	None = 0,
	NoFuzzyMatching = 1
}
