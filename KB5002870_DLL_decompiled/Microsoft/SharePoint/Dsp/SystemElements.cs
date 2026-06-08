using System;

namespace Microsoft.SharePoint.Dsp;

[Obsolete("Use the Lists web service instead.")]
internal class SystemElements
{
	internal const string versions = "versions";

	internal const string querySupport = "querySupport";

	internal const string dataRoot = "dataRoot";

	internal const string authentication = "authentication";

	private SystemElements()
	{
	}
}
