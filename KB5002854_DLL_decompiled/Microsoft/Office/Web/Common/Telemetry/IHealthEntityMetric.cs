using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Telemetry;

public interface IHealthEntityMetric : IEntityMetric
{
	List<ErrorData> ErrorData { get; }

	void RecordErrors(params string[] errorIds);

	void RecordErrors(params ErrorData[] errors);
}
