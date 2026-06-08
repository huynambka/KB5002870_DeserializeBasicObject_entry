using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("7B0881F1-8D31-4807-8615-F5BCF9894253")]
[Obsolete("Deprecated object. Do not use except for upgrade scenarios.", false)]
internal class SPUsageAnalysisJobDefinition : SPNativeJobDefinition
{
	internal const string DefaultName = "job-usage-analysis";

	internal override SPJobTypeNative JobType => SPJobTypeNative.Nil;

	public override string Description => SPResource.GetString("SPUsageAnalysisJobDefinitionDescription");
}
