using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Telemetry;

public interface IEntityData
{
	string EntityName { get; }

	string EntityId { get; }

	IReadOnlyDictionary<string, IEntityMetric> Metrics { get; }

	IDimensionCollection Dimensions { get; }

	IReadOnlyList<string> EntityDimensions { get; }

	IHealthEntityMetric Health { get; }

	IPerfEntityMetric Perf { get; }

	T GetMetric<T>(string name) where T : class, IEntityMetric;

	bool TryGetMetric<T>(string name, out T metric) where T : class, IEntityMetric;

	void UpdateDimension(string name, string value);

	bool TryUpdateDimension(string name, string value);

	void RegisterMetric(IEntityMetric metric);

	void RecordErrors(params string[] errorIds);

	void RecordErrors(params ErrorData[] errors);

	bool EndEntityAndRecordData(IEntityDataRecorder recorder);
}
