using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeTypeData
{
	internal bool IsSafe;

	internal bool SafeForAppWeb;

	internal bool AllowRemoteDesigner;

	internal bool SafeAgainstScript;

	internal bool AllowPropertiesTraversal;

	internal string UnsafeErrorMessage;

	internal List<SafeControlConfigTypeEntry> SafeControlConfigTypeEntries;
}
