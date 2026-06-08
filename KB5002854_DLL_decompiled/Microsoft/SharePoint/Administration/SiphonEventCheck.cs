using Cil;
using Cil.Events.Internal;

namespace Microsoft.SharePoint.Administration;

internal sealed class SiphonEventCheck : IMetricEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Result { get; set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool NonAudit { get; set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Count { get; set; }

	public SiphonEventCheck(bool result, bool nonAudit = false, int count = 1)
	{
		Result = result;
		NonAudit = nonAudit;
		Count = count;
	}
}
