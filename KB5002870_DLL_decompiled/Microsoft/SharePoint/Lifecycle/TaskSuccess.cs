using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Lifecycle;

internal abstract class TaskSuccess
{
	internal SPAppInstanceErrorDetails FailureReason { get; set; }

	internal abstract bool? GetSuccess();
}
