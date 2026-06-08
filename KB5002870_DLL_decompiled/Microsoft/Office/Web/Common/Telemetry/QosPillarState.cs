using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Telemetry;

internal class QosPillarState
{
	public List<QosError> Errors { get; set; }

	public bool InternalToWAC { get; set; }

	public bool ExternalToWAC { get; set; }

	public QosPillarState()
	{
		Errors = new List<QosError>();
	}
}
